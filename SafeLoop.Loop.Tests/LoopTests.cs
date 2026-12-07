using System;
using System.Threading.Tasks;
using SafeLoop.Loop;
using Xunit;

namespace SafeLoop.Loop.Tests
{
    public class LoopTests
    {
        private static SimpleScenario CreateConfiguredScenario(LoopStatus.STATUS status = LoopStatus.STATUS.MODERATE)
        {
            var scenario = new SimpleScenario(null);
            scenario.init();

            var loopStatus = new LoopStatus(status);
            Assert.True(scenario.setLoopConfiguration(
                loopStatus,
                pIHalf: 60,
                pIPeak: 75,
                pCHalf: 45,
                pCPeak: 45,
                pCPerHour: 30,
                pTarget: 110,
                pCif: 12.0,
                pIsf: 80.0,
                pGlycoInflux: 15.0,
                pPumpBasal: 0.6,
                pModulation: 1.0));

            scenario.setVirtualPersonSettings(
                new LoopStatus(status),
                pIHalf: 60,
                pIPeak: 75,
                pCHalf: 45,
                pCPeak: 45,
                pCPerHour: 30,
                pTarget: 110,
                pCif: 12.0,
                pIsf: 80.0,
                pGlycoInflux: 15.0,
                pPumpBasal: 0.6);

            return scenario;
        }

        [Fact]
        public void SimpleScenario_ClosedLoopSimulation_CompletesWithoutExceptions()
        {
            var scenario = CreateConfiguredScenario(LoopStatus.STATUS.MODERATE);

            bool executed = scenario.execute(48);

            Assert.True(executed);
            Assert.Equal(0, scenario.getExceptionsCount());
            Assert.True(scenario.getHistorySize() >= 48);

            var current = scenario.getCurrent();
            Assert.NotNull(current);
            Assert.True(current.BG.HasValue);
            Assert.False(double.IsNaN(current.BG.Value));
            Assert.InRange(current.BG.Value, 30.0, 400.0);
        }

        [Fact]
        public async Task SimpleScenario_WithBolusAndBgBump_HandlesInterventionSafely()
        {
            var scenario = CreateConfiguredScenario(LoopStatus.STATUS.MODERATE);
            Assert.True(scenario.execute(12));

            scenario.bumpBG(60, 4);
            bool bolusAccepted = await scenario.executeBolus(1.0);
            Assert.True(bolusAccepted);

            Assert.True(scenario.execute(18));
            Assert.Equal(0, scenario.getExceptionsCount());

            var current = scenario.getCurrent();
            Assert.NotNull(current);
            Assert.True(current.BG.HasValue);
            Assert.False(double.IsNaN(current.BG.Value));
        }

        [Fact]
        public void SimpleScenario_WithDroppedSensorReadings_HandlesTimeoutGracefully()
        {
            var scenario = CreateConfiguredScenario(LoopStatus.STATUS.MODERATE);
            Assert.True(scenario.execute(8));

            scenario.dropBGs(3);
            Assert.True(scenario.execute(8));
            Assert.Equal(0, scenario.getExceptionsCount());
        }

        [Fact]
        public async Task SafePump_EnforcesSafetyCeilings_WhileAllowingNominalCommands()
        {
            // Initialize loop clock through scenario so SafePump.isBolusAllowed can evaluate time windows
            var scenario = CreateConfiguredScenario(LoopStatus.STATUS.MODERATE);
            Assert.True(scenario.execute(2));

            var virtualPump = new VirtualPump();
            var safePump = new SafePump(virtualPump);

            var overModulation = await safePump.executeChangeProfile("P1", Safety.LIMIT_PROFILE_MODULATION + 0.1);
            Assert.False(overModulation.isSuccess());

            var overBasal = await safePump.executeBasal(Safety.LIMIT_BASAL_PER_HOUR + 0.1, 30);
            Assert.False(overBasal.isSuccess());

            var validBasal = await safePump.executeBasal(1.0, 30);
            Assert.True(validBasal.isSuccess());

            var overEBolus = await safePump.executeEBolus(Safety.LIMIT_EBOLUS_PER_HOUR, 30);
            Assert.False(overEBolus.isSuccess());

            var overBolus = safePump.isBolusAllowed(Safety.LIMIT_BOLUS + 0.1);
            Assert.False(overBolus.isSuccess());

            var validBolus = await safePump.executeBolus(1.5);
            Assert.True(validBolus.isSuccess());
        }
    }
}

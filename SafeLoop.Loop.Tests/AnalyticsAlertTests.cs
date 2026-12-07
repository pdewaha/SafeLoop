using SafeLoop.BCL;
using Xunit;

namespace SafeLoop.Loop.Tests
{
    public class AnalyticsAlertTests
    {
        private const long MinutesPerDay = 24 * 60;

        [Fact]
        public void HasAnalyticsAgeAlert_ReturnsFalse_WhenNullOrWithinLimits()
        {
            Assert.False(Status.hasAnalyticsAgeAlert((Peripherals)null));
            Assert.False(Status.hasAnalyticsAgeAlert(new Peripherals()));

            var atExactBoundary = new Peripherals
            {
                cage = 2 * MinutesPerDay,
                iage = 5 * MinutesPerDay,
                bage = 20 * MinutesPerDay,
                iReservoir = 10.0
            };
            Assert.False(Status.hasAnalyticsAgeAlert(atExactBoundary));
            Assert.False(Status.isCageAlert(atExactBoundary));
            Assert.False(Status.isIageAlert(atExactBoundary));
            Assert.False(Status.isBageAlert(atExactBoundary));
            Assert.False(Status.isReservoirAlert(atExactBoundary));
        }

        [Theory]
        [InlineData(2 * MinutesPerDay + 1, null, null, null)]
        [InlineData(null, 5 * MinutesPerDay + 1, null, null)]
        [InlineData(null, null, 20 * MinutesPerDay + 1, null)]
        [InlineData(null, null, null, 9.9)]
        [InlineData(3 * MinutesPerDay, 6 * MinutesPerDay, 21 * MinutesPerDay, 5.0)]
        public void HasAnalyticsAgeAlert_ReturnsTrue_WhenAnyThresholdExceeded(long? cage, long? iage, long? bage, double? reservoir)
        {
            var peripherals = new Peripherals
            {
                cage = cage,
                iage = iage,
                bage = bage,
                iReservoir = reservoir
            };

            Assert.True(Status.hasAnalyticsAgeAlert(peripherals));
        }
    }
}

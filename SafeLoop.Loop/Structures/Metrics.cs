using SafeLoop.Common;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class Metrics : Entity, ifTimeIndexable
    {
        public const string TAG = "Metrics";

        public Metrics()
        {
            this.glycogen = new GlycogenEffect();
            this.carb = new CarbEffect() { dose = 0 };
            this.insulin = new InsulinEffect();
            this.analysis = new Analysis();
            this.accuracy = 1d;
            this.activity = new Activity();
        }

        [PrimaryKey]
        public override string id { get; set; }

        [Indexed]
        public long index { get; set; }

        [Indexed]
        public override DateTimeOffset datetime { get; set; }

        public double accuracy { get; set; }

        public double? BG { get; set; }
        public double? rawBG { get; set; }
        public double? delta { get; set; }

        public Activity activity { get; set; }
        public Adaptation adaptation { get; set; }
        public InsulinEffect insulin { get; set; }
        public CarbEffect carb { get; set; }

        public GlycogenEffect glycogen { get; set; }
        public Analysis analysis { get; set; }

        public Features features { get; set; }



        public bool isSafe()
        {

            if ((features?.cif ?? 0d) < Safety.MINIMUM_CARB_GLUCOSE_FACTOR || (features?.cif ?? 0d) > Safety.MAXIMIUM_CARB_GLUCOSE_FACTOR)
                return false;

            if ((features?.isf ?? 0d) < Safety.MINIMUM_INSULIN_SENSITIVITY_FACTOR || (features?.isf ?? 0d) > Safety.MAXIMIUM_INSULIN_SENSITIVITY_FACTOR)
                return false;

            if ((features?.isf ?? 0d) < Safety.MINIMUM_INSULIN_SENSITIVITY_FACTOR || (features?.isf ?? 0d) > Safety.MAXIMIUM_INSULIN_SENSITIVITY_FACTOR)
                return false;

            if ((features?.lowTarget ?? 0d) < Safety.MINIMUM_LOW_TARGET)
                return false;

            if ((features?.highTarget ?? 0d) < Safety.MINIMUM_HIGH_TARGET)
                return false;


            return true;
        }

        public bool isFalling()
        {
            return delta < -2 && glycogen.fleetingGlycogenDrift.HasValue && glycogen.glycogenDrift.HasValue && (glycogen.fleetingGlycogenDrift.Value / glycogen.glycogenDrift.Value) < 0.8;
        }
        public bool isFallingFast()
        {
            return isFalling() && (glycogen.fleetingGlycogenDrift.Value/glycogen.glycogenDrift.Value) < 0.666;
        }

        public double getCarbs()
        {
            return carb?.dose ?? 0d;

        }
        public double getCarbImpacts()
        {
            return carb?.impact ?? 0d;

        }

        public double getCorrection()
        {
            return (insulin?.correction?.dose ?? 0d);
        }
        public double getBasal()
        {
            return (insulin?.basal?.dose ?? 0d);// + (bolus?.dose ?? 0d) + (bolus?.userDose ?? 0d) + (carbs?.carbBolus ?? 0d); // carbBolus + userBolus + correctionBolus;
        }

        public double getBolus(bool pIncludeCorrections = true, bool pIncludeEbolus = true)
        {
            return (pIncludeCorrections ? (insulin?.correction?.dose ?? 0d) : 0d) + (insulin?.bolus?.dose ?? 0d) + (insulin?.user?.dose ?? 0d) + (insulin?.carbs?.dose ?? 0d) + (pIncludeEbolus ? (insulin?.eBolus?.dose ?? 0d) : 0d);
        }

        public double getEbolus()
        {
            return (insulin?.eBolus?.dose ?? 0d);
        }

        public double getInsulinOnBoard(bool pIncludeBasal = false, bool pIncludeCorrection = true)
        {
            return /*(insulin?.bolus?.onboard ?? 0d) +*/ (pIncludeBasal ? (insulin?.basal?.onboard ?? 0d) : 0d) + (insulin?.eBolus?.onboard ?? 0d) + (pIncludeCorrection ? (insulin?.correction?.onboard ?? 0d) : 0d) + (insulin?.carbs?.onboard ?? 0d) + (pIncludeCorrection ? (insulin?.user?.onboard ?? 0d) : 0d);
        }
        public double getInsulinImpact(bool pIncludeBasal = false, bool pIncludeCorrection = true)
        {
            return /*(insulin?.bolus?.impact ?? 0d) +*/ (pIncludeBasal ? (insulin?.basal?.impact ?? 0d) : 0d) + (insulin?.eBolus?.impact ?? 0d) + (pIncludeCorrection ? (insulin?.correction?.impact ?? 0d) : 0d) + (insulin?.carbs?.impact ?? 0d) + (insulin?.user?.impact ?? 0d);
        }


        public virtual void setID(long pIndex)
        {
            index = pIndex;
        }
        /*
        public MetricsDigest digest()
        {
            return MetricsDigest.generateFromMetrics(this);
        }*/
    }
}

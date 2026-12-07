using SafeLoop.Common;
using SafeLoop.Loop;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SafeLoop.BCL
{
    public class Status : CloudEntity, ifTimeIndexable
    {
        public new const string DOCUMENT = "Status/{session}/history/{id}";
        public const string TAG = "Status";

        public enum STALE_LEVEL
        {
            UNDEFINED = 0,
            FRESH = 1,
            WARNING = 2,
            ALERT = 3,
            DEAD = 4
        }

       



        public long index { get; set; }
        public long? bg { get; set; }
        public long? delta { get; set; }

        public LoopStatus status { get; set; }

        public Profile profile { get; set; }

        public StretchedDose basal { get; set; }
        public StretchedDose eBolus { get; set; }

        public Carb lastCarb { get; set; }
        public Bolus lastBolus { get; set; }

        public Target target { get; set; }

        public ProfileSetting profileSettings { get; set; }

        public Peripherals peripherals { get; set; }

        public Metrics metrics { get; set; }
       
        public CompactSeries series { get; set; }
        public LoopResult conclusion { get; set; }

        public Status()
        {
            peripherals = new Peripherals();
            status = new LoopStatus();
        }

        public void setID(long pIndex)
        {
            this.index = pIndex;
            this.id = pIndex.ToString();
        }

        public List<StretchedDose> getActiveDeferred()
        {
            var result = new List<StretchedDose>();

            if (basal != null)
            {
                result.Add(basal);
            }

            if (eBolus != null)
            {
                result.Add(eBolus);
            }

            return result;
        }



        public string getBGTrend(bool pWithDelta = false)
        {

            var prefix = pWithDelta ? (this.delta > 0 ? "+" : "") + this.delta.ToString() : "";

            var delta = this.delta.Value;

            if (Math.Abs(delta) > 15)
                return prefix + (delta > 0 ? " ⇈" : " ⇊");

            if (Math.Abs(delta) > 7)
                return prefix + (delta > 0 ? " ↑" : " ↓");

            return prefix;
        }

        public int getTarget()
        {
            return (int)((target.high + target.low) / 2d);
        }
        public int getTimeIndex()
        {
            return (int)index;
        }

        public TimeSpan? getDataAge()
        {
            return DateTimeOffset.UtcNow - getDate();
        }

        public TimeSpan? getAge()
        {
            return DateTimeOffset.UtcNow - getDate();
        }


        public bool hasBG()
        {
            return bg.HasValue;
        }

        public bool haveLatestCarbs()
        {
            return lastCarb != null;
        }

        public bool haveLatestBolus()
        {
            return lastBolus != null;
        }

        public bool isStalenessAtLeast(STALE_LEVEL pMiniumLevel, DateTimeOffset? pDate = null)
        {
            return getStaleLevelFor(pDate.HasValue == false ? getDate() : pDate) >= pMiniumLevel;
        }

        public STALE_LEVEL getStaleLevel()
        {

            return getStaleLevelFor(getDate());

        }

        public STALE_LEVEL getStaleLevelFor(DateTimeOffset? pDate)
        {
            if (hasBG() == false || pDate.HasValue == false)
            {
                return STALE_LEVEL.DEAD;
            }

            var ageInSecs = (DateTimeOffset.UtcNow - pDate.Value).TotalSeconds;

            if (ageInSecs >= Settings.DATAAGE_DEAD_TIME)
            {
                return STALE_LEVEL.DEAD;
            }

            if (ageInSecs >= Settings.DATAAGE_ALERT_TIME)
            {
                return STALE_LEVEL.ALERT;
            }

            if (ageInSecs >= Settings.DATAAGE_WARNING_TIME)
            {
                return STALE_LEVEL.WARNING;
            }

            return STALE_LEVEL.FRESH;
        }


        public bool isStale()
        {
            return isStalenessAtLeast(STALE_LEVEL.WARNING);
        }

        public bool isDataStale()
        {
            return isStalenessAtLeast(STALE_LEVEL.WARNING, getDate());
        }


        public bool hasData()
        {
            return true;
        }

        public const double ANALYTICS_CAGE_ALERT_DAYS = 2.0;
        public const double ANALYTICS_IAGE_ALERT_DAYS = 5.0;
        public const double ANALYTICS_BAGE_ALERT_DAYS = 20.0;
        public const double ANALYTICS_RESERVOIR_ALERT_IU = 10.0;

        /// <summary>
        /// Returns true when CAGE &gt; 2 days, IAGE &gt; 5 days, pump battery age &gt; 20 days, or reservoir &lt; 10 iu.
        /// </summary>
        public bool hasAnalyticsAgeAlert()
        {
            return hasAnalyticsAgeAlert(this.peripherals);
        }

        public static bool hasAnalyticsAgeAlert(Peripherals pPeripherals)
        {
            if (pPeripherals == null)
                return false;

            return isCageAlert(pPeripherals)
                || isIageAlert(pPeripherals)
                || isBageAlert(pPeripherals)
                || isReservoirAlert(pPeripherals);
        }

        public static bool isCageAlert(Peripherals pPeripherals)
        {
            return exceedsAgeDays(pPeripherals?.cage, ANALYTICS_CAGE_ALERT_DAYS);
        }

        public static bool isIageAlert(Peripherals pPeripherals)
        {
            return exceedsAgeDays(pPeripherals?.iage, ANALYTICS_IAGE_ALERT_DAYS);
        }

        public static bool isBageAlert(Peripherals pPeripherals)
        {
            return exceedsAgeDays(pPeripherals?.bage, ANALYTICS_BAGE_ALERT_DAYS);
        }

        public static bool isReservoirAlert(Peripherals pPeripherals)
        {
            return pPeripherals?.iReservoir.HasValue == true
                && pPeripherals.iReservoir.Value < ANALYTICS_RESERVOIR_ALERT_IU;
        }

        private static bool exceedsAgeDays(long? pMinutesAgo, double pMaxDays)
        {
            return pMinutesAgo.HasValue && (pMinutesAgo.Value / 1440.0) > pMaxDays;
        }

        public bool isFreshest(bool pDeepCheck = false)
        {
            var freshest = CloudEntity.getFreshest<Status>()?.getTimeIndex();

            if (freshest.HasValue == false)
                return true;

            return freshest.Value <= this.getTimeIndex();
        }

        public bool isActualStatus()
        {
            return (DateTimeOffset.UtcNow - this.getDate()).TotalMinutes <= Settings.DATAPOINT_INTERVAL;
        }

        public bool isUrgent()
        {
            bool isUrgent = bg < 90;
            isUrgent = isUrgent || (bg < 110 && delta < -0);
            isUrgent = isUrgent || (bg < 130 && delta < -8);

            return isUrgent;
        }

        /*
        public bool isPrecedentTo(Status pNew)
        {
            return pNew.rid!=this.rid && (pNew.datetime > this.datetime && pNew.datetime.AddMinutes(-7) < this.datetime);
        }
        */

        public static long? getTimeIndexGap()
        {
            return CloudEntity.getFreshest<Status>().getTimeIndex();
        }

        
    }
}

using SafeLoop.BCL.Nightscout;
using SafeLoop.Loop;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SafeLoop.BCL
{
    public static class TreatmentAnalyser
    {
        public const string TAG = "TreatmentAnalyser";

        public static void syncCache()
        {
        }

        public static EventTemporaryTarget getActiveTemporaryTarget(DateTimeOffset pBeforeAge)
        {
            var lastTemporaryTarget = getFittingEventFor(new List<string>() { EventTemporaryTarget.TAG, EventCancelTemporaryTarget.TAG }, pBeforeAge);

            if (lastTemporaryTarget == null || lastTemporaryTarget is EventCancelTemporaryTarget)
                return null;

            return (lastTemporaryTarget as EventTemporaryTarget).isActive(pBeforeAge) ? lastTemporaryTarget as EventTemporaryTarget : null; 
        }
            
        public static TimeSpan? getAgeFor(string pEventTag, DateTimeOffset? pBeforeAge)
        {
            var tmp = getFittingEventFor(new List<string>() { pEventTag }, pBeforeAge.Value, null, -40);

            if (tmp != null && pBeforeAge.Value.ToUniversalTime() > tmp.getDate().ToUniversalTime())
            {
                return (TimeSpan?)(pBeforeAge - tmp.getDate().ToUniversalTime());
            }

            return null;
        }

        public static long? getAgeInMinutes(string pEventTag, DateTimeOffset? pBeforeAge)
        {
            var result = getAgeFor(pEventTag, pBeforeAge);
            if (result != null)
                return (long?)result.Value.TotalMinutes;

            return null;
        }

        public static Bolus calculateLastBolus(DateTimeOffset pBeforDateTime)
        {
            var lastBolus = getFittingEventFor(new List<string>() { EventCorrection.TAG, EventMeal.TAG }, pBeforDateTime, (pE) => { return pE.context.ContainsKey("bolus") && pE.getDouble("bolus") > 0; });

            if (lastBolus != null)
            {
                Log.i(TAG, "Enriching status bolus with event data");
                return new Bolus(lastBolus.getDate(), lastBolus.getDouble("bolus"));
            }

            return null;
        }

        public static Carb calculateLastCarbs(DateTimeOffset pBeforDateTime)
        {
            var lastCarbs = getFittingEventFor(new List<string>() { EventHypoSnack.TAG, EventMeal.TAG }, pBeforDateTime, (pE) => { return pE.context.ContainsKey("carbs") && pE.getDouble("carbs") > 0; });

            if (lastCarbs != null)
            {
                return new Carb() { carb =lastCarbs.getDouble("carbs"), datetime = lastCarbs.getDate(), id = lastCarbs.id };
            }

            return null;
        }

        public static EventCGMChange findNearestCGMChange(DateTimeOffset pBeforDateTime)
        {
            var cgmChange = getFittingEventFor(new List<string>() { EventCGMChange.TAG }, pBeforDateTime.AddDays(1), null, -2);

            return  (cgmChange != null) ? cgmChange as EventCGMChange : null;
        }


        private static Event getFittingEventFor(List<string> pTags, DateTimeOffset pBeforeDate, Func<Event, bool> pFilterCB=null, long pTimeWindowSize=-1)
        {
            var candidates = new List<Event>();
            var queue = new Queue<string>(pTags);

            while (queue.Count > 0)
                candidates.AddRange(Store.loadByTypeAndTagAndRange<Event>(queue.Dequeue(), pBeforeDate.AddDays(pTimeWindowSize), pBeforeDate, pFilterCB==null ? 2 : 10).Where(x=>x.state== Event.STATE.SUCCESS));

            return candidates.Where(x=>pFilterCB==null || pFilterCB(x)).OrderByDescending(x => x.datetime).ToList().FirstOrDefault<Event>();
        }

        /*
           private void calculateActiveProfile()
           {
               if (result.profileName != null)
               {
                   return;
               }

               var profileSwitches = nsTreatments.Where(x => x.EventType.ToLower().Equals("profile switch") && x.Profile != null && Utils.MillisToDate(x.Date) <= result.datetime).ToList();

               if (profileSwitches.Count == 0)
               {
                   return;
               }

               result.profileName = profileSwitches.Last().Profile;
               Log.i(TAG, "Enriching status activeprofile with treatment data");
           }
           */

        /*
        private void calculateCombo()
        {
            var deferred = nsTreatments.Where(x => x.EventType.ToLower().Contains("combo bolus".ToLower()) && Utils.MillisToDate(x.Date) <= result.datetime).ToList();

            if (deferred.Count == 0)
                return;

            var last = deferred.First();

            if (last.Duration.HasValue && last.Duration.Value == 0 && result.eBolus != null && Utils.MillisToDate(last.Date) > result.eBolus.datetime)
            {
                Log.i(TAG, "Remove combo bolus from status, treatment data shows it is canceled");
                result.eBolus = null;
            }

            if ((result.eBolus == null || Utils.MillisToDate(last.Date) > result.eBolus.datetime) && last.Duration.HasValue && last.Duration >= 0 && last.Enteredinsulin.HasValue && last.Enteredinsulin.Value > 0)
            {
                Log.i(TAG, "Adding combo bolus to status, treatment data has more recent data");
                result.eBolus = new DeferredTreatment() { type = (int)DeferredTreatment.TYPE.EBOLUS, absolute = last.Absolute.Value, duration = last.Duration.Value, datetime = Utils.MillisToDate(last.Date).Value, rate = last.Rate.Value };
            }
        }

        private void calculateTBasal()
        {

            var deferred = nsTreatments.Where(x => x.EventType.ToLower().Contains("temp basal".ToLower()) && Utils.MillisToDate(x.Date) <= result.datetime).ToList();

            if (deferred.Count == 0)
                return;

            var last = deferred.First();

            if (last.Duration.HasValue && last.Duration.Value == 0 && result.basal != null && Utils.MillisToDate(last.Date) > result.basal.datetime)
            {
                Log.i(TAG, "Remove basal from status, treatment data shows it is canceled");
                result.basal = null;
            }

            if ((result.basal == null || Utils.MillisToDate(last.Date) > result.basal.datetime) && last.Duration.HasValue && last.Duration >= 0 && last.Rate.HasValue && last.Rate.Value > 0)
            {
                Log.i(TAG, "Adding basal to status, treatment data has more recent data");
                result.basal = new DeferredTreatment() { type = (int)DeferredTreatment.TYPE.BASAL, absolute = last.Absolute.Value, duration = last.Duration.Value, datetime = Utils.MillisToDate(last.Date).Value, rate = last.Rate.Value };
            }
        }

        */
    }
}
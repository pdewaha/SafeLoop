using SQLite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using SafeLoop.Common;
using System.IO;
using Newtonsoft.Json;
using SafeLoop.Loop;

namespace SafeLoop.BCL
{
    public static class StoreCache
    {
        public const string TAG = "StoreCache";
        private static int cacheHit = 0;
        private static int cacheMiss = 0;

        private static Dictionary<long, Metrics> cache;


        public static bool save<T>(T pObject) where T : Entity, new()
        {
            try
            {
                if (pObject is Metrics)                    
                    getCache()[(pObject as Metrics).index] = pObject as Metrics;
            }
            catch (Exception e)
            {
                Log.e(TAG, "Had error during storeCache save operation (" + e.Message + ")", e);

                return false;
            }

            return true;
        }

        public static bool trim(DateTimeOffset pPurgeDate)
        {
            cacheHit = 0;
            cacheMiss = 0;

            var currentCount = getCache().Count();

            cache = getCache().Where(x => x.Value.datetime > pPurgeDate).ToDictionary(x => x.Key, x => x.Value);

            var casualties = currentCount - cache.Count();

            Log.d(TAG, "Wiped (" + casualties + ") from storeCache");

            return true;
        }

        public static T get<T>(string pID) where T : Entity, new()
        {
            if (typeof(T).Equals(typeof(Metrics)))
            {
                cacheHit++;
                return getCache().ContainsKey(Convert.ToInt64(pID)) ? getCache()[Convert.ToInt64(pID)] as T : (T)null;
            }

            cacheMiss++;

            return null;
        }

        private static Dictionary<long, Metrics> getCache()
        {
            if (cache == null)
                cache = new Dictionary<long, Metrics>();
                
            return cache;
        }
    }
}



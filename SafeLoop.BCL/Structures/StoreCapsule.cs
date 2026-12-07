using Newtonsoft.Json;
using SafeLoop.Common;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.BCL
{
    public class StoreCapsule
    {

        public const string TAG = "StoreCapsule";
        [PrimaryKey]
        public string capsuleid
        {
            get
            {
                return this.type + "|" + this.id;
            }
            set
            {
            }
        }

        [Indexed]
        public string id { get; set; }

        [Indexed]
        public DateTimeOffset datetime { get; set; }
        public long? timeIndex { get; set; }
        public string payload { get; set; }
        public string type { get;set;}
        public string tag { get; set; }

        public static StoreCapsule pack<T>(T pO, string pOptionalID=null) where T : Entity, new()
        {
            var timeIndex = (pO is ifTimeIndexable) ? (pO as ifTimeIndexable).index : (long?)null;

            var result = new StoreCapsule() { 
                id = pO.id ?? pOptionalID, 
                timeIndex = timeIndex,
                tag = (pO as Entity).getTag(), 
                type = typeof(T).Name, 
                datetime = pO.datetime, 
                payload = JsonConvert.SerializeObject(pO) 
            };


            StoreCache.save<T>(pO);

            return result;
        }

        public T unpack<T>() where T : Entity, new()
        {
            var cache = StoreCache.get<T>(this.id);
            if (cache != null)
            {
                Log.d(TAG, "Cache hit for (" + this.id + ") on (" + typeof(T).Name + ")");
                return cache;
            }

            var result = JsonConvert.DeserializeObject<T>(this.payload);
            if (result == null)
                return null;

            if (result is CloudEntity)
                result = (result as CloudEntity).normalize<T>();

            return result;
        }
    }
}

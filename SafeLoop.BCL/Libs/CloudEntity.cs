using SafeLoop.Common;
using SQLite;
using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace SafeLoop.BCL
{
    public class CloudEntity : Entity
    {
        public const string DOCUMENT = "{type}/{session}";
        public const string TAG = "CloudEntity";

        public enum AUTHOR
        {
            UNDEFINED = 0,
            MASTER = 1,
            SLAVE = 2 
        };
         
        [PrimaryKey]
        public override string id { get; set; }
        public override DateTimeOffset datetime { get; set; }

        [Indexed]
        public DateTimeOffset serverts { get; set; }
        public DateTimeOffset updated { get; set; }

        public int? version { get; set; }
        public bool synced { get; set; }
        public Device creator { get; set; }
        public Device updater { get; set; }

        
        public string tag { get; set; }
        
        private bool normalized;

        public CloudEntity()
        {
            tag = CommonUtils.getTag(this.GetType());
            this.id = SL.session.getSessionID();
        }

        public virtual T normalize<T>() where T : class, new()
        {
            this.normalized = true;
            return this as T;
        }

        public bool isNormalized<T>() where T : class, new()
        {
            return normalized || this.GetType().Equals(typeof(T))==false;
        }

        public string getTag()
        {
            return tag;
        }
        public DateTimeOffset getDate()
        {
            return datetime;
        }
        public void setID(string pID)
        {
            id = pID;
        }

        public bool isSaved()
        {
            return version.HasValue;
        }

        public static T getFreshest<T>() where T : CloudEntity, new()
        {
            return Store.getFreshest<T>();
        }


        public static string getDocument<T>(string pID) 
        {
            var path = typeof(T).getConstant(false, "DOCUMENT");
            path = path.Replace("{type}", typeof(T).Name);
            path = path.Replace("{session}", SL.session.getSessionID());
            path = path.Replace("{id}", pID);

            return path;
        }

        public virtual bool saveAs<T>(bool pSyncCloud = false) where T : Entity, new()
        {
            try
            {

                if (version.HasValue == false)
                {
                    version = 1;
                    datetime = datetime;
                    updated = DateTimeOffset.UtcNow;
                    creator = SL.getDevice();
                    updater = SL.getDevice();
                    synced = pSyncCloud;
                }
                else
                {
                    version++;
                    updated = DateTimeOffset.UtcNow;
                    updater = SL.getDevice();
                    synced = pSyncCloud;
                }

                if (Store.save<T>(this as T, this.id, pSyncCloud) == false)                    
                {
                    Log.e(TAG, "Error during saving capsule");
                    return false;
                }            
            }
            catch (Exception e)
            {
                Log.e(TAG, "Had error saving ORM object (" + e.Message + ")", e);
                this.version = null;
                return false;
            }

            return true;
        }

        public bool update<T>(bool pSyncCloud = true, object pDiff = null) where T : Entity, new()
        {
            try
            {
                if (version.HasValue == false)
                    return this.saveAs<T>(pSyncCloud);

                version++;
                updated = DateTimeOffset.UtcNow;
                updater = SL.getDevice();
                synced = true;
                
                if (Store.update<T>(this as T, pSyncCloud, pDiff) == false)
                {
                    Log.e(TAG, "Error during updating capsule");
                    return false;
                }
           

            } catch (Exception e)
            {
                Log.e(TAG, "Had error during update of orm (" + e.Message + ")", e);
            }
            return true;

        }

        public static T get<T>(string pID = null) where T : Entity, new()
        {
            return Store.get<T>(pID ?? SL.session.getSessionID());
        }

        public static async Task<T> getOrFetch<T>(string pID = null) where T : CloudEntity, new()
        {
            var result = Store.get<T>(pID ?? SL.session.getSessionID());

            if (result != null)
                return result;

            return await fetch<T>(pID, true);
        }

        public async static Task<T> fetch<T>(string pID=null, bool pLocalSync=false) where T : CloudEntity, new()
        {
            return  await Store.fetch<T>(pID, pLocalSync);
        }

        public async static Task create<T>(string pID=null) where T : CloudEntity, new()
        {
            if (await fetch<T>(pID ?? SL.session.getSessionID(), true) != null)
                return;

            new T().saveAs<T>(true);
        }

    
    }
}



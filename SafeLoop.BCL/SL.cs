using SafeLoop.BCL;
using SQLite;
using System;
using System.IO;

namespace SafeLoop.BCL
{
    abstract public class SL
    {
        public static SL core;

        protected const string DB = "cacheTwo.sqlite";

        public SQLite.SQLiteConnection dbInstance;
        public Settings settingsInstance;
        public Storage storageInstance;
        public Log logInstance;
        public fs fsInstance;
        public Session sessionInstance;
        public EventManager eventMngInstance;

        public static Bus busInstance;


        protected bool smsPermission;
        protected bool storagePermission;

        public abstract string getTag();
        public static SQLite.SQLiteConnection db => core.dbInstance;

         public static Log log => core.logInstance;
        public static Settings settings => core.settingsInstance;
        public static Storage storage => core.storageInstance;
        public static fs fs => core.fsInstance;
        public static EventManager eventMng => core.eventMngInstance;
        public static Bus bus => busInstance;

        public static db dbModule;

        public static Session session => core.sessionInstance;
        
        public SL()
        {
            core = this;
        }

        public virtual void Init()
        {

            dbModule = new db(this);
            dbInstance = dbModule.connection;

            logInstance = new Log(this);
           // settingsInstance = new Settings(this);
            eventMngInstance = new EventManager(this);

        
            smsPermission = true;
            storagePermission = true;
        }

        public static bool isInited()
        {
            return core != null && core.logInstance!=null;
        }

        public virtual void setStoragePermission(bool pEnabled)
        {
            storagePermission = pEnabled;
        }

        public virtual void setSMSPermission(bool pEnabled)
        {
            smsPermission = pEnabled;
        }

        public virtual bool haveSMSPermissions()
        {
            return smsPermission;
        }

        public virtual bool haveStoragePermission()
        {
            return storagePermission;
        }

        public static Device getDevice()
        {
            return new Device()
            {
                author = SL.storage.getDeviceName(),
                mode = Coordinator.get().inMasterMode() ? (int)Device.MODE.MASTER : (int)Device.MODE.SLAVE,
                id = SL.storage.getDeviceID()
            };
        }

        public virtual bool havePackageInstalled(string pPackage)
        {
            return false;
        }

        abstract public string GetVersionAndBuildNumber();
        }
}
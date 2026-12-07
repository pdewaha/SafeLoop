using SafeLoop.Loop;
using SQLite;
using System;
using System.IO;

namespace SafeLoop.BCL
{
    public class db : module
    {
        public const string TAG = "DB";
        private const string FILENAME = "safeloop127.sqlite";

        public SQLiteConnection connection;

        public db(SL pSL) : base(pSL)
        {

            try
            {
                var baseDir = System.Environment.GetFolderPath(System.Environment.SpecialFolder.Personal);
                var dbName = FILENAME;
#if UAT
                dbName = "uat_" + FILENAME;
#endif
                var dbFile = Path.Combine(baseDir, dbName);
                var dbDir = Path.GetDirectoryName(dbFile);
                if (!string.IsNullOrEmpty(dbDir) && !Directory.Exists(dbDir))
                    Directory.CreateDirectory(dbDir);

                var exists = File.Exists(dbFile);

                connection = new SQLiteConnection(dbFile, true);

                if (exists == false)
                {
                    //connection.CreateTable<MetricsDigest>();
                    connection.CreateTable<StoreCapsule>();
                    connection.CreateTable<LogEntry>();
                }

            } catch (Exception e)
            {
                Console.Error.WriteLine("[SL:DB] Failed initializing SQLite database: " + e);
            }
        }

        public void wipeAllTables()
        {
        }

        public int getTableCount(string pTable)
        {
            if (connection == null)
                return -1;

            var cmd = new SQLiteCommand(connection);
            cmd.CommandText = "SELECT COUNT(*) FROM " + pTable;
            return cmd.ExecuteScalar<int>();
        }
        public bool tableHasElements(string pTable)
        {

            return getTableCount(pTable) > 0;
        }

        public bool recreateTable<T>()
        {
            if (connection == null)
                return false;

            connection.DropTable<T>();
            connection.CreateTable<T>();

            return true;
        }

        public bool wipeTable(string pTable)
        {
            if (connection == null)
                return false;

            var cmd = new SQLiteCommand(connection);
            cmd.CommandText = "DELETE FROM " + pTable;

            try
            {
                return cmd.ExecuteNonQuery() != -1;
            }
            catch (Exception e)
            {
                Log.e(TAG, "Had error wiping table (" + pTable + ")", e);
            }

            return false;
        }

        public bool close()
        {
     

            if (connection!=null)
                connection.Close();

            connection = null;

            return true;
        }

    }
}
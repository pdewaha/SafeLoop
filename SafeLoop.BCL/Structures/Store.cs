using SQLite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using SafeLoop.Common;
using System.IO;
using Newtonsoft.Json;

namespace SafeLoop.BCL
{
    public class Store
    {
        public const string TAG = "Store";

        public static bool save<T>(T pObject, string pID = null, bool pSyncCloud = false) where T : Entity, new()
        {
            try
            {
                if (pObject is ifTimeIndexable)
                    pObject.id = (pObject as ifTimeIndexable).index.ToString();

                if (pObject is FlatEntity)
                {
                    if (SL.db.InsertOrReplace(pObject) == 0)
                        return false;
                }
                else
                {
                    if (SL.db.InsertOrReplace(StoreCapsule.pack<T>(pObject, pID)) == 0)
                        return false;
                }

                if (pObject is CloudEntity && pSyncCloud && SL.session.haveSession())
                {
                    if (SL.fs.store == null)
                    {
                        Log.e(TAG, "During Store.save<> no firestore instance");
                        return false;
                    }

                    var docRef = SL.fs.store.Document(getDocument<T>(pObject.id));

                    docRef.SetData(pObject, (ex) =>
                    {
                        if (ex != null)
                            Log.c(TAG, "Put data on Cloud < " + typeof(T).Name + " > failed with (" + (ex != null ? ex.Message : "No exception") + ")");
                    });
                }
            }
            catch (Exception e)
            {
                Log.e(TAG, "Had error during store save operation (" + e.Message + ")", e);
                return false;
            }

            return true;
        }

        public static bool update<T>(T pObject, bool pSyncCloud = true, object pDiff = null) where T : Entity, new()
        {
            try
            {
                if (pObject is FlatEntity)
                {
                    if (SL.db.Update(pObject) == 0)
                        return false;
                }
                else
                {
                    if (SL.db.Update(StoreCapsule.pack<T>(pObject, pObject.id)) == 0)
                        return false;
                }

                if (pObject is CloudEntity && pSyncCloud)
                {
                    var docRef = SL.fs.store.GetDocument(getDocument<T>(pObject.id));

                    if (pDiff == null)
                        _ = docRef.SetAsync(pObject);
                    else
                        _ = docRef.UpdateAsync(pDiff);
                }
            }
            catch (Exception e)
            {
                Log.e(TAG, "Had error during store update operation (" + e.Message + ")", e);
                return false;
            }

            return true;
        }

        private static string getDocument<T>(string pID)
        {
            var path = typeof(T).getConstant(false, "DOCUMENT");
            path = path.Replace("{type}", typeof(T).Name);
            path = path.Replace("{session}", SL.session.getSessionID());
            path = path.Replace("{id}", pID);

            return path;
        }

        public static async Task<T> getOrFetch<T>(string pID = null) where T : Entity, new()
        {
            var result = get<T>(pID);
            if (result != null)
                return result;

            return await fetch<T>(pID, true);
        }

        public async static Task<T> fetch<T>(string pID = null, bool pLocalSync = false) where T : Entity, new()
        {
            if (SL.fs.store == null)
            {
                Log.e(TAG, "Store.fetch<" + typeof(T).Name + "> called but firestore store is null (fs.Init() may have failed)");
                return null;
            }

            var docRef = SL.fs.store.Document(getDocument<T>(pID ?? SL.session.getSessionID()));

            try
            {
                var entity = await docRef.GetAsync<T>(CloudSource.Server);

                if (entity != null)
                {
                    if (pLocalSync)
                        save<T>(entity, entity.id, false);

                    return entity;
                }
            }
            catch (Exception e)
            {
                Log.e(TAG, "Had exception (" + e.Message + ") during geting (" + docRef + ":" + typeof(T).Name + ")");
            }

            return null;
        }

        public static T get<T>(string pID) where T : Entity, new()
        {
            if (SL.db == null)
                return null;

            var capsules = SL.db.Query<StoreCapsule>("SELECT * from StoreCapsule WHERE tag = ? AND id= ?  ORDER BY datetime DESC ", typeof(T).getTag(), pID ?? SL.session.getSessionID());

            return (capsules == null || capsules.Count == 0) ? null : capsules.First().unpack<T>();
        }

        public static T getFreshest<T>() where T : Entity, new()
        {
            var result = loadRecent<T>(1);

            return result != null && result.Count == 1 ? result.First() : null;
        }

        public static List<T> loadByIndex<T>(long pIndex) where T : CloudEntity, new()
        {
            var capsules = SL.db.Query<StoreCapsule>("SELECT * FROM StoreCapsule tag = ? ORDER BY datetime DESC LIMIT ? ", pIndex, 100);
            return parse<T>(capsules);
        }/*

        private static List<T> normalize<T>(List<T> pItems) where T : class, new()
        {

            if (typeof(T).Equals(typeof(CloudEntity)) == false)
                return pItems;

            var result = new List<T>();
            foreach (var item in new List<T>(pItems))
                result.Add((item as Event).normalize<T>());

            return result;
        }*/

        public static List<T> loadRecent<T>(int pLimit = 40) where T : Entity, new()
        {
            if (SL.db == null)
                return new List<T>();

            var capsules = SL.db.Query<StoreCapsule>("SELECT * from StoreCapsule WHERE type = ? ORDER BY datetime DESC LIMIT ? ", typeof(T).Name, pLimit);

            return parse<T>(capsules);
        }

        public static List<T> loadSurrounding<T>(DateTimeOffset pTS, int pBackLimit = 40, int pForwardLimit = 40) where T : Entity, new()
        {
            if (typeof(T).IsSubclassOf(typeof(FlatEntity)))
            {
                var output = new List<T>();
                if (pBackLimit > 0)
                    output.AddRange(SL.db.Query<T>("SELECT * from " + typeof(T).Name + " WHERE datetime <= ? ORDER BY datetime DESC LIMIT ? ", pTS, pBackLimit == 0 ? 1 : pBackLimit));

                if (pForwardLimit > 0)
                    output.AddRange(SL.db.Query<T>("SELECT * from " + typeof(T).Name + " WHERE datetime > ? ORDER BY datetime LIMIT ? ", pTS, pForwardLimit));

                return output.OrderBy(x => x.datetime).ToList();
            }

            var result = new List<StoreCapsule>();

            var backCapsules = SL.db.Query<StoreCapsule>("SELECT * from StoreCapsule WHERE type = ? AND datetime <= ? ORDER BY datetime DESC LIMIT ? ", typeof(T).Name, pTS, pBackLimit == 0 ? 1 : pBackLimit);
            if (backCapsules != null)
                result.AddRange(backCapsules);

            if (pForwardLimit > 0)
            {
                var forwardCapsules = SL.db.Query<StoreCapsule>("SELECT * from StoreCapsule WHERE type = ? AND datetime > ? ORDER BY datetime LIMIT ? ", typeof(T).Name, pTS, pForwardLimit);
                if (forwardCapsules != null)
                    result.AddRange(forwardCapsules);
            }

            return parse<T>(result).OrderBy(x => x.datetime).ToList();
        }

        public static List<T> loadByTypeAndRange<T>(DateTimeOffset pStartDate, DateTimeOffset pStopDate, long pLimit = 40) where T : CloudEntity, new()
        {
            var capsules = SL.db.Query<StoreCapsule>("SELECT * from StoreCapsule WHERE type = ? and datetime> ? and datetime < ? ORDER BY datetime DESC LIMIT ? ", typeof(T).Name, pStartDate, pStopDate, pLimit);

            return parse<T>(capsules);
        }

        public static List<T> loadByTypeAndTagAndRange<T>(string pTag, DateTimeOffset pStartDate, DateTimeOffset pStopDate, long pLimit = 40) where T : CloudEntity, new()
        {
            var capsules = SL.db.Query<StoreCapsule>("SELECT * from StoreCapsule WHERE tag=? AND type = ? and datetime> ? and datetime < ? ORDER BY datetime DESC LIMIT ? ", pTag, typeof(T).Name, pStartDate, pStopDate, pLimit);

            return parse<T>(capsules);
        }

        private static List<T> parse<T>(List<StoreCapsule> pCapsules) where T : Entity, new()
        {
            var output = new List<T>();

            if (pCapsules == null)
                return output;

            foreach (var item in pCapsules)
            {
                var o = item.type.Equals("Event") ? Event.deserialize(item.id, item.payload) as T : item.unpack<T>();

                if ((o as T) != null)
                    output.Add(o as T);
            }

            return output;
        }
    }
}
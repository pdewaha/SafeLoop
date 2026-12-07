using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SafeLoop.BCL
{
    public class HttpCloudStoreAdapter : ICloudStore
    {
        public const string TAG = "HttpCloudStoreAdapter";
        public const string FIRESTORE_BASE = "https://firestore.googleapis.com/v1/projects/{0}/databases/(default)/documents";

        private readonly string projectId;
        private readonly Func<Task<string>> tokenProvider;

        public HttpCloudStoreAdapter(string pProjectId, Func<Task<string>> pTokenProvider)
        {
            projectId = pProjectId;
            tokenProvider = pTokenProvider;
        }

        private string baseUrl => string.Format(FIRESTORE_BASE, projectId);

        public ICloudDocument Document(string pPath) => new HttpDocumentAdapter(baseUrl, pPath, tokenProvider);
        public ICloudDocument GetDocument(string pPath) => Document(pPath);
        public ICloudCollection GetCollection(string pPath) => new HttpCollectionAdapter(baseUrl, pPath, tokenProvider);
        public Task EnableNetworkAsync() => Task.CompletedTask;

        // ── Snapshots ────────────────────────────────────────────────────────

        private sealed class HttpDocumentSnapshot : ICloudDocumentSnapshot
        {
            private readonly JObject fields;
            public string Id { get; }

            public HttpDocumentSnapshot(string pId, JObject pFields)
            {
                Id = pId;
                fields = pFields;
            }

            public T ToObject<T>() where T : class
            {
                var plain = FirestoreConverter.FieldsToPoco(fields);
                return JsonConvert.DeserializeObject<T>(plain.ToString());
            }
        }

        private sealed class HttpQuerySnapshot : ICloudQuerySnapshot
        {
            public int Count => Documents.Count;
            public bool IsEmpty => Documents.Count == 0;
            public IReadOnlyList<ICloudDocumentSnapshot> Documents { get; }

            public HttpQuerySnapshot(IReadOnlyList<ICloudDocumentSnapshot> pDocuments)
            {
                Documents = pDocuments;
            }
        }

        // ── Document adapter ─────────────────────────────────────────────────

        private sealed class HttpDocumentAdapter : ICloudDocument
        {
            private readonly string baseUrl;
            private readonly string path;
            private readonly Func<Task<string>> tokenProvider;

            public HttpDocumentAdapter(string pBaseUrl, string pPath, Func<Task<string>> pTokenProvider)
            {
                baseUrl = pBaseUrl;
                path = pPath;
                tokenProvider = pTokenProvider;
            }

            private string fullUrl => $"{baseUrl}/{path}";

            public ICloudCollection GetCollection(string pPath)
                => new HttpCollectionAdapter(baseUrl, $"{path}/{pPath}", tokenProvider);

            public async Task<T> GetAsync<T>(CloudSource pSource = CloudSource.Default) where T : class, new()
            {
                try
                {
                    var token = await tokenProvider();
                    var client = new RestClient(fullUrl);
                    var request = new RestRequest();
                    request.AddHeader("Authorization", $"Bearer {token}");

                    var response = await client.ExecuteAsync(request);
                    if (!response.IsSuccessful || string.IsNullOrEmpty(response.Content))
                        return null;

                    var doc = JObject.Parse(response.Content);
                    var fields = doc["fields"] as JObject;
                    if (fields == null) return null;

                    var name = doc["name"]?.ToString();
                    var id = name != null ? name.Substring(name.LastIndexOf('/') + 1) : null;

                    var entity = JsonConvert.DeserializeObject<T>(FirestoreConverter.FieldsToPoco(fields).ToString());

                    if (entity is CloudEntity && id != null)
                        (entity as CloudEntity).setID(id);

                    return entity;
                }
                catch (Exception e)
                {
                    Log.e(TAG, $"GetAsync failed for {path}: {e.Message}");
                    return null;
                }
            }
            public async Task SetAsync<T>(T pValue) where T : class
            {
                try
                {
                    Log.d(TAG, $"SetAsync called for {typeof(T).Name} at path {path}");
                    
                    var token = await tokenProvider();
                    var client = new RestClient(fullUrl);
                    var request = new RestRequest() { Method = Method.Patch };
                    request.AddHeader("Authorization", $"Bearer {token}");

                    Log.d(TAG, $"About to call PocoToFields for {typeof(T).Name}");
                    
                    // Ensure complete document with all fields
                    var fields = FirestoreConverter.PocoToFields(pValue);
                    
                    Log.d(TAG, $"PocoToFields succeeded, building request body");
                    
                    var body = new JObject { ["fields"] = fields }.ToString();

                    Log.d(TAG, $"Request body length: {body.Length} chars");
                    
                    request.AddStringBody(body, "application/json");

                    var response = await client.ExecuteAsync(request);
                    
                    Log.d(TAG, $"Response status: {response.StatusCode}, Success: {response.IsSuccessful}");
                    
                    if (!response.IsSuccessful)
                    {
                        Log.e(TAG, $"SetAsync HTTP error: {response.StatusCode} - {response.ErrorMessage}");
                        Log.e(TAG, $"Response content: {response.Content}");
                    }
                }
                catch (Exception e)
                {
                    Log.e(TAG, $"SetAsync failed for {path}: {e.Message}");
                    Log.e(TAG, $"Exception type: {e.GetType().Name}");
                    Log.e(TAG, $"Stack trace: {e.StackTrace}");
                    throw; // Re-throw to see full stack in logs
                }
            }

            public async Task UpdateAsync(object pDiff)
            {
                await SetAsync(pDiff);
            }

            public void SetData<T>(T pValue, Action<Exception> pCallback) where T : class
            {
                Task.Run(async () =>
                {
                    try { await SetAsync(pValue); pCallback?.Invoke(null); }
                    catch (Exception e) { pCallback?.Invoke(e); }
                });
            }
        }

        // ── Collection / Query adapter ────────────────────────────────────────

        private sealed class HttpCollectionAdapter : ICloudCollection
        {
            private readonly string baseUrl;
            private readonly string collectionPath;
            private readonly Func<Task<string>> tokenProvider;
            private readonly List<QueryFilter> filters;
            private readonly List<QueryOrder> orders;
            private int? limit;

            public HttpCollectionAdapter(string pBaseUrl, string pCollectionPath, Func<Task<string>> pTokenProvider)
                : this(pBaseUrl, pCollectionPath, pTokenProvider, new List<QueryFilter>(), new List<QueryOrder>(), null) { }

            private HttpCollectionAdapter(string pBaseUrl, string pCollectionPath, Func<Task<string>> pTokenProvider,
                List<QueryFilter> pFilters, List<QueryOrder> pOrders, int? pLimit)
            {
                baseUrl = pBaseUrl;
                collectionPath = pCollectionPath;
                tokenProvider = pTokenProvider;
                filters = pFilters;
                orders = pOrders;
                limit = pLimit;
            }

            private HttpCollectionAdapter Clone() =>
                new HttpCollectionAdapter(baseUrl, collectionPath, tokenProvider,
                    new List<QueryFilter>(filters), new List<QueryOrder>(orders), limit);

            public ICloudDocument GetDocument(string pPath)
                => new HttpDocumentAdapter(baseUrl, $"{collectionPath}/{pPath}", tokenProvider);

            public ICloudQuery OrderBy(string pField, bool pDescending)
            {
                var copy = Clone();
                copy.orders.Add(new QueryOrder { Field = pField, Descending = pDescending });
                return copy;
            }

            public ICloudQuery WhereGreaterThan(string pField, object pValue)
            {
                var copy = Clone();
                copy.filters.Add(new QueryFilter { Field = pField, Op = "GREATER_THAN", Value = pValue });
                return copy;
            }

            public ICloudQuery LimitTo(long pLimit)
            {
                var copy = Clone();
                copy.limit = (int)pLimit;
                return copy;
            }

            public async Task<ICloudQuerySnapshot> GetDocumentsAsync(CloudSource pSource = CloudSource.Default)
            {
                try
                {
                    var parts = collectionPath.Split('/');
                    var collectionId = parts[parts.Length - 1];
                    var parentPath = string.Join("/", parts, 0, parts.Length - 1);
                    var queryUrl = $"{baseUrl}/{parentPath}:runQuery";

                    var token = await tokenProvider();
                    var client = new RestClient(queryUrl);
                    var request = new RestRequest() { Method = Method.Post };
                    request.AddHeader("Authorization", $"Bearer {token}");
                    request.AddStringBody(BuildStructuredQuery(collectionId).ToString(), "application/json");

                    var response = await client.ExecuteAsync(request);
                    if (!response.IsSuccessful || string.IsNullOrEmpty(response.Content))
                        return new HttpQuerySnapshot(new List<ICloudDocumentSnapshot>().AsReadOnly());

                    var results = JArray.Parse(response.Content);
                    var docs = new List<ICloudDocumentSnapshot>();

                    foreach (var item in results)
                    {
                        var doc = item["document"];
                        if (doc == null) continue;

                        var name = doc["name"]?.ToString();
                        var id = name != null ? name.Substring(name.LastIndexOf('/') + 1) : null;
                        var fields = doc["fields"] as JObject ?? new JObject();
                        docs.Add(new HttpDocumentSnapshot(id, fields));
                    }

                    return new HttpQuerySnapshot(docs.AsReadOnly());
                }
                catch (Exception e)
                {
                    Log.e(TAG, $"GetDocumentsAsync failed for {collectionPath}: {e.Message}");
                    return new HttpQuerySnapshot(new List<ICloudDocumentSnapshot>().AsReadOnly());
                }
            }

            private JObject BuildStructuredQuery(string pCollectionId)
            {
                var structured = new JObject();
                structured["from"] = new JArray { new JObject { ["collectionId"] = pCollectionId } };

                if (filters.Count == 1)
                {
                    structured["where"] = new JObject
                    {
                        ["fieldFilter"] = new JObject
                        {
                            ["field"] = new JObject { ["fieldPath"] = filters[0].Field },
                            ["op"] = filters[0].Op,
                            ["value"] = FirestoreConverter.ValueToFirestore(filters[0].Value)
                        }
                    };
                }
                else if (filters.Count > 1)
                {
                    var compositeFilters = new JArray();
                    foreach (var f in filters)
                        compositeFilters.Add(new JObject
                        {
                            ["fieldFilter"] = new JObject
                            {
                                ["field"] = new JObject { ["fieldPath"] = f.Field },
                                ["op"] = f.Op,
                                ["value"] = FirestoreConverter.ValueToFirestore(f.Value)
                            }
                        });

                    structured["where"] = new JObject
                    {
                        ["compositeFilter"] = new JObject { ["op"] = "AND", ["filters"] = compositeFilters }
                    };
                }

                if (orders.Count > 0)
                {
                    var orderArray = new JArray();
                    foreach (var o in orders)
                        orderArray.Add(new JObject
                        {
                            ["field"] = new JObject { ["fieldPath"] = o.Field },
                            ["direction"] = o.Descending ? "DESCENDING" : "ASCENDING"
                        });
                    structured["orderBy"] = orderArray;
                }

                if (limit.HasValue)
                    structured["limit"] = limit.Value;

                return new JObject { ["structuredQuery"] = structured };
            }

            private struct QueryFilter { public string Field; public string Op; public object Value; }
            private struct QueryOrder { public string Field; public bool Descending; }
        }
    }

    // ── Firestore REST ↔ POCO converter ──────────────────────────────────────

    internal static class FirestoreConverter
    {
        public static JObject FieldsToPoco(JObject pFields)
        {
            var result = new JObject();
            if (pFields == null) return result;
            foreach (var prop in pFields.Properties())
                result[prop.Name] = ExtractValue(prop.Value as JObject);
            return result;
        }

        public static JObject PocoToFields(object pObject)
        {
            try
            {
                Log.d("FirestoreConverter", $"PocoToFields starting for type: {pObject?.GetType().Name ?? "null"}");
                
                // Serialize the object to JSON string first (handles all types)
                var jsonString = JsonConvert.SerializeObject(pObject, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    DateFormatHandling = DateFormatHandling.IsoDateFormat,
                    DateTimeZoneHandling = DateTimeZoneHandling.Utc,
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore // Add this
                });

                Log.d("FirestoreConverter", $"JSON serialization succeeded, length: {jsonString.Length}");

                // Parse back to JObject
                var json = JObject.Parse(jsonString);
                
                Log.d("FirestoreConverter", $"JObject parsed, property count: {json.Properties().Count()}");
                
                var fields = new JObject();
                int propIndex = 0;
                foreach (var prop in json.Properties())
                {
                    Log.d("FirestoreConverter", $"Processing property {propIndex++}: {prop.Name} (type: {prop.Value?.Type})");
                    fields[prop.Name] = ValueToFirestore(prop.Value);
                }
                
                Log.d("FirestoreConverter", $"PocoToFields completed successfully");
                return fields;
            }
            catch (Exception ex)
            {
                Log.e("FirestoreConverter", $"PocoToFields failed: {ex.Message}");
                Log.e("FirestoreConverter", $"Exception type: {ex.GetType().Name}");
                Log.e("FirestoreConverter", $"Stack trace: {ex.StackTrace}");
                throw;
            }
        }

        public static JObject ValueToFirestore(object pValue)
        {
            try
            {
                if (pValue == null) return new JObject { ["nullValue"] = JValue.CreateNull() };

                if (pValue is JValue jv)
                {
                    switch (jv.Type)
                    {
                        case JTokenType.String: return new JObject { ["stringValue"] = jv.Value<string>() };
                        case JTokenType.Integer: return new JObject { ["integerValue"] = jv.Value<long>().ToString() };
                        case JTokenType.Float: return new JObject { ["doubleValue"] = jv.Value<double>() };
                        case JTokenType.Boolean: return new JObject { ["booleanValue"] = jv.Value<bool>() };
                        case JTokenType.Date:
                            return new JObject
                            {
                                ["timestampValue"] = jv.Value<DateTime>().ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'")
                            };
                        case JTokenType.Null: return new JObject { ["nullValue"] = JValue.CreateNull() };
                        default:
                            Log.w("FirestoreConverter", $"Unhandled JTokenType: {jv.Type}, value: {jv}");
                            return new JObject { ["stringValue"] = jv.ToString() };
                    }
                }

                if (pValue is DateTimeOffset dto)
                {
                    return new JObject
                    {
                        ["timestampValue"] = dto.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'")
                    };
                }

                if (pValue is DateTime dt)
                {
                    return new JObject
                    {
                        ["timestampValue"] = dt.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'")
                    };
                }

                if (pValue is JObject jo)
                {
                    var mapFields = new JObject();
                    foreach (var p in jo.Properties())
                        mapFields[p.Name] = ValueToFirestore(p.Value);
                    return new JObject { ["mapValue"] = new JObject { ["fields"] = mapFields } };
                }

                if (pValue is JArray ja)
                {
                    var values = new JArray();
                    foreach (var item in ja) values.Add(ValueToFirestore(item));
                    return new JObject { ["arrayValue"] = new JObject { ["values"] = values } };
                }

                // Fallback for unknown types
                Log.w("FirestoreConverter", $"Unknown type in ValueToFirestore: {pValue?.GetType().Name ?? "null"}");
                return new JObject { ["stringValue"] = pValue?.ToString() ?? "" };
            }
            catch (Exception ex)
            {
                Log.e("FirestoreConverter", $"ValueToFirestore failed for {pValue?.GetType().Name}: {ex.Message}");
                throw;
            }
        }

        private static JToken ExtractValue(JObject pTypedValue)
        {
            if (pTypedValue == null) return JValue.CreateNull();
            if (pTypedValue["stringValue"] != null) return pTypedValue["stringValue"];
            if (pTypedValue["booleanValue"] != null) return pTypedValue["booleanValue"];
            if (pTypedValue["doubleValue"] != null) return pTypedValue["doubleValue"];
            if (pTypedValue["integerValue"] != null) return long.Parse(pTypedValue["integerValue"].ToString());

            // Parse Firestore timestamp back to ISO string (Newtonsoft will convert to DateTimeOffset)
            if (pTypedValue["timestampValue"] != null)
                return pTypedValue["timestampValue"];

            if (pTypedValue["nullValue"] != null) return JValue.CreateNull();

            if (pTypedValue["mapValue"] != null)
                return FieldsToPoco(pTypedValue["mapValue"]["fields"] as JObject);

            if (pTypedValue["arrayValue"] != null)
            {
                var arr = new JArray();
                var values = pTypedValue["arrayValue"]["values"] as JArray;
                if (values != null)
                    foreach (var v in values) arr.Add(ExtractValue(v as JObject));
                return arr;
            }

            return JValue.CreateNull();
        }
    }
}
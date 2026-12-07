using Android.Gms.Extensions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace SafeLoop.Droid
{
    /// <summary>
    /// A lightweight bridge to fetch Firestore data via REST 
    /// to bypass the ALPN/gRPC crashes on modern Android devices.
    /// </summary>
    public class RestFirestoreService
    {
        private readonly HttpClient _httpClient;
        private readonly string _projectId;

        public RestFirestoreService(string projectId)
        {
            _projectId = projectId;
            // Using AndroidMessageHandler ensures we use the OS-level TLS stack (S25+ compatible)
            _httpClient = new HttpClient(new Xamarin.Android.Net.AndroidMessageHandler());
        }

        /// <summary>
        /// Helper to get the Auth Token correctly from Xamarin.Android GMS Tasks.
        /// Resolves CS0030 conversion errors.
        /// </summary>
        public static async Task<string> GetFirebaseAuthToken(bool forceRefresh = false)
        {
            var user = Firebase.Auth.FirebaseAuth.Instance.CurrentUser;
            if (user == null) return null;

            // Use 'await' to get the Task's result object.
            // In Xamarin, GetIdToken returns an Android.Gms.Tasks.Task.
            // We await it to get the Java.Lang.Object, then cast to the specific result type.
            var result = await user.GetIdToken(forceRefresh);

            // Cast the resulting Java object to the specific GetTokenResult binding
            var tokenResult = result.JavaCast<Firebase.Auth.GetTokenResult>();

            return tokenResult?.Token;
        }

        public async Task<T> FetchDocument<T>(string collectionPath, string documentId, string authToken) where T : new()
        {
            try
            {
                // Ensure paths are clean
                string cleanCollection = collectionPath.Trim('/');
                var url = $"https://firestore.googleapis.com/v1/projects/{_projectId}/databases/(default)/documents/{cleanCollection}/{documentId}";

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authToken);

                var response = await _httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    // If document doesn't exist, return default instead of crashing
                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return default(T);
                    throw new Exception($"Firestore REST Error: {response.StatusCode} - {error}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return ParseFirestoreJson<T>(json);
            }
            catch (Exception ex)
            {
                Android.Util.Log.Error("RestFirestore", $"Critical Failure: {ex.Message}");
                return default(T);
            }
        }

        private T ParseFirestoreJson<T>(string json) where T : new()
        {
            var jobj = JObject.Parse(json);
            var fields = jobj["fields"] as JObject;
            if (fields == null) return default(T);

            var simplified = FlattenFields(fields);
            return simplified.ToObject<T>();
        }

        private JObject FlattenFields(JObject fields)
        {
            var result = new JObject();
            foreach (var property in fields)
            {
                result[property.Key] = ConvertValue(property.Value as JObject);
            }
            return result;
        }

        private JToken ConvertValue(JObject valueObj)
        {
            if (valueObj == null) return JValue.CreateNull();

            var firstProp = valueObj.Properties().FirstOrDefault();
            if (firstProp == null) return JValue.CreateNull();

            switch (firstProp.Name)
            {
                case "stringValue":
                case "booleanValue":
                case "doubleValue":
                case "integerValue":
                case "timestampValue":
                    return firstProp.Value;
                case "mapValue":
                    return FlattenFields(firstProp.Value["fields"] as JObject ?? new JObject());
                case "arrayValue":
                    var list = new JArray();
                    var values = firstProp.Value["values"] as JArray;
                    if (values != null)
                    {
                        foreach (var item in values)
                        {
                            list.Add(ConvertValue(item as JObject));
                        }
                    }
                    return list;
                case "nullValue":
                default:
                    return JValue.CreateNull();
            }
        }
    }

    // Extension helper for JNI casting if needed
    public static class Extensions
    {
        public static T JavaCast<T>(this Java.Lang.Object obj) where T : class, Android.Runtime.IJavaObject
        {
            return Android.Runtime.Extensions.JavaCast<T>(obj);
        }
    }
}
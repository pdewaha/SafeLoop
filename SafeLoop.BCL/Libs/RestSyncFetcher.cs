using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SafeLoop.BCL
{
    public class RestSyncFetcher<T> where T : class, new()
    {
        public const string TAG = "NSSyncFetcher";

        private RestClient client;
        private string url;
        private string rawContent;
        private T result;
        private DateTimeOffset? modifiedSince;
        private int hashCode;
        private Dictionary<string, string> parameters;

        public RestSyncFetcher(string pURL, DateTimeOffset? pModifiedSince = null)
        {
            client = new RestClient(pURL);
            url = pURL;
            rawContent = null;
            result = null;
            modifiedSince = pModifiedSince;
            parameters = new Dictionary<string, string>();
        }

        public void setURL(string pURL)
        {
            url = pURL;
        }

        public void AddHeader(string pKey, string pV)
        {
            client.AddDefaultHeader(pKey, pV);
        }

        public int getPayloadHashCode()
        {
            return hashCode;
        }

        public void addParameter(string pString, string pValue)
        {
            parameters.Add(pString, pValue);
        }

        public async Task<T> execute()
        {            

            try
            {

                var request = new RestSharp.RestRequest(url, Method.Get);

                foreach (var kvp in parameters)
                {
                    request.AddOrUpdateParameter(kvp.Key, kvp.Value);
                }

                if (modifiedSince.HasValue) //  && Settings.DEBUG_FORCE_FETCHER_UPDATE == false
                {
                    request.AddHeader("If-Modified-Since", modifiedSince.Value.ToString("ddd, dd MMM yyyy HH:mm:ss") + " GMT");
                }

                try
                {

                    RestResponse response = await client.ExecuteAsync(request);


                    if (response.IsSuccessful)
                    {
                        if (response.StatusCode == System.Net.HttpStatusCode.NotModified)
                        {
                            return new T();
                        }

                        if (response.StatusCode != System.Net.HttpStatusCode.OK)
                        {
                            Log.d(TAG, "Had RestSharp error (" + response.ErrorMessage + ")");
                            return null;
                        }


                        rawContent = response.Content;
                        hashCode = rawContent.GetHashCode();

                        result = JsonConvert.DeserializeObject<T>(rawContent);
                    }

                    if (response.StatusCode == System.Net.HttpStatusCode.NotModified)
                    {
                        return new T();
                    }

                    if (response.IsSuccessful == false || result == null)
                    {
                        Log.e(TAG, "Error during json parsing url (" + url + ") or content void");
                        return null;
                    }
                }
                catch (Exception e)
                {
                    Log.e(TAG, "Error during parsing (" + e.Message + ") of payload (" + (rawContent ?? "<nocontent>") + ")", e);
                }

                return result;
            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during fetch of (" + url + ") with error (" + e.Message + ")", e);
            }

            return null;
        }
    }
}
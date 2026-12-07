using Newtonsoft.Json;
using RestSharp;
using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SafeLoop.BCL.Nightscout
{
    class TreatmentManager
    {
        public const string TAG = "NSTreatmentManager";

        RestClient client;

        public TreatmentManager()
        {
            client = new RestClient(SL.settings.getNightscoutURL());
        }

        public void setURL(string pURL)
        {
            client = new RestClient(Settings.NS_TREATMENT_URL);
        }

        private async Task<string> postTreatment(NSTreatment pNSDocument)
        {
            setURL(Settings.NS_TREATMENT_URL);

            var payload = new Dictionary<string, object>();

            var properties = pNSDocument.GetType().GetProperties().Where(prop => prop.CanRead && prop.CanWrite);
            foreach (var prop in properties)
                foreach (var att in prop.GetCustomAttributes(false))
                    if (att is JsonPropertyAttribute && prop.GetValue(pNSDocument)!=null)
                        payload.Add((att as JsonPropertyAttribute).PropertyName, prop.GetValue(pNSDocument));

            var result = await this.sendPayload<NSResult>(RestSharp.Method.Put, payload);

            if (result == null || result.Upserted == null || result.Upserted.Count != 1)
                return null;

            return result.Upserted[0].Id;
        }

        public async Task<string> postSGVs(List<SGV> pSGVS)
        {

            setURL(Settings.NS_DATAPOINTS_URL);

            var result = await this.sendPayload<string>(RestSharp.Method.Post, pSGVS);

            if (result == null /*|| result.Upserted == null || result.Upserted.Count != 1*/)
                return null;

            return result; // result.Upserted[0].Id;
        }



        private async Task<T> sendPayload<T>(RestSharp.Method pMethod, object pPayload) where T: class
        {
            var request = new RestRequest(Settings.NS_TREATMENT_URL, pMethod);

            request.AddHeader("api-secret", CommonUtils.Hash(SL.settings.getNightscoutSecret()));

            request.AddJsonBody(pPayload);

            try
            {
                var response = await client.ExecuteAsync<T>(request);
                var content = response.Content;

                if (response.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    //  Utils.debugRestSharp(request, pResponse);
                    Log.d(TAG, "Had RestSharp error (" + response.ErrorMessage + ")");
                    throw new Exception(response.ErrorMessage ?? content);
                }

                var result = response.Data;

                //var result = JsonConvert.DeserializeObject<T>(content);


                if (result == null)
                {
                    Log.e(TAG, "Couldn't post event to nightscout");
                    throw new Exception("Couldn't post event to nightscout");
                }

                return result;

            } catch (Exception e) {
                Log.e(TAG, "Exception during treatment post (" + e.Message + ")", e);
            }

            return null;
        }



        private async Task<string> postNote(NSDocument pNSDocument)
        {

            if (Utils.haveWorkingNSConfigured() == false)
            {
                Log.w(TAG, "Have no working Nightscout setup, for treatment posting");
                return null;
            }

            var payload = pNSDocument.data;

            try
            {
                if (payload.ContainsKey("eventType") == false)
                {
                    payload.Add("eventType", "Note");
                }

                if (payload.ContainsKey("enteredBy") == false)
                {
                    payload.Add("enteredBy", SL.storage.getDeviceName());
                }

                var result = await this.sendPayload<List<Dictionary<string, string>>>(payload.ContainsKey("_id") ? Method.Put : Method.Post, payload);

                if (result == null || result.Count != 1)
                    return null;

                return result[0]["_id"];
            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during post of treatment (" + e.Message + ")", e);
            }

            return null;
        }

        /*
        private bool update(Event pEvent)
        {

            //var postData = new Dictionary<string, string>() { { "_id", pEvent.NSID }, { Settings.NS_TREATMENT_IBOT_PROPERTY, pPostData[Settings.NS_TREATMENT_IBOT_PROPERTY] } };

            var request = new RestSharp.RestRequest(Settings.NS_TREATMENT_URL, Method.GET);

            request.AddParameter("count", 20);

            client.ExecuteAsync(request, (pResponse) =>
            {
                if (pResponse.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var result = JsonConvert.DeserializeObject<List<Dictionary<string,object>>>(pResponse.Content);
                    if (result == null)
                        return;

                    foreach (var item in result)
                        if (item["_id"].Equals(pEvent.NSID))
                        {

                            item[Settings.NS_TREATMENT_IBOT_PROPERTY] = JsonConvert.SerializeObject(pEvent);

                            request = new RestSharp.RestRequest(Settings.NS_TREATMENT_URL, Method.PUT);

                            foreach (var kvp in item)
                                if (kvp.Value!=null)
                                    request.AddParameter(kvp.Key,  kvp.Value.ToString());                            
                            
                            var response = client.Execute(request);

                            break;
                        }
                }

            });

            return true;
        }
        */

            /*
        public async static Task postEventToNS(Event pE, bool pSyncNSIDDirectly=false)
        {

            var mng = TreatmentManager.newInstance();
            var nsDocuments = pE.generateNSDocuments();
            bool changed = false;

            Log.d(TAG, "Event syncing with nightscout (" + nsDocuments.Count.ToString() + ") docs");

            foreach (var nsDoc in nsDocuments)
            {
                var nsID = await mng.postNote(nsDoc);
                if (nsID != null && pSyncNSIDDirectly)
                {
                    pE.nsIDs.Add(nsID);
                    changed = true;
                }
            }

            if (changed)
            {
                pE.synced = true;
                pE.update<Event>(true, new { nsIDs = pE.nsIDs, synced = true });
            }
        }
        */

        public static TreatmentManager newInstance()
        {
            return new TreatmentManager();
        }
    }



}

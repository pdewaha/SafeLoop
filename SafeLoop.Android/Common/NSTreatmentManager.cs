using Newtonsoft.Json;
using RestSharp;
using SafeLoop.BCL;
using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Linq;


namespace SafeLoop.Droid
{
    class NSTreatmentManager
    {
        public const string TAG = "NSTreatmentManager";

        public NSTreatmentManager()
        {

        }
        public bool postDeviceStatus(BCL.Nightscout.ExtendedStatus pStatus)
        {
            if (pStatus == null)
            {
                Log.e(TAG, "Couldn't post original to nightscout status, it is null");
                return false;
            }

            postRawData(JsonConvert.SerializeObject(new List<BCL.Nightscout.ExtendedStatus>() { pStatus }), "/api/v1/devicestatus", Method.Post, (result) =>
            {
                if (result != null)
                    Log.i(TAG, "Posted devicestatus to nightscout");
            });

            return true;
        }

        public bool postSGV(Status pStatus)
        {
            if (pStatus == null || pStatus.bg.HasValue == false || pStatus.delta.HasValue == false)
            {
                Log.e(TAG, "Couldn't post SGV to nightscout, didn't get any BG");
                return false;
            }

            var payload = new Dictionary<string, object>()
            {
                { "device", "SafeLoopCloud"},
                { "date", pStatus.getDate().ToUnixTimeMilliseconds()},
                { "dateString", pStatus.getDate().ToString()},
                { "sgv", pStatus.bg.Value},
                { "direction", "Flat"},
                { "type", "sgv"},
            };




            var body = new List<Dictionary<string, object>>() { payload };

            postRawData(body, "/api/v1/entries", Method.Post, (result) =>
            {
                if (result != null)
                    Log.i(TAG, "Posted SGV (" + pStatus.bg.Value.ToString() + ") to nightscout");
            });

            return true;
        }

        public bool postRawSGV(long pSGV)
        {

            
            var payload = new Dictionary<string, object>()
            {
                { "device", "SafeLoopCloud"},
                { "date", DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()},
                { "dateString", DateTimeOffset.UtcNow.ToString()},
                { "sgv", pSGV},
                { "direction", "Flat"},
                { "type", "sgv"},
            };




            var body = new List<Dictionary<string, object>>() { payload };

            postRawData(body, "/api/v1/entries", Method.Post, (result) =>
            {
                if (result != null)
                    Log.i(TAG, "Posted SGV (" + pSGV + ") to nightscout");
            });

            return true;
        }

        private bool postData(Dictionary<string, string> pNSPayload, string pURL, RestSharp.Method pMethod, Action<string> pCB)
        {/*
            try
            {
                var client = new RestClient(SL.settings.getNightscoutURL());

                var payload = pNSPayload != null ? pNSPayload : new Dictionary<string, string>();
                payload.Add("enteredBy", SL.storage.getDeviceName());
                var request = new RestSharp.RestRequest(pURL, pMethod);

                request.AddHeader("api-secret", CommonUtils.Hash(SL.settings.getNightscoutSecret()));

                foreach (KeyValuePair<string, string> entry in payload)
                {
                    request.AddParameter(entry.Key, entry.Value);
                }

                Log.d(TAG, "Posting to NS (" + payload.iBotEncoding() + ")");

                client.ExecuteAsync(request, (pResponse) =>
                {
                    var content = pResponse.Content;

                    if (pResponse.StatusCode != System.Net.HttpStatusCode.OK)
                    {
                        //  Utils.debugRestSharp(request, pResponse);
                        Log.d(TAG, "Had RestSharp error (" + pResponse.ErrorMessage + ")");
                        return;
                    }
                    
                    var result = JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(content);

                    if (result == null || result.Count != 1 || result.First().ContainsKey("_id") == false)
                    {
                        pCB(null);
                    }
                    else
                        pCB(result.First()["_id"]);

                });

            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during post of treatment (" + e.Message + ")", e);
                return false;
            }*/

            return true;
        }

        private bool postRawData(object pJSON, string pURL, RestSharp.Method pMethod, Action<string> pCB)
        {
            try
            {
                /*
                var client = new RestClient(SL.settings.getNightscoutURL());
                var request = new RestSharp.RestRequest(pURL, pMethod);

                request.AddHeader("api-secret", CommonUtils.Hash(SL.settings.getNightscoutSecret()));

                if (pJSON is string)
                {
                    request.AddParameter("application/json", pJSON, ParameterType.RequestBody);
//*                    request.AddHeader("Content-Type", "application/json");
                //request.AddHeader("Content-Length", (pJSON as string).Length.ToString());
                    //request.add(pJSON);
                }   else
                    request.AddJsonBody(pJSON);


                client.ExecuteAsync(request, (pResponse) =>
                {
                    var content = pResponse.Content;

                    if (pResponse.StatusCode != System.Net.HttpStatusCode.OK)
                    {
                        //  Utils.debugRestSharp(request, pResponse);
                        Log.d(TAG, "Had RestSharp error (" + pResponse.ErrorMessage + ") on url ("+pURL+")");
                        return;
                    }

                    var result = JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(content);

                    if (result == null || result.Count != 1 || result.First().ContainsKey("_id") == false)
                    {
                        pCB(null);
                    }
                    else
                        pCB(result.First()["_id"]);

                });*/

            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during post of treatment (" + e.Message + ")", e);
                return false;
            }

            return true;
        }

        public bool postNote(Dictionary<string, string> pNSPayload, Action<string> pCB)
        {

            if (pNSPayload.ContainsKey("eventType") == false)
                pNSPayload.Add("eventType", "Note");

            this.postData(pNSPayload, Settings.NS_TREATMENT_URL, Method.Post, pCB);

            return true;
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

        public static NSTreatmentManager newInstance()
        {
            return new NSTreatmentManager();
        }

        public static string extractProfileFromNSTreatment(string pProfile)
        {
            var expected = pProfile.Trim();
            return expected.IndexOf("(") == -1 ? expected : expected.Substring(0, expected.IndexOf("(")).Trim();

        }
    }



}

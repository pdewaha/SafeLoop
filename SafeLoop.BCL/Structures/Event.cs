using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using SafeLoop.BCL.Nightscout;
using SafeLoop.Common;
using SafeLoop.Loop;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace SafeLoop.BCL
{
    public class Event : CloudEntity
    {
        public new const string DOCUMENT = "Events/{session}/history/{id}";

        public enum DELIVERY
        {
            UNDEFINED = 0,
            CLOUD = 1,
            SMS = 2
        }

        public enum SOURCE
        {
            UNDEFINED = 0,
            APS = 1,
            SAFELOOP = 2,
            HUMAN = 3,
        }

        public enum STATE
        {
            UNDEFINED =0,
            SAVED = 1,
            PENDING = 2,
            EXECUTING = 3,
            SUCCESS = 4,
            FAILED = 5
        }

        public enum DESTINATION
        {
            MASTER = 0,
            SLAVE = 1,
            ALL = 2
        };

  
//        public string rid { get; set; }
        public string label { get; set; }
        public DELIVERY deliveryMethod { get; set; }
        public DateTimeOffset? executionTimeout { get; set; }

        //public string message { get; set; }
        public Dictionary<string, string> context { get; set; }
        public Dictionary<string, string> additional { get; set; }

        //  public string log { get; set; }
        public SOURCE source { get; set; }        
        public long index { get; set; }
        public Transaction transaction { get; set; }

        public DESTINATION destination { get; set; }
        public STATE state { get; set; }

        public virtual string getTag() => TAG;

        public Event()
        {
        }

        public virtual Event createNew(NSTreatment pT)
        {
            createNew(SOURCE.APS, DESTINATION.MASTER);

            this.deliveryMethod = DELIVERY.CLOUD;
           // this.rid = pT.NsclientId.Value.ToString();
            this.datetime = pT.CreatedAt.Value;
            this.state = Event.STATE.SUCCESS;
            this.synced = false;
            this.creator = SL.getDevice();
            this.creator.author = pT.EnteredBy == null || pT.EnteredBy.ToLower().Contains("aps") ? "AAPS" : pT.EnteredBy;
            this.destination = (long)DESTINATION.MASTER;
          
            return this;
        }
        public bool hasTransaction()
        {
            return this.transaction != null;

}
        public STATE getState()
        {
            return this.state;
        }

        public bool isSuccess()        {
            return getState().Equals(STATE.SUCCESS);
        }

        public void setSilenceMode(bool pSilence)
        {
            if (this is ExecutionEvent)
                this.getTransaction().silenceMode = pSilence;

        }

        public bool isSilent()
        {
            return this is ExecutionEvent && this.getTransaction().silenceMode;
        }

        public bool isFinished()
        {
            return this.getState().Equals(STATE.FAILED) || this.getState().Equals(STATE.SUCCESS);
        }

        public virtual bool shouldShowDetail()
        {
            return false;
        }

        public DELIVERY getDeliveryMethod()
        {
            return (DELIVERY)this.deliveryMethod;
        }

        public void changeState(STATE pState, Transaction.STATE pTransactionState)
        {
            this.state = pState;

            if (this.transaction != null)
                this.transaction.state = pTransactionState;
        }

        public string getPrettyDateDelta(bool pToLocal=false)
        {
            return CommonUtils.getPrettyDateDelta(pToLocal ? getDate().ToLocalTime() : getDate());

        }
        public void set(string pKey, double pValue)
        {
            this.set(pKey, pValue.ToString());
        }

        public void set(string pKey, string pValue)
        {
            if (this.context == null)
                this.context = new Dictionary<string, string>();

            this.context[pKey] = pValue;
        }
        public Dictionary<string, string> getAdditionnalInformation()
        {
            return additional;
        }

        public void AddExplanation(string pKey, string pValue)
        {
            this.additional[pKey] = pValue;
        }


        public string getString(string pKey)
        {

            return this.context.ContainsKey(pKey) ? this.context[pKey].ToString() : null;
        }

        public bool has (string pKey)
        {
            return this.context.ContainsKey(pKey);
        }
        public double getDouble(string pKey, double? pDefault = null)
        {
            if (this.context.ContainsKey(pKey))
                return Convert.ToDouble(this.context[pKey]);

            if (pDefault.HasValue)
                return pDefault.Value;

            throw new Exception("Couldn't find key ("+pKey+") in event");
        }

        public void mergeAdditional(Dictionary<string, string> pInfo)
        {
            foreach (KeyValuePair<string, string> kvp in pInfo)
                this.additional[kvp.Key] = kvp.Value;
        }

        public SOURCE getSource()
        {
            return (SOURCE)this.source;
        }

        public virtual string getDescription()
        {
            return "No description set";
        }
    

        protected Event createNew(SOURCE pSource, DESTINATION pDestination)
        {
            this.deliveryMethod = (int) DELIVERY.UNDEFINED;
            this.id = Guid.NewGuid().ToString();
            this.tag = this.getTag();
            this.source = pSource;
            this.state = STATE.UNDEFINED;
            this.datetime = DateTimeOffset.UtcNow;
            this.context = this.context ?? new Dictionary<string, string>();
            this.additional = this.additional ?? new Dictionary<string, string>();
            this.synced = false; // !SL.settings.haveWorkingNightscout();
            this.label = this.getLabel();
        
            this.destination = pDestination;

            return this;
        }

        public void triggerStatusRefresh(bool pLoopToo = true)
        {
            SL.bus.post<ReRunStatusUpdate>(new ReRunStatusUpdate(pLoopToo), true);
        }


        public virtual string getLabel()
        {
            return null;

        }

        public Transaction getTransaction()
        {
            return transaction;
        }
        /*
        protected NSDocument createNSDocument(string pNSEventType)
        {
            var doc = new NSDocument();

            doc.Add("eventType", pNSEventType);
            doc.Add("enteredBy", creator.author);
            doc.Add("SLEventID", this.id);

            return doc;
        }*/


        public override string ToString()
        {
            return this.getDescription();
        }


        
        public static List<Event> normalizeEvents(IEnumerable<Event> pEs)
        {
            var result = new List<Event>();

         //   var events = new List<Event>(pEs);

            foreach (var item in pEs)
                result.Add(item.normalize<Event>());
            
            return result;
        }
      

        public override T normalize<T>() //where T : Event, new()
        {

            if (this.isNormalized<T>())
                return this as T;

            base.normalize<T>();

            var evt = Utils.instanciateByString(this.tag) as Event;

            CommonUtils.copyObject(this, evt);
         
            return evt as T;
        }


        public static async Task<Event> fetch(string pID)
        {

            var o = await CloudEntity.fetch<Event>(pID); // SL.fs.store.Collection("Events").Document(pID).GetAsync(Source.Server);

            /*            if (result == null || result.Data.ContainsKey("tag")==false)
                            return null;*/

            if (o == null || o.tag == null)
                return null;

            o = o.normalize<Event>();

            return o;
            /*
            var assembly = Assembly.GetExecutingAssembly();
            var t = assembly.GetTypes().First(x => x.Name == o.tag);
            var e = typeof(Event).GetMethod("map").MakeGenericMethod(new[] { t }).Invoke(null, new[] { null, pData }) as Event;

            if (e != null)
                e.setID(pID);

            return (e != null) ? e.normalize<Event>() : null;
            
            // Event e = map(result.Data["tag"].ToString(), result, null);
            var assembly = Assembly.GetExecutingAssembly();
            var t = assembly.GetTypes().First(x => x.Name == result.Data["tag"].ToString());
            var e = typeof(Event).GetMethod("map").MakeGenericMethod(new[] { t }).Invoke(null, new[] { result, null }) as Event;

            if (e != null)
                e.setID(pID);

            return (e != null) ? e.normalize<Event>() : null;*/
        }

        public static Event deserialize(string pID, string pData)
        {
            var o = JsonConvert.DeserializeObject<Event>(pData);

            if (o == null || o.tag==null)
                return null;

            var assembly = Assembly.GetExecutingAssembly();
            var t = assembly.GetTypes().First(x => x.Name == o.tag);
            var e = typeof(Event).GetMethod("map").MakeGenericMethod(new[] { t }).Invoke(null, new[] { null, pData }) as Event;

            if (e != null)
                e.setID(pID);

            return (e != null) ? e.normalize<Event>() : null;
        }


        public virtual bool update(bool pIncludeTransaction)
        {
            if (pIncludeTransaction)
                return this.update<Event>(true, new { transaction = this.transaction, state = this.state, index = this.index, updated = this.datetime, updater = SL.getDevice(), version = this.version + 1 });
            else
                return this.update<Event>(true, new { state = this.state, index = this.index, updated = this.datetime, updater = SL.getDevice(), version = this.version + 1 });
        }

        public static Event map<T>(ICloudDocumentSnapshot pDoc, string pData) where T : Event, new()
        {
            return pDoc != null ? pDoc.ToObject<T>() : JsonConvert.DeserializeObject<T>(pData);      
        }
        /*
        public bool Equals(NSTreatment obj)
        {
            return obj.Equals(this);
        }
        */
     
        public static T spawnFromStatus<T>(BCL.Status pStatus, DateTimeOffset? pOptionalDateIndiciation=null) where T : Event, new()
        {

            if (pStatus != null && pStatus.isActualStatus())
                return new T() { index = pStatus.getTimeIndex() };

            if (pStatus != null && pStatus.isActualStatus() && pOptionalDateIndiciation.HasValue && pOptionalDateIndiciation.Value > pStatus.datetime)
                return new T() { index = pStatus.getTimeIndex() };

            if (pOptionalDateIndiciation.HasValue)
                return new T() { index = SafeLoop.Loop.Utils.generateTimeIndex(pOptionalDateIndiciation.Value) };

            return new T() { index = SafeLoop.Loop.Utils.generateTimeIndex(DateTimeOffset.UtcNow) };
        }


    }
}
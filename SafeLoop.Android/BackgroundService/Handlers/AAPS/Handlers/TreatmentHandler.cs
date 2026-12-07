using BCL.Common;
using SafeLoop.BCL;
using SafeLoop.BCL.Nightscout;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
 
using SafeLoop.Droid.Messages;
using Newtonsoft.Json;
using SafeLoop.Loop;

namespace SafeLoop.Droid.Background
{
    public class TreatmentHandler : AAPSHandler
    {

        private readonly AsyncLock m_lock = new AsyncLock();


        public const string TAG = "TreatmentHandler";

        private List<string> idFilter;
        ProxyPump pump;
        public static long lastID;

        public TreatmentHandler(ifContext pContext) : base(pContext)
        {
            pump = (pContext as BackgroundService).getPump().getRealPump() as ProxyPump;
        }

        //Correction Bolus


        public bool execute(List<NSTreatment> pT, bool pIsDelta)
        {
            var idFilter = new List<string>();

            var treatments = pT.OrderBy(x => x.NsclientId.HasValue ? x.NsclientId.Value : 0).ThenBy(x=> (x.CreatedAt.HasValue ? x.CreatedAt : null));

            foreach (var t in treatments)
            {
                try
                {

                    if (t.NsclientId.HasValue == false || t.CreatedAt.HasValue == false)
                    {
                        Log.c(TAG, "No remote ID or timedate");
                        continue;
                    }
                    /*
                    if (ORMCapsule.remoteIdExists(t.NsclientId.Value.ToString()) || idFilter.Contains(t.NsclientId.Value.ToString()))
                    {
                        result.Add(CommunicationResult.generateByState(t.EventType, CommunicationResult.STATE.FILTERED, t.NsclientId, "Exists already", t));
                        continue;
                    }*/

                    idFilter.Add(t.NsclientId.Value.ToString());

                    if (SL.storage.getIntValue(Storage.LAST_AAPS_EVENT, 0) >= t.NsclientId.Value)
                    {
                        Log.d(TAG, "Ignoring treatment, filtered");
                        continue;
                    }

                    SL.storage.setIntValue(Storage.LAST_AAPS_EVENT, t.NsclientId.Value);

                    Event e = interpret(t);

                    if (e == null)
                    {
                        Log.d(TAG, "Ignoring treatment, no tracking for this one");
                        continue;
                    }


                    Log.d(TAG, "Received new event (" + e.getTag() + ")");

                    e.state = Event.STATE.SUCCESS;
                    e.saveAs<Event>(true);

                    SL.bus.post<EventUpdate>(new EventUpdate(e));


                }
                catch (Exception e)
                {
                    Log.c(TAG, "Had error during Treatment handling (" + e.Message + ")", e.ToString());
                }

            }
            return true;
        }



        protected Event interpret(NSTreatment pT)
        {
            switch (pT.EventType)
            {


                case "Temp Basal":

                    if (this.context.getCloudSettings().loopConfiguration.status.isActive(LoopStatus.STATUS.AAPS))
                    {
                        var changes = false;

                        if ((pT.Duration.HasValue == false || pT.Duration.Value == 0))
                        {
                            pump.temporaryBasal = null;
                            if (this.context.getStatus().isActualStatus())
                            {
                                this.context.getStatus().metrics.insulin.basal.applyChange(this.context.getStatus().metrics.insulin.basal.planned.dose.Value, this.context.getStatus().metrics.datetime);
                                this.context.getStatus().metrics.save();
                                /*
                                Store.save<Metrics>(this.context.getStatus().metrics, this.context.getStatus().index.ToString(), false);
                                Store.save<MetricsDigest>(this.context.getStatus().metrics.digest(), this.context.getStatus().index.ToString(), false);*/
                                changes = true;
                            }
                            
                        }

                        if (pT.Duration.HasValue && pT.Duration.Value > 0)
                        {
                            pump.temporaryBasal = new Loop.StretchedDose() { duration = pT.Duration.Value, datetime = pT.CreatedAt.Value, type = Loop.StretchedDose.TYPE.TBASAL };
                            pump.temporaryBasal.setRate(pT.Absolute.Value);

                            if (this.context.getStatus().isActualStatus())
                            {
                                this.context.getStatus().metrics.insulin.basal.applyChange(pump.temporaryBasal.rate / 12d, this.context.getStatus().metrics.datetime);
                                this.context.getStatus().metrics.save();
                                /*                                Store.save<Metrics>(this.context.getStatus().metrics,  this.context.getStatus().index.ToString(), false);
                                                                Store.save<MetricsDigest>(this.context.getStatus().metrics.digest(), this.context.getStatus().index.ToString(), false);*/
                                changes = true;
                            }
                        }

                        if (changes) 
                            rerunStatus();
                    }

                    break;

                case "Temporary Target":

                   /*
                    if ((pT.Duration.HasValue == false || pT.Duration.Value == 0))
                        return new EventCancelTemporaryTarget().createNew(pT);

                    if (pT.Duration.HasValue && pT.Duration.Value > 0 && pT.TargetTop.HasValue && pT.TargetTop.Value > 0 && pT.TargetBottom.HasValue && pT.TargetBottom.Value > 0)
                        return new EventTemporaryTarget().createNew(pT);
                     
                    */
                    break;

                case "Profile Switch":


                    var active = NSTreatmentManager.extractProfileFromNSTreatment(pT.Profile);
                    var settings = JsonConvert.DeserializeObject<BCL.Nightscout.Profile>(pT.ProfileJson);


                    // todo carbs retrocompatibility fix.
                    settings.CarbsHr = settings.CarbsHr ?? "25";

                    var executor = new ProfileHandler(this.context);
                    var result = executor.shortcutImport(settings, active);
                    this.context.getCloudSettings().loopConfiguration.profile.name = active;
                    
                    rerunStatus();

                    break;


                case "Meal Bolus":
                case EventCorrection.NS_EVENT_TYPE:
                    
                    if (this.context.getCloudSettings().loopConfiguration.status.isActive(LoopStatus.STATUS.AAPS))
                    {
                        var found = false;
                        var recent = Store.loadRecent<Event>();

                        foreach (var correction in recent) 
                            if ((correction is ifBolusEvent && (correction as ifBolusEvent).getAsBolus().absolute == pT.Insulin.Value) && correction.datetime> DateTimeOffset.UtcNow.AddMinutes(-3) && pT.CreatedAt.HasValue && pT.CreatedAt > DateTimeOffset.UtcNow.AddMinutes(-3))
                                found = true;

                        if (found == false)
                        {
                            var evt = new EventCorrection().createNew(pT);

                            if (this.context.getStatus() != null)
                            {
                                this.context.getStatus().metrics.insulin.correction.dose += evt.getDouble("bolus");
                                this.context.getStatus().metrics.save();
                                rerunStatus();
                            }
                            return evt;
                        }
                    }
                    
                    break;

                default:
                    return null;
            }

           

            return null;
        }

        private void rerunStatus()
        {
            SL.bus.post<ReRunStatusUpdate>(new ReRunStatusUpdate(true), true);
        }
    }
}

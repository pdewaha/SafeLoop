using Android.App;
using Android.Content;
using Android.OS;
using SafeLoop.BCL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

using SafeLoop.Droid.Messages;
using System.Threading.Tasks;
using iBot.BackgroundService;
using SafeLoop.Common;
using SafeLoop.Loop;
using Result = SafeLoop.Common.Result;
using Android.Hardware;

namespace SafeLoop.Droid.Background
{
    [Service(
        Name = "org.safeloop.app.BackgroundService",
        Exported = false,
        ForegroundServiceType = Android.Content.PM.ForegroundService.TypeRemoteMessaging | Android.Content.PM.ForegroundService.TypeSpecialUse)]
    public class BackgroundService : Service, BCL.ifContext
    {
        const string TAG = "BackgroundService";

        public const string COMMAND_KEY = "command";
        public const string COMMAND_START = "start";
        public const string COMMAND_MODE_SWITCH = "modeSwitch";

        private readonly SemaphoreSlim mutex = new SemaphoreSlim(1);

        private List<iBackgroundHandler> handlers;

        private Coordinator coordinator;
        private Status status;
        private Profiles profiles;
        private CloudSettings cloudSettings;
        private SafePump pump;

        private PowerManager powerManager;
        private PowerManager.WakeLock wakeLock;

        private Notifications notifications { get { return this.getHandler<Notifications>(); } }
        private bool initialized;


        public override void OnCreate()
        {
            base.OnCreate();

            initialized = false;

            powerManager = (PowerManager)Application.Context.GetSystemService(Context.PowerService);
            wakeLock = powerManager.NewWakeLock(WakeLockFlags.Partial, "SafeLoop");

            this.handlers = new List<iBackgroundHandler>();

        
         

        }

        private void spawnHandlers()
        {
            // order is important
            this.handlers.Add(new Notifications(this));
            this.handlers.Add(new BroadcastSatellite(this));
            this.handlers.Add(new ComHandler(this));
            this.handlers.Add(new SynchronizeHandler(this));
            this.handlers.Add(new MessageBroker(this));
            this.handlers.Add(new AlarmHandler(this));
            this.handlers.Add(new TransactionSpooler(this));
            this.handlers.Add(new LoopContainer(this));
            this.handlers.Add(new DexcomHandler(this));
            this.handlers.Add(new StepMonitor(this));
            this.handlers.Add(new AAPS(this));
            this.handlers.Add(new CronHandler(this));
            this.handlers.Add(new SMSHost(this));
            this.handlers.Add(new LogUploader(this));

            Log.i(TAG, "Spawned (" + handlers.Count() + ") handlers");
        }

        public T getHandler<T>() where T : class, iBackgroundHandler
        {
            foreach (var item in this.handlers)
                if (item.GetType().Equals(typeof(T)))
                    return item as T;

            return null;
        }

        public void receiveUpdate(Update pUpdate)
        {
            foreach (var item in this.handlers)
            {
                try
                {
                    item.receiveUpdate(pUpdate);
                }
                catch (Exception e)
                {
                    Log.e(TAG, "Error during receiveUpdate on (" + item.GetType().Name + ")");
                }
            }
        }

        public void receiveIntent(Intent pIntent, int pResultcode)
        {
            foreach (var item in this.handlers)
            {
                try
                {
                    item.receiveIntent(pIntent, pResultcode);
                }
                catch (Exception e)
                {
                    Log.e(TAG, "Error during receiveIntent on (" + item.GetType().Name + ")");
                }
            }
        }

        public void registerIntentFilter(IntentFilter pFilter)
        {
            var receiver = this.getHandler<BroadcastSatellite>() as BroadcastReceiver;
            if (Android.OS.Build.VERSION.SdkInt >= Android.OS.BuildVersionCodes.Tiramisu)
                this.RegisterReceiver(receiver, pFilter, ReceiverFlags.Exported);
            else
                this.RegisterReceiver(receiver, pFilter);
        }

        async public Task<Result> executeContext(string pTag, Func<Task<Result>> pAction, bool pSerialize, bool pThreadanize=true)
        {
            var ticket = Guid.NewGuid();

            Func<Result> executionBlock = () =>
            {
                wakeLock.Acquire(Settings.WAKELOCK_TIMEOUT);
                Result result = null;

                try
                {
    
                    if (pSerialize)
                    {
                        Log.i(TAG, "Waiting on execution context (" + pTag + ") for ticket (" + ticket + ") id (" + Thread.CurrentThread.ManagedThreadId + ")");

                        if (Monitor.TryEnter(mutex, new TimeSpan(0, 0, Configuration.CONTEXT_EXECUTION_TIMEOUT_IN_S)))
                        {
                            Log.i(TAG, "Clear for execution for context (" + pTag + ") for ticket (" + ticket + ") id (" + Thread.CurrentThread.ManagedThreadId + ")");

                            try
                            {
//                                pAction().Wait();
                                result = pAction().GetAwaiter().GetResult();
                                //result = new Result(true, "Asnychronious execution context call ("+pTag+") returned");
                            }
                            finally
                            {
                                Monitor.Exit(mutex);
                            }
                        }
                        else
                        {
                            Log.w(TAG, "Semaphore wait timeout");
                            result = new Result(false, "Couldn't execute (" + pTag + ") with ticket (" + ticket + "), wait timeout");
                        }
                    }   else
                    {
                        Log.i(TAG, "Directly executing without synching context (" + pTag + ") for ticket (" + ticket + ") id (" + Thread.CurrentThread.ManagedThreadId + ")");
                        result = pAction().GetAwaiter().GetResult();
                    }

                    if (result == null)
                        Log.w(TAG, "Done executing context (" + pTag + ") for ticket (" + ticket + ") returned null");
                    else
                        Log.i(TAG, "Done executing (" + pTag + ") for ticket (" + ticket + ") " + (result.isSuccess() ? "SUCCESS: " : "FAIL: ") + result.getMessage() ?? "<no message>");

                }
                catch (Exception e)
                {
                    Log.e(TAG, "Error during execution context (" + ticket + ") for (" + pTag + ") with (" + e.Message + ")");
                }
                finally
                {
                    wakeLock.Release();                  
                }

                return result;
            };

            if (pThreadanize && Android.OS.Looper.MainLooper?.IsCurrentThread == true)
            {
                Log.i(TAG, "Executing context (" + pTag + ") in new thread");
                new Thread(() => executionBlock()).Start();
                return new Result(true, "Execution (" + pTag + ") thread started");
            }
            else
            {
                Log.i(TAG, "Executing context (" + pTag + ") in current thread");
                return executionBlock();
            }


            return null;
        }

        public override void OnDestroy()
        {
            stopHandlers();

            base.OnDestroy();
        }


        public Coordinator GetCoordinator()
        {
            return this.coordinator;
        }

        public bool hasProfiles()
        {
            return profiles != null;
        }

        public Profiles getProfiles()
        {
            if (this.profiles == null)
                this.profiles = CloudEntity.get<Profiles>();

            return profiles;
        }

        public void setProfiles(Profiles pProfiles)
        {
            Log.i(TAG, "Setting new profiles in backgroundservice");
            profiles = pProfiles;
        }

        public SafePump getPump()
        {
            return this.pump;
        }

        public Status getStatus()
        {
            return status;
        }

        public void setStatus(StatusUpdate pStatusUpdate)
        {
            status = pStatusUpdate.get();
        }

        public CloudSettings getCloudSettings()
        {
            if (this.cloudSettings == null)
                this.cloudSettings = CloudEntity.get<CloudSettings>();

            return this.cloudSettings;
        }

        public void setCloudSettings(CloudSettings pS)
        {
            this.cloudSettings = pS;
        }

        public override void OnStart(Intent intent, int startId)
        {

        }

        async public Task changeMode(bool pInMasterMode)
        {
            if (await this.stopHandlers() == false)
                Log.e(TAG, "Couldn't stop background handlers");

            if (await this.startHandlers(pInMasterMode) == false)
                Log.e(TAG, "Couldn't restart background handlers");
        }

        public bool inMasterMode()
        {
            return SL.storage.getDeviceID().Equals(this.getCloudSettings()?.masterDeviceID) && SL.session.finishedSetup();
        }

        public override StartCommandResult OnStartCommand(Android.Content.Intent intent, StartCommandFlags flags, int startId)
        {

            base.OnStartCommand(intent, flags, startId);


            if (SL.isInited() == false)
            {
                new SL(this).Init();
            }



            if (SL.session.haveSession() == false)
            {
                stop();

                return StartCommandResult.NotSticky;
            }

            if (initialized == false)
            {
                coordinator = Coordinator.get();
                pump = new SafePump(new ProxyPump(this));

                spawnHandlers();

                var notificationId = this.getHandler<Notifications>().getIDFor(Notifications.CHANNEL_BACKGROUNDSERVICE);
                var notification = this.getHandler<Notifications>().createOngoingBackgroundServiceNotification("SafeLoop", "Loading...", true).Build();
                if (Android.OS.Build.VERSION.SdkInt >= Android.OS.BuildVersionCodes.Q)
                {
                    StartForeground(
                        notificationId,
                        notification,
                        Android.Content.PM.ForegroundService.TypeRemoteMessaging | Android.Content.PM.ForegroundService.TypeSpecialUse);
                }
                else
                {
                    StartForeground(notificationId, notification);
                }

                start();

                initialized = true;

                return StartCommandResult.Sticky;
            }

            return StartCommandResult.NotSticky;
        }

        private async Task start()
        {

            Task.Run(async () =>
            {
                try
                {
                    if (await this.startHandlers(this.inMasterMode()) == false)
                        throw new Exception("Error during handler startup");

                    if (SL.session.finishedSetup())
                        SL.bus.post<StatusLoadRequest>(new StatusLoadRequest(false));

                    this.getHandler<Notifications>().updateNotification();

                }
                catch (Exception e)
                {
                    Log.e(TAG, "Error during backgroundservice subroutine start (" + e.Message + ")", e);
                    this.getHandler<Notifications>().createErrorNotification("Safeloop error", "Could not initialize");
                    this.stop();
                }
            });
        }


        public void stop()
        {
            stopHandlers();
            StopForeground(true);
            StopSelf();
        }


        async private Task<bool> startHandlers(bool pInMasterMode)
        {
            try
            {

                foreach (var item in this.handlers)
                    if (await item.start() == false)
                    {
                        Log.e(TAG, "Error during start of background handler (" + item.GetType().Name + ")");
                        return false;
                    }
            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during start of handlers");
                return false;
            }

            return true;
        }

        async private Task<bool> stopHandlers()
        {
            foreach (var item in this.handlers)
            {
                try
                {
                    item.stop();
                }
                catch (Exception e)
                {
                    Log.e(TAG, "Error during stop of handler (" + item.GetType().Name + ")");
                }
            }

            return true;
        }



        public void removeAlarmNotification()
        {
            var id = notifications.getIDFor(Notifications.CHANNEL_ALARMS);
            if (id != 0)
                notifications.getNotificationManager().Cancel(id);

        }

        public T spawnEvent<T>(DateTimeOffset? pOptionalDateIndiciation = null) where T : Event, new()
        {
            return Event.spawnFromStatus<T>(this.getStatus(), pOptionalDateIndiciation);
        }

        public override IBinder OnBind(Intent intent)
        {
            return null;
        }

        public static bool isBackgroundServiceRunning()
        {
            ActivityManager manager = (ActivityManager)Application.Context.GetSystemService(Android.Content.Context.ActivityService);

            foreach (var service in manager.GetRunningServices(int.MaxValue))
            {
                if (service.Service.ShortClassName.Contains(typeof(BackgroundService).Name))
                {
                    return true;
                }
            }

            return false;
        }

        public static bool startBackground(Context pContext)
        {
            if (BackgroundService.isBackgroundServiceRunning() == false)
            {                    
                var bsIntent = new Android.Content.Intent(Application.Context, typeof(BackgroundService));

                bsIntent.PutExtra(BackgroundService.COMMAND_KEY, BackgroundService.COMMAND_START);

                pContext.StartForegroundService(bsIntent);

                return true;
            }

            if (SL.isInited() == false)
                return true;

            return false;
        }

        public iLoopInterface getLoopInterface()
        {
            return this.getHandler<LoopContainer>() as iLoopInterface;
        }
    }
}

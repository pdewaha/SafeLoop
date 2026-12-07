using Android.App;
using Android.Content;
using Android.Media;
using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.Common;
using SafeLoop.Droid.Background;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SafeLoop.Droid.Background
{
    class Notifications : BackgroundHandler
    {

        public const string TAG = "Notifications";

        public const string CHANNEL_ERRORS = "ErrorChannel";
        public const string CHANNEL_SILENT_SUCCESS = "SilentsuccessChannel";
        public const string CHANNEL_SUCCESS = "SuccessChannel";
        public const string CHANNEL_PROGRESS = "ProgressChannel";
        public const string CHANNEL_SILENT_PROGRESS = "SilentProgressChannel";
        public const string CHANNEL_BACKGROUNDSERVICE = "BackgroundService";
        public const string CHANNEL_ALARMS= "Alarms";
        public const string CHANNEL_WARNINGS = "Warnings";

        private int progressIDTracker;
        private NotificationManager nm;
        private Dictionary<string, Notification.Builder> builders;

        public Notifications(BackgroundService pService) : base (pService)
        {
            nm = service.GetSystemService(Context.NotificationService) as NotificationManager;
            progressIDTracker = (new Random()).Next();
        }

        async public override Task<bool> start()
        {
            return await base.start();
        }

        public NotificationManager getNotificationManager()
        {
            return nm;
        }


        public DateTimeOffset? getNextFetchDate()
        {
            DateTimeOffset? nextDateFetch = SL.storage.GetDateTimeValue(Storage.ALARM_NEXT_ACTION, null);

            if (nextDateFetch.HasValue && nextDateFetch > DateTimeOffset.Now)
                return nextDateFetch.Value;

            if (this.service.getStatus() != null)
            {
                var nextFetch = this.service.getStatus().getDate().AddMinutes(5);
                return nextFetch > DateTimeOffset.Now ? nextFetch : (DateTimeOffset?)null;
            }

            return null;
        }


        public Notification buildNotification(string pTitle, string pText, bool pIndetermineProgressbar = false)
        {

            var nextFetch = getNextFetchDate();
            var lastData = this.service.getStatus();

            var title = pTitle;

            if (title == null)
            {
                if (lastData != null && lastData.bg.HasValue)
                {
                    if (lastData.delta.HasValue)
                    {
                        title = String.Format("BG: {0}{1} Delta: {2}", lastData.bg.Value, lastData.getBGTrend(), lastData.delta);
                    }
                    else
                    {
                        title = String.Format("BG: {0}", lastData.bg.Value);
                    }
                }
            }

            var description = pText;

            if (title == null && nextFetch.HasValue)
            {
                var delta = nextFetch.Value - DateTimeOffset.Now;
                title = string.Format("Updating in {0}{1}", CommonUtils.TimeSpanToStringValue(delta, false), CommonUtils.TimeSpanToStringUnit(delta, true, false));
            }

            if (title == null)
            {
                title = "Waiting for refresh";
            }

            if (description == null && lastData != null)
            {
                if ((DateTimeOffset.UtcNow - lastData.getDate()).TotalMinutes > 15)
                    description = string.Format("Stale data from {0}", lastData.getDate().LocalDateTime.ToString("HH:mm"));
                else
                    description = string.Format("Data from {0}", lastData.getDate().LocalDateTime.ToString("HH:mm")); //Utils.TimeSpanToStringValue(dataManager.getAge()), Utils.TimeSpanToStringUnit(dataManager.getAge())
            }

            if (description == null)
            {
                description = "No valid data yet";
            }


            Notification.Builder builder;

            if (lastData != null)
            {
                builder = this.service.getHandler<Notifications>().setMainNotification(lastData);

                if (pIndetermineProgressbar)
                {
                    builder.SetProgress(0, 0, true);
                }
                else
                {
                    builder.SetProgress(0, 0, false);
                }
            }
            else
                builder = pTitle!=null && pText!=null ? this.createOngoingBackgroundServiceNotification(pTitle, pText, pIndetermineProgressbar) : createMainBackgroundNotification();

            return builder.Build();
        }

        public Notification.Builder createMainBackgroundNotification()
        {
            var title = "Safeloop ready";
            var message = "Awaiting data";
            var progress = true;

            if (SL.session.haveSession() == false)
            {
                title = "Safeloop";
                message = "Please login to start";
                progress = false;
            }

            if (SL.session.finishedSetup() == false)
            {
                title = "Safeloop";
                message = "Please finalize setup to start";
                progress = false;
            }

            return this.createOngoingBackgroundServiceNotification(title, message, progress);
        }

        public Notification.Builder createAAPCommandserviceResult(string pTitle, string pDescription, string pChannelID)
        {

            var builder = this.service.getHandler<Notifications>().getBuilder(pChannelID);

            var intent = new Intent(service, typeof(MainActivity));
            intent.PutExtra("fragment", EventFragment.TAG);
            intent.SetAction(Guid.NewGuid().ToString());
            intent.SetFlags(ActivityFlags.SingleTop | ActivityFlags.ClearTop);

            var pintent = PendingIntent.GetActivity(service, 0, intent, PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);

            builder.SetContentIntent(pintent);
            //            builder.auto    
            builder.SetContentText(pDescription);
            builder.SetContentTitle(pTitle);
            builder.SetAutoCancel(true);
            builder.SetSmallIcon(Resource.Drawable.ic_icon);
            builder.SetProgress(0, 0, false);

            return builder;
        }



        public Notification.Builder createProgressNotification(string pTitle, string pDescription, string pChannelID)
        {

            var builder = this.service.getHandler<Notifications>().getBuilder(pChannelID);

            builder.SetContentTitle(pTitle);
            builder.SetContentText(pDescription);
            builder.SetSmallIcon(Resource.Drawable.ic_icon);
            builder.SetTimeoutAfter(1000);

            return builder;
        }
        /*
        public Notification.Builder createAlarmNotification(EventAlarm pE, string pChannelID)
        {


            Implent logic for alarms without transaction job

            var intent = new Intent(context, typeof(MainActivity));
            intent.PutExtra("fragment", EventFragment.TAG);
            var pintent = PendingIntent.GetActivity(context, 0, intent, PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);

            var builder = notifications.getBuilder(pChannelID);

            builder.SetContentTitle(pE.getLabel());

            builder.SetContentText(pR.getMessage());

            builder.SetProgress(0, 0, false);
            builder.SetContentIntent(pintent);
            builder.SetSmallIcon(Resource.Drawable.ic_icon);
            builder.SetAutoCancel(true);

            if (pR.isSuccess())
            {
                builder.SetTimeoutAfter(BCL.Settings.AUTO_CANCEL_SUCCESSFUL_NOTIFICATION);
            }
            
            return builder;
        }
    */

        public Notification.Builder createTransactionFinished(Event pE, Transaction pT, SafeLoop.Common.Result pR, string pChannelID)
        {

            /*            // Not needed anymore, but keep it, never know
                        Intent message = new Intent(Settings.BROADCASTCHANNEL_AAPS_SERVICEPROGRESS);

                        message.PutExtra(BackendReceiver.INTENT_PROGRESS, pTransaction.getProgress());
                        message.PutExtra(BackendReceiver.INTENT_JOBDESCRIPTION, pTransaction.getActualJob().GetDescription());
                        message.PutExtra(BackendReceiver.INTENT_TRANSACTIONDESCRIPTION, pTransaction.getDescription());
                        message.PutExtra(BackendReceiver.INTENT_TRANSACTIONID, pTransaction.getID());

                        Android.Support.V4.Content.LocalBroadcastManager.GetInstance(this).SendBroadcast(message);
              */

            var intent = new Intent(this.service, typeof(MainActivity));
            intent.PutExtra("fragment", EventFragment.TAG);
            var pintent = PendingIntent.GetActivity(this.service, 0, intent, PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);

            var builder = this.service.getHandler<Notifications>().getBuilder(pChannelID);
            builder.SetContentTitle(pE.getDescription());

            if (pR.isSuccess())
                builder.SetContentText("Executed successfully");
            else
                builder.SetContentText("Failed, " + pR.getMessage());

            builder.SetProgress(0, 0, false);
            builder.SetContentIntent(pintent);
            builder.SetSmallIcon(Resource.Drawable.ic_icon);
            builder.SetAutoCancel(true);

            if (pR.isSuccess())
            {
                builder.SetTimeoutAfter(BCL.Settings.AUTO_CANCEL_SUCCESSFUL_NOTIFICATION);
            }

            return builder;
        }

        public void updateNotification(string pTitle = null, string pText = null, bool pIndetermineProgressbar = false)
        {
            try
            {
                var notification = buildNotification(pTitle, pText, pIndetermineProgressbar);

                if (notification != null)
                {
                    getNotificationManager().Notify(getIDFor(Notifications.CHANNEL_BACKGROUNDSERVICE), notification);
                }
            }
            catch (Exception e)
            {
                Log.e(TAG, "Had exception during updateNotification (" + e.Message + ")", e);
            }
        }

        // Main notification
        public Notification.Builder createOngoingBackgroundServiceNotification(string pTitle, string pDescription, bool pProgressIndicator)
        {

            var builder = getBuilder(Notifications.CHANNEL_BACKGROUNDSERVICE);

            builder.SetContentTitle(pTitle);
            builder.SetContentText(pDescription);
            builder.SetSmallIcon(Resource.Drawable.ic_icon);
            builder.SetProgress(0, 0, pProgressIndicator);

            return builder;
        }

        public Notification.Builder setMainNotification(Status pStatus)
        {
            RemoteViews remoteView = new RemoteViews(this.service.PackageName, Resource.Layout.MainNotification);

            var builder = this.service.getHandler<Notifications>().getBuilder(Notifications.CHANNEL_BACKGROUNDSERVICE);

            // Set text color to white for visibility on dark notification backgrounds
            var textColor = Android.Graphics.Color.White;

            remoteView.SetTextViewText(Resource.Id.MainNotificationBG, pStatus.bg.HasValue ? pStatus.bg.ToString() : "---");
            remoteView.SetTextColor(Resource.Id.MainNotificationBG, textColor);

            remoteView.SetTextViewText(Resource.Id.MainNotificationUL, pStatus.delta.HasValue ? pStatus.getBGTrend(true) : "--");
            remoteView.SetTextColor(Resource.Id.MainNotificationUL, textColor);

            remoteView.SetTextViewText(Resource.Id.MainNotificationUR, string.Format("iob: {0:0.0}", pStatus.metrics.getInsulinOnBoard()));
            remoteView.SetTextColor(Resource.Id.MainNotificationUR, textColor);

            remoteView.SetTextViewText(Resource.Id.MainNotificationLL, pStatus.metrics.analysis.probableBG.HasValue ? string.Format("Eventual: {0:0}", pStatus.metrics.analysis.probableBG.Value) : "");
            remoteView.SetTextColor(Resource.Id.MainNotificationLL, textColor);

            remoteView.SetTextViewText(Resource.Id.MainNotificationLR, pStatus.metrics.analysis.insulinRequirement.HasValue ? string.Format("Req: {0:0.0}", pStatus.metrics.analysis.insulinRequirement.Value) : "");
            remoteView.SetTextColor(Resource.Id.MainNotificationLR, textColor);

            var intent = new Intent(service, typeof(MainActivity));
            var pintent = PendingIntent.GetActivity(service, 0, intent, PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);

            builder.SetContentIntent(pintent);
            builder.SetSmallIcon(Resource.Drawable.ic_icon);
            builder.SetCustomContentView(remoteView);
            builder.SetStyle(new Notification.DecoratedCustomViewStyle());

            var subtext = "";

            if ((DateTimeOffset.UtcNow - pStatus.getDate()).TotalMinutes > 15)
                subtext = string.Format("Stale data from {0}", pStatus.getDate().LocalDateTime.ToString("HH:mm"));
            else
                subtext = string.Format("{0}", pStatus.getDate().LocalDateTime.ToString("HH:mm"));

            builder.SetSubText(subtext);

            return builder;
        }

        public Notification.Builder createTransactionNotification(Event pEvent, Transaction pTransaction, bool pAutoCancel = false)
        {
            var builder = this.service.getHandler<Notifications>().getBuilder(Notifications.CHANNEL_SILENT_PROGRESS);
            var progress = 50; //C,onvert.ToInt32(Math.Round(pTransaction.getProgress() * 100d));
            builder.SetSmallIcon(Resource.Drawable.ic_icon);
            builder.SetProgress(10 + 100, 10 + progress, false);
            //       builder.SetContentText("[" + (pTransaction.getJobCount() - pTransaction.getOpenJobCount() + 1).ToString() + "/" + pTransaction.getJobCount() + "]");
            builder.SetContentTitle(pEvent.getDescription());

            //builder.SetAutoCancel(pAutoCancel);
            if (progress >= 1)
            {
                builder.SetTimeoutAfter(20);
                builder.SetAutoCancel(true);
            }
            else
            {
                builder.SetTimeoutAfter(-1);
                builder.SetAutoCancel(false);
            }


            return builder;


        }

        public Notification.Builder createAlarmNotification(string pTitle, string pDescription, Alerts.INTENSITY pIntensity)
        {

            var builder = this.service.getHandler<Notifications>().getBuilder(pIntensity.Equals(Alerts.INTENSITY.SEVERE) ? Notifications.CHANNEL_ALARMS : Notifications.CHANNEL_WARNINGS);

            builder.SetContentTitle(pTitle);
            builder.SetContentText(pDescription);
            builder.SetSmallIcon(Resource.Drawable.ic_icon);
            //    builder.SetProgress(0, 0, true);

            return builder;
        }

        public void createErrorNotification(string pTitle, string pDescription)
        {

            var builder = this.service.getHandler<Notifications>().getBuilder(CHANNEL_ERRORS);

            builder.SetContentTitle(pTitle);
            builder.SetContentText(pDescription);
            builder.SetSmallIcon(Resource.Drawable.ic_icon);

            getNotificationManager().Notify(getIDFor(CHANNEL_ERRORS), builder.Build());
        }

        public int incrementProgressID()
        {
            return ++progressIDTracker;
        }

        public int getIDFor(string pChannelID)
        {
            if (pChannelID.Equals(Notifications.CHANNEL_PROGRESS))
                return progressIDTracker;

            if (pChannelID.Equals(Notifications.CHANNEL_WARNINGS) || pChannelID.Equals(Notifications.CHANNEL_ALARMS))
                return Math.Abs(Notifications.CHANNEL_ALARMS.GetHashCode());

            return Math.Abs(pChannelID.GetHashCode());
        }

        public Notification.Builder getBuilder(string pChannelID)
        {

            createOrGetChannel(pChannelID);

            return new Notification.Builder(service, pChannelID);
        }


        private NotificationChannel createOrGetChannel(string pChannelID)
        {
        

            NotificationChannel channel = null;

            if (pChannelID.Equals(CHANNEL_ERRORS))
            {
                channel = buildChannel(pChannelID, "SafeLoop Errors", Resource.Raw.enough, NotificationImportance.High, new List<long>() { 1000, 1000, 1000, 1000, 1000 });
                channel.SetBypassDnd(true);
            }

            if (pChannelID.Equals(CHANNEL_SILENT_SUCCESS))
            {
                channel = buildChannel(pChannelID, "Silent AAPS treatments", null, NotificationImportance.High, new List<long>() { 1000, 1000, 1000 });
                channel.SetBypassDnd(false);
            }


            if (pChannelID.Equals(CHANNEL_SUCCESS))
            {
                channel = buildChannel(pChannelID, "AAPS treatments", (int?)Resource.Raw.unconvinced, NotificationImportance.High, new List<long>() { 1000, 1000, 1000 });
                channel.SetBypassDnd(false);
            }

            if (pChannelID.Equals(CHANNEL_SILENT_PROGRESS))
            {
                channel = buildChannel(pChannelID, "Transaction progress", null, NotificationImportance.High);
            }

            if (pChannelID.Equals(CHANNEL_PROGRESS))
            {
                channel = buildChannel(pChannelID, "Transaction progress", (int?)Resource.Raw.accepted, NotificationImportance.High, new List<long>() { 1000 });
            }

            if (pChannelID.Equals(CHANNEL_BACKGROUNDSERVICE))
            {
                channel = buildChannel(pChannelID, "Bloodglucose & status");
            }

            if (pChannelID.Equals(CHANNEL_ALARMS))
            {
                channel = buildChannel(pChannelID, "Bloodglucose alarms",(int?)Resource.Raw.openeyes, NotificationImportance.High, new List<long>() { 1000, 1000, 1000 }, true);
                channel.SetBypassDnd(true);
            }

            if (pChannelID.Equals(CHANNEL_WARNINGS))
            {
                channel = buildChannel(pChannelID, "Bloodglucose warnings", (int?)Resource.Raw.definite, NotificationImportance.High, new List<long>() { 500, 500, 500 }, true);
                channel.SetBypassDnd(true);
            }

            if (channel != null)
            {
                nm.CreateNotificationChannel(channel);
            }

            return channel;
        }

        private NotificationChannel buildChannel(string pID, string pTitle, int? pSoundResourceID = null, NotificationImportance pImportance = NotificationImportance.Default, List<long> pVibrationPattern =null, bool pHardAudio=false)
        {
            var audioAttributes = new AudioAttributes.Builder()
                        .SetContentType(AudioContentType.Sonification)
                        .SetUsage(AudioUsageKind.NotificationRingtone);

            if (pHardAudio)
                audioAttributes.SetFlags(AudioFlags.AudibilityEnforced);

            var channel = new NotificationChannel(pID, pTitle, pImportance);

            //channel.LightColor = Android.Resource.Color.HoloBlueBright;
            channel.LockscreenVisibility = NotificationVisibility.Public;

            if (pSoundResourceID.HasValue)
            {
                channel.SetSound(Android.Net.Uri.Parse("android.resource://" + Application.Context.PackageName + "/" + pSoundResourceID.Value), audioAttributes.Build());                
            }
            else
            {
                channel.SetSound(null, null);
            }

            if (pVibrationPattern != null)
            {
                channel.SetVibrationPattern(pVibrationPattern.ToArray());
                channel.EnableVibration(true);
            }
            return channel;
        }
    }
}
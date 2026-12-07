using Android.Graphics;
using Android.Views;
using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.Droid.Dialogs;
using System;
using System.Threading.Tasks;
 
using SafeLoop.Droid.Messages;
using SafeLoop.Common;
using SafeLoop.Loop;

namespace SafeLoop.Droid
{
    public class bgHeaderController : viewController
    {
        public const string TAG = "bgHeaderController";

        public bgHeaderController() : base()
        {
        }

        public override void OnCreate()
        {/*
            var calloutText = view.FindViewById<Android.Support.V7.Widget.AppCompatTextView>(Resource.Id.calloutText);
            calloutText.Clickable = true;
            calloutText.Click += actOnRecommendation;
            */
            var timeBox = view.FindViewById<View>(Resource.Id.dbAgeBox);
            timeBox.Clickable = true;
            timeBox.Click += actOnTimeBox;


        }
        private async void actOnTimeBox(object sender, EventArgs e)
        {

            var status = this.getStatus();

            if (status == null)
            {
                this.fragment.showToast("No status available", ViewUtils.ATTENTION_LEVEL.WARNING);
                return;
            }

            var age = CommonUtils.TimeSpanToStringValue(status.getAge(), true) + CommonUtils.TimeSpanToStringUnit(status.getAge(), true, true);


            var message = "Status Index: " +status.getTimeIndex();

            message += "\nAge: " + age;
            message += "\nDate: " + status.getDate().LocalDateTime;
            message += "\nDateIndex: " + Loop.Utils.generateTimeIndex(status.getDate());

            /*        age = Utils.TimeSpanToStringValue(DateTimeOffset.UtcNow - status.pumpDataDate, true) + Utils.TimeSpanToStringUnit(DateTimeOffset.UtcNow - status.pumpDataDate, true, true);
                    message += "\nPump data age: " + age;
                    message += "\nPump data date: " + status.pumpDataDate.LocalDateTime;*/

            /*            message += "\nLoop status: " + (status.status==null ? "<unknown>" : ((LoopStatus.STATUS) status.status.state).ToString());
                        message += "\nLoop suspension duration: " + (status.status.duration.HasValue ? status.status.duration.Value.ToString() : "<null>");
            */

            (new ConfirmationDialog(Activity, "Status age", message)).Show();
        }


        public override void timerUpdate()
        {
            if (this.getStatus()!=null)
            {
                updateVisual(this.getStatus());
                updateAgeBox(this.getStatus(), false);
            }
        }


        private async void actOnRecommendation(object sender, EventArgs e)
        {
            Log.d(TAG, "Acting on advise, invoked dialog");

            await this.showDialog(new CorrectionDialog(Activity, Event.SOURCE.SAFELOOP));
        }


        private ViewUtils.ATTENTION_LEVEL evalDirection(Status pStatus, long? pBG, long? pDelta)
        {
            if (pBG.HasValue == false || pDelta.HasValue == false)
                return ViewUtils.ATTENTION_LEVEL.NEUTRAL;

            var bg = pBG.Value;
            var delta = pDelta.Value;
            var upper = pStatus.target.high;
            var lower = pStatus.target.low;

            if (bg <= lower * 0.85)
            {
                if (delta <= 0)
                {
                    return delta < -5 ? ViewUtils.ATTENTION_LEVEL.ALERT : ViewUtils.ATTENTION_LEVEL.WARNING;
                }

                if (delta > 0)
                {
                    return delta >= 18 ? ViewUtils.ATTENTION_LEVEL.NEUTRAL : ViewUtils.ATTENTION_LEVEL.OK;
                }
            }

            if (bg >= upper * 1.15)
            {
                if (delta <= 0)
                {
                    return delta <= -18 ? ViewUtils.ATTENTION_LEVEL.NEUTRAL : ViewUtils.ATTENTION_LEVEL.OK;
                }

                if (delta > 0)
                {
                    return delta > 5 ? ViewUtils.ATTENTION_LEVEL.ALERT : ViewUtils.ATTENTION_LEVEL.WARNING;
                }
            }

            if (bg + delta * 1 > upper || bg + delta * 1 < lower)
            {
                return ViewUtils.ATTENTION_LEVEL.WARNING;
            }

            if (bg + delta * 2 > upper || bg + delta * 2 < lower)
            {
                return ViewUtils.ATTENTION_LEVEL.NEUTRAL;
            }

            return ViewUtils.ATTENTION_LEVEL.OK;
        }

        private async Task updateData(Status pStatus)
        {

            view.FindViewById<View>(Resource.Id.dbBGBox).fadeOutAndIn(() =>
            {
                view.FindViewById<View>(Resource.Id.dbAgeBox).fadeOutAndIn();
            });

            updateText(Resource.Id.dbBG, pStatus.bg, "N/A");
            updateText(Resource.Id.dbDelta, pStatus.delta, null);
            updateText(Resource.Id.dbDeltaArrow, pStatus.delta.HasValue ? pStatus.getBGTrend() : "");
            //   updateText(Resource.Id.dbDelta2, pstatus.secondLastDelta);

            var last = view.FindViewById(Resource.Id.dbDeltaBox);

            last.updateAttentionLevel(evalDirection(pStatus, pStatus.bg, pStatus.delta));
            last.setVisible(pStatus.delta.HasValue);
            //secondLast.updateAttentionLevel(evalDirection(data.bg, data.secondLastDelta));
        }

        public async void updateVisual(Status pStatus)
        {

            var bgText = view.FindViewById<TextView>(Resource.Id.dbBG);

            if (pStatus.isStalenessAtLeast(Status.STALE_LEVEL.WARNING))
            {
                bgText.PaintFlags = PaintFlags.StrikeThruText;
            }
            else
            {
                bgText.PaintFlags = 0;
            }

            if (!pStatus.isStalenessAtLeast(Status.STALE_LEVEL.DEAD))
            {              
                var alertLowBG = this.getCloudSettings().bgLowAlert;
                var warnLowBG = this.getCloudSettings().bgLowWarning;

                var warnHighBG = this.getCloudSettings().bgHighWarning;
                var alertHighBG = this.getCloudSettings().bgHighAlert;



                alerts += setMarginAttention(Resource.Id.dbBGBox, pStatus.bg, warnLowBG, warnHighBG, alertLowBG, alertHighBG, ViewUtils.ATTENTION_LEVEL.OK);

                // update predicted bg
                /*
                if (pStatus.metrics.pbg.HasValue)
                {
                    alerts += setMarginAttention(Resource.Id.dbBGPredictionLabel, (long?) pStatus.metrics.getSeries(IDS.SERIES.SYNTHETIC_BG_PREDICTION).final, warnLowBG, warnHighBG, alertLowBG, alertHighBG);
                }*/
            }

            if (pStatus.isStalenessAtLeast(Status.STALE_LEVEL.DEAD))
            {
                setBackground(Resource.Id.dbBGPredictionLabel, Resource.Drawable.BGOk);
            }

            // update age box alert

            alerts += updateAttentionLevelIfMore(Resource.Id.dbAgeBox, (int)pStatus.getStaleLevel(), (int)Status.STALE_LEVEL.WARNING, (int)Status.STALE_LEVEL.ALERT, ViewUtils.ATTENTION_LEVEL.OK);


            // Age BOX content

            updateAgeBox(pStatus, false);

            // todo alerts
        }

        public void updateAgeBox(Status pStatus, bool pForceBlink = false)
        {
            var ageLabel = view.FindViewById<TextView>(Resource.Id.dbDataAge);
            var ageUnit = view.FindViewById<TextView>(Resource.Id.dbDataAgeUnit);

            if (pStatus == null)
                return;

            var age = CommonUtils.TimeSpanToStringValue(pStatus.getAge(), false);

            var changed = false;

            if (ageLabel.Text != age)
            {
                ageLabel.Text = age;
                ageUnit.Text = CommonUtils.TimeSpanToStringUnit(pStatus.getAge(), true, false);
                changed = true;
            }

            if (changed || pForceBlink)
                view.FindViewById<View>(Resource.Id.dbAgeBox).fadeOutAndIn();

        }

        public override void dataUpdate(Status pStatus)
        {

            base.dataUpdate(pStatus);

            if (pStatus.hasData() == false)
                return;

            updateData(pStatus);
            updateVisual(pStatus);
        }
    }
}
using Android.Text;
using Android.Views;
using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.Droid.Dialogs;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
 
using System;
using SafeLoop.Common;
using SafeLoop.Droid.Messages;

namespace SafeLoop.Droid
{
    public class analyticsPreviewController : viewController
    {
        public const string TAG = "analyticsPreviewController";
        
        public analyticsPreviewController() : base()
        {
        }

        public override void OnCreate()
        {
            base.OnCreate();
           

        }

        public override void receiveUpdate(Update pUpdate)
        {
            base.receiveUpdate(pUpdate);          
        }

        public async override void dataUpdate(Status pStatus)
        {
            try
            {
                if (pStatus == null)
                    return;

                setContent(pStatus);
            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during dataupdate (" + e.Message + ")", e);
            }
        }

        private void set(int pResourceID, string pPrefix, string pValue, string pUnit, ViewUtils.ATTENTION_LEVEL pLevel=ViewUtils.ATTENTION_LEVEL.NONE)
        {
            var container = view.FindViewById<LinearLayout>(pResourceID);
            if (container == null)
                return;

            if (pValue==null)
            {
                container.setVisible(false);
                return;
            }

            container.setVisible(true);

            var prefix = container.FindViewById<TextView>(Resource.Id.prefix);
            var value = container.FindViewById<TextView>(Resource.Id.value);
            var postfix = container.FindViewById<TextView>(Resource.Id.unit);

            if (prefix == null || value == null || postfix == null) 
                return;

            prefix.Text = pPrefix;
            value.Text = pValue;
            postfix.Text = pUnit;

           // container.updateAttentionLevel(pLevel);
        }


        public async void setContent(Status pStatus)
        {
            var iob = pStatus.metrics.getInsulinOnBoard(false).Text();
            var biob = pStatus.metrics.insulin.basal.onboard.Text();
            var cob = pStatus.metrics.carb.onboard.Text();
            var ebg = pStatus.metrics.analysis.probableBG.Text();
            var ppi = pStatus.metrics.analysis.prePeakInsulin.Text();
            var drift = pStatus.metrics.glycogen.activeDrift.Text();
            var avg = pStatus.metrics.analysis.today.avgBG.Text();

            this.set(Resource.Id.apPGB, "PBG: ", ebg, "");
            this.set(Resource.Id.apDRIFT, "DRIFT: ", drift, "");
            this.set(Resource.Id.apPPI, "PPI: ", ppi, "iu");
            this.set(Resource.Id.apIOB, "IOB: ", iob, "iu");
            this.set(Resource.Id.apBIOB, "BIOB: ", biob, "iu");
            this.set(Resource.Id.apCOB, "COB: ", cob, "g");
            this.set(Resource.Id.apAVG, "AVG: ", avg, "");
        }

        /*
        private void setText(int pResourceID, string pContent, double? pValue, ViewUtils.ATTENTION_LEVEL pLevel = ViewUtils.ATTENTION_LEVEL.NONE)
        {
            var item = this.view.FindViewById<TextView>(pResourceID);

            if (item == null)
                return;

            var payload = pValue.HasValue ? string.Format(pContent, pValue.Value) : string.Format(pContent, "-");
            
            item.TextFormatted = Android.Text.Html.FromHtml(payload, FromHtmlOptions.ModeLegacy); ;
            item.updateAttentionLevel(pLevel);
        }
        */
    }
}
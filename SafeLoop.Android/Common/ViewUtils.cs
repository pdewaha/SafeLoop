using Android.App;
using Android.Content;
using Android.Graphics;
using Android.OS;
using Android.Text;
using Android.Views;
using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.Common;
using SafeLoop.Loop;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace SafeLoop.Droid
{
    public static class ViewUtils
    {
        public enum ATTENTION_LEVEL
        {
            NONE = 0,
            NEUTRAL = 1,
            OK = 2,
            WARNING = 3,
            ALERT = 4
        }

        public static string ToFormatted(this Profile pProfile)
        {
            string time = "";

            if (pProfile.getDuration()>0)
            {
                var ts = new TimeSpan(0, (int)pProfile.getDuration(), 0);
                var remainingPretty = SafeLoop.Common.CommonUtils.TimeSpanToStringValue(ts);
                var remainingPrettyUnit = SafeLoop.Common.CommonUtils.TimeSpanToStringUnit(ts, true, false);

                time = string.Format(", <b>{0}</b><i>{1}</i>", remainingPretty, remainingPrettyUnit);                
            }

            var modulation = pProfile.getModulation() != 1 ? " <b><i>(" + (pProfile.getModulation() * 100) + "%)</i></b>" : "";

            return string.Format("{0} {1} {2}", pProfile.getName(), modulation, time);
        }


        public static string ToFormatted(this Target pTarget, bool pShortform = false)
        {

            if (pTarget.isTemporary())
            {
                var ts = pTarget.deadline - DateTimeOffset.UtcNow;
                var remainingPretty = SafeLoop.Common.CommonUtils.TimeSpanToStringValue(ts);
                var remainingPrettyUnit = SafeLoop.Common.CommonUtils.TimeSpanToStringUnit(ts, true, false);

                if (pShortform)
                    return string.Format("<b>{0}</b>, <b>{1}</b><i>{2}</i>", pTarget.getAverage(), remainingPretty, remainingPrettyUnit);

                return string.Format("Target <b>{0}</b>, <b>{1}</b><i>{2}</i> remaining", pTarget.getAverage(), remainingPretty, remainingPrettyUnit);
            }

            return pShortform ? string.Format("<b>{0}</b>", pTarget.getAverage())  : string.Format("Target <b>{0}</b>", pTarget.getAverage());
        }

        public static String ToFormatted(this Loop.Bolus pB, bool pShortForm = false)
        {
            var longform = String.Format("<b>{0:0.##}</b><i>iu</i> <b>{1}</b><i>{2}</i> ago", pB.absolute, CommonUtils.dateToPrettyAge(pB.datetime, false), CommonUtils.dateToPrettyAgeUnit(pB.datetime, false, false));

            var shortform = String.Format("<b>{0:0.##}</b><i>iu</i>, <b>{1}</b><i>{2}</i> ago", pB.absolute, CommonUtils.dateToPrettyAge(pB.datetime, false), CommonUtils.dateToPrettyAgeUnit(pB.datetime, true, false));

            return pShortForm ? shortform : longform;
        }

        public static string ToFormatted(this StretchedDose pSD, bool pShortform = false, double? pPercentageReference=null)
        {

            var remainingPretty = CommonUtils.SecondsToStringValue(pSD.remaining());
            var remainingPrettyUnit = CommonUtils.SecondsToStringUnit(pSD.remaining(), true, false);
            var durationPretty = CommonUtils.SecondsToStringValue(pSD.duration.Value * 60);
            var durationPrettyUnit = CommonUtils.SecondsToStringUnit(pSD.duration.Value * 60, true, false);
            var activeSincePretty = CommonUtils.SecondsToStringValue(pSD.activeSince());
            var activeSincePrettyUnit = CommonUtils.SecondsToStringUnit(pSD.activeSince());


            if (pSD.isSuspended())
            {
                if (pShortform)
                {
                    return string.Format("On hold, <b>{0}</b><i>{1}</i>", remainingPretty, remainingPrettyUnit);
                }
                else
                {
                    return string.Format("Suspended since <b>{0}</b><i>{1}</i> with <b>{2}</b><i>{3}</i> remaining", activeSincePretty, activeSincePrettyUnit, remainingPretty, remainingPrettyUnit);
                }
            }

            var sType = "";

            if (pSD.type == StretchedDose.TYPE.BASAL)
            {
                sType += pShortform ? "Basal" : "Basal";
            }

            if (pSD.type == StretchedDose.TYPE.TBASAL)
            {
                sType += pShortform ? "TBasal" : "Temporary Basal";
            }

            if (pSD.type == StretchedDose.TYPE.EBOLUS)
            {
                sType += pShortform ? "eBolus" : "Extended Bolus";
            }
            var havePercentage = pPercentageReference.HasValue && pPercentageReference.Value != 0;
            var rate = havePercentage ? 100d*pSD.rate/pPercentageReference.Value : pSD.rate;
            var rateType = havePercentage ? "%":"iu/h" ;
            var longResult = string.Format("{0} <b>{1:0.##}</b><i>{2}</i> with <b>{3:0}</b><i>{4}</i> remaining", sType, rate, rateType, remainingPretty, remainingPrettyUnit);


            //string.Format("{0} <b>{1:0.##}</b><i>iu/h</i>, <b>{2:0}</b><i>{3}</i>", sType, rate, remainingPretty, remainingPrettyUnit);
            var shortResult = string.Format("<b>{0:0.##}</b><i>{1}</i>, <b>{2:0}</b><i>{3}</i>", rate, rateType, remainingPretty, remainingPrettyUnit);

            return pShortform ? shortResult : longResult;
        }


        public static bool batteryOptimizationTurnedOff()
        {
            var pm = (PowerManager)Application.Context.GetSystemService(Context.PowerService);

            if (pm != null)
                return pm.IsIgnoringBatteryOptimizations(Application.Context.PackageName) == false;

            return false;
        }

        public static void startBatteryOptimizationActivity(Context pContext)
        {
            var intent = new Intent();
            intent.SetAction(Android.Provider.Settings.ActionRequestIgnoreBatteryOptimizations);
            intent.SetData(Android.Net.Uri.Parse("package:" + pContext.PackageName));
            pContext.StartActivity(intent);
        }


      
        public static Dictionary<string, string> ToDictionary(this Bundle bundle)
        {
            var dictionary = new Dictionary<string, string>();
            foreach (var key in bundle.KeySet())
            {
                dictionary.Add(key, bundle.Get(key).ToString());
            }
            return dictionary;
        }
        public static string StripHTML(string htmlString)
        {

            string pattern = @"<(.|\n)*?>";

            return Regex.Replace(htmlString, pattern, string.Empty);
        }
        public static void setHTMLWithFading(this TextView self, string pHTML, ATTENTION_LEVEL? pLevel, bool pFade=true)
        {
            if (self.Text.CompareTo(StripHTML(pHTML))!=0)
            {
                self.TextFormatted = Android.Text.Html.FromHtml(pHTML, FromHtmlOptions.ModeLegacy);

                if (pLevel.HasValue)
                    self.updateAttentionLevel(pLevel.Value);

                if (pFade)
                    self.fadeOutAndIn();                
            }            
        }

        public static void setTextWithFading(this TextView self, string pText, ATTENTION_LEVEL pLevel)
        {
            if (self.Text.CompareTo(pText) != 0)
            {
                self.Text = pText;
                self.updateAttentionLevel(pLevel);
                self.fadeOutAndIn();
            }
        }

        public static void fadeOutAndIn(this View self, Action pMidwayCallback = null, Action pFinishedCallback = null, int pDuration = 300)
        {

            self.Animate().Alpha(0.2f).SetDuration(pDuration).SetListener(new AnimationListener(() =>
            {

                self.Animate().Alpha(1f).SetDuration(pDuration).SetListener(new AnimationListener(() =>
                {

                    if (pFinishedCallback != null)
                    {
                        pFinishedCallback();
                    }
                })).Start();

                if (pMidwayCallback != null)
                {
                    pMidwayCallback();
                }
            })).Start();
        }
        public static void setVisible(this View self, bool isVisible)
        {
            self.Visibility = isVisible ? ViewStates.Visible : ViewStates.Gone;
        }

        public static void updateAttentionLevel(this View self, ATTENTION_LEVEL pLevel)
        {

            if (self == null)
            {
                return;
            }

            switch (pLevel)
            {
                case ATTENTION_LEVEL.NONE:
                    self.SetBackgroundResource(0);
                    var color = getColor(Resource.Color.TextBGNone);
                    updateChildTextViews(self, color);
                    break;

                case ATTENTION_LEVEL.NEUTRAL:
                    self.Background = Application.Context.GetDrawable(Resource.Drawable.BGNeutral);
                    color = getColor(Resource.Color.TextBGNeutral);
                    updateChildTextViews(self, color);
                    break;

                case ATTENTION_LEVEL.OK:
                    self.Background = Application.Context.GetDrawable(Resource.Drawable.BGOk);
                    color = getColor(Resource.Color.TextBGOk);
                    updateChildTextViews(self, color);
                    break;

                case ATTENTION_LEVEL.WARNING:
                    self.Background = Application.Context.GetDrawable(Resource.Drawable.BGWarning);
                    color = getColor(Resource.Color.TextBGWarning);
                    updateChildTextViews(self, color);
                    break;

                case ATTENTION_LEVEL.ALERT:
                    self.Background = Application.Context.GetDrawable(Resource.Drawable.BGAlert);
                    color = getColor(Resource.Color.TextBGWarning);
                    updateChildTextViews(self, color);
                    break;
            }
        }

        public static Color getColor(int pColor = Resource.Attribute.colorPrimary)
        {

            return new Color(Application.Context.GetColor(pColor));
        }

        public static void setBackground(View pView, int pBackground)
        {
            pView.Background = Application.Context.GetDrawable(pBackground);
        }

        public static void updateChildTextViews(View pView, Android.Graphics.Color pTextColor)
        {

            var children = getAllChildren(pView);
            foreach (var v in children)
            {
                if (v is TextView)
                {
                    (v as TextView).SetTextColor(pTextColor);
                }
            }
        }

        private static List<View> getAllChildren(View v)
        {
            var result = new List<View>() { v };

            if (!(v is ViewGroup))
            {
                return result;
            }

            for (int i = 0; i < (v as ViewGroup).ChildCount; i++)
            {
                result.AddRange(getAllChildren((v as ViewGroup).GetChildAt(i)));
            }


            return result;
        }
    }
}
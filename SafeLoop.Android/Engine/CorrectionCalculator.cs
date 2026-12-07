using SafeLoop.BCL;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
 
using static SafeLoop.Loop.ProfileConfiguration;
using SafeLoop.Loop;

namespace SafeLoop.Droid
{
    public class CorrectionCalculator
    {

        public const string TAG = "CorrectionCalculator";

        protected ifContext context;

        protected string profile;
        protected Status status;
        protected ProfileSetting profileSetting;

        protected double bolus;

        protected double? bg;
        protected double? userBG;
        protected double? userInsulinOffset;

        protected double? upperTarget;
        protected double? lowerTarget;

        protected double isf;
        protected double cph;
        protected double mcph;
        protected double cR;

        protected double? downCorrection;
        protected double? iobCorrection;
        protected double? upCorrection;
        protected Dictionary<string, string> result;

        protected string message;
        protected Event.SOURCE source;

        public CorrectionCalculator(ifContext pContext, Event.SOURCE pSource = Event.SOURCE.HUMAN)
        {
            context = pContext;
            source = pSource;
            status = pContext.getStatus();
            profile = this.status?.profile.getName();;
            this.profileSetting = this.status?.profileSettings;

            bg = null;
            result = new Dictionary<string, string>();
        }

        public string getMessage()
        {
            return message;
        }

        public async virtual Task<bool> Init(long? pBG, double pUserInsulinOffset)
        {

            Log.d(TAG, "Calculating corrections with data age (" + SafeLoop.Common.CommonUtils.dateToPrettyAge(status.getDate()) + SafeLoop.Common.CommonUtils.dateToPrettyAgeUnit(status.getDate()) + ")");

 
            if (Settings.SAFE_NO_FLEXIBILITY_WITH_STALE_DATA && status.isStalenessAtLeast(Status.STALE_LEVEL.ALERT))
            {
                message = ("Unfortunately i've got no recent BloodGlucose level, can't proceed");
                return false;
            }

            if (this.status.isStalenessAtLeast(Status.STALE_LEVEL.ALERT))
            {
                var profiles = await Profiles.fetch<Profiles>(null,true);
                if (profiles == null)
                {
                    Log.e(TAG, "Status outdated, tried to get profiles from cloud, couldn't");
                    return false;
                }

           //     profileSetting = profiles.getSettingFor(DateTimeOffset.Now.Hour.ToString(), 1);
            }

            if (profileSetting == null)
            {
                Log.e(TAG, "Status outdated, tried to get profiles from cloud, couldn't get profileSetting");
                return false;
            }

            if (profileSetting.carbRatio < Settings.SAFETY_MINIMUM_CALCULATOR_CF)
            {
                message = ("Safety issue, minimum carb factor (" + Settings.SAFETY_MINIMUM_CALCULATOR_CF.ToString() + ") not reached with (" + cR.ToString() + ")");
                return false;
            }

            upperTarget = status.target.high; // profileSetting.highTarget;

            if (upperTarget < Settings.SAFETY_MINIMUM_CALCULATOR_TARGET)
            {
                message = ("Safety issue, minimum target (" + Settings.SAFETY_MINIMUM_CALCULATOR_TARGET.ToString() + ") not reached with (" + upperTarget.ToString() + ")");
                return false;
            }


            lowerTarget = status.target.low; // profileSetting.lowTarget;

            if (lowerTarget < Settings.SAFETY_MINIMUM_CALCULATOR_TARGET)
            {
                message = ("Safety issue, minimum target (" + Settings.SAFETY_MINIMUM_CALCULATOR_TARGET.ToString() + ") not reached with (" + lowerTarget.ToString() + ")");
                return false;
            }

            /// initializing variables
            /// 
            cph = (double)profileSetting.carbsPerHour;
            isf = profileSetting.isf;
            cR = profileSetting.carbRatio;

            if (isf < Settings.SAFETY_MINIMUM_CALCULATOR_ISF)
            {
                message = ("Safety issue, minimum isf (" + Settings.SAFETY_MINIMUM_CALCULATOR_ISF.ToString() + ") not reached with (" + isf.ToString() + ")");
                return false;
            }

            bg = status.bg;

            if ((pBG.HasValue && bg.HasValue && bg.Value != pBG.Value) || bg.HasValue == false)
            {
                bg = pBG;
                userBG = pBG;
            }
            else
            {
                userBG = null;
            }

            if (bg == null)
            {
                message = ("Have no BloodGucose reading");
                return false;
            }

            userInsulinOffset = pUserInsulinOffset;

            return true;
        }

        public Event calculateInstructionsForCorrection(bool pPrepareInstructions = true)
        {

            downCorrection = calculateDownCorrection();
            iobCorrection = calculateActiveInsulinCompensation();
            upCorrection = calculateUpCorrection();



            if (this.profile!=null)
                result.TryAdd("Profile", this.profile);

            if (downCorrection.HasValue)
            {
                result.TryAdd("Down Correction", String.Format("+{0:0.##}iu", downCorrection.Value));
            }

            if (iobCorrection.HasValue)
            {
                result.TryAdd("IOB Correction", String.Format("-{0:0.##}iu", iobCorrection.Value));
            }

            if (upCorrection.HasValue)
            {
                result.TryAdd("UP Correction", String.Format("-{0:0.##}iu", upCorrection.Value));
            }

            if (userBG.HasValue)
            {
                result.TryAdd("User BG", String.Format("{0:0}", bg));
            }
            else
            {
                result.TryAdd("CGM BG", String.Format("{0:0}", bg));
            }

            result.TryAdd("User Insulin offset", String.Format("{0:0}", userInsulinOffset));

            if (downCorrection.HasValue)
            {
                result.TryAdd("Down Correction", String.Format("{0:0.##}iu", downCorrection.Value));
                result.TryAdd("Target BG", String.Format("{0:0}", upperTarget));
                result.TryAdd("Sensitivity", String.Format("{0:0}", isf));

            }
            else
            {
                result.TryAdd("Down Correction", "unavailable");
            }

            if (upCorrection.HasValue)
            {
                result.TryAdd("UP Correction", String.Format("{0:0.##}iu", upCorrection.Value));
                result.TryAdd("Iob", String.Format("{0:0.##}iu", status.metrics.getInsulinOnBoard(false)));
                result.TryAdd("Cob", String.Format("{0:0}g", status.metrics.carb.onboard));
                result.TryAdd("Carb Insulin Ratio", String.Format("{0:0}", cR));
            }
            else
            {
                result.TryAdd("Up Correction", "unavailable");
            }

            if (iobCorrection.HasValue)
            {
                result.TryAdd("IOB Correction", String.Format("{0:0.##}iu", iobCorrection.Value));
                result.TryAdd("Iob", String.Format("{0:0.##}iu", status.metrics.getInsulinOnBoard(false)));
                result.TryAdd("Cob", String.Format("{0:0}g", status.metrics.carb.onboard));
                result.TryAdd("Carb Insulin Ratio", String.Format("{0:0}", cR));
            }
            else
            {
                result.TryAdd("IOB Correction", "unavailable");
            }

            double adjustedInsulin = 0d;

            adjustedInsulin -= (iobCorrection.HasValue ? iobCorrection.Value : 0d);
            adjustedInsulin -= (upCorrection.HasValue ? upCorrection.Value : 0d);
            adjustedInsulin += (downCorrection.HasValue ? downCorrection.Value : 0d);
            adjustedInsulin += (userInsulinOffset.HasValue ? userInsulinOffset.Value : 0d);

         //   bolus = Pump.toBolusUnits(adjustedInsulin);

            if (bolus < 0 || pPrepareInstructions == false)
            {
                return null;
            }

            /// ###################################################################

            return prepareInstructions();
        }

        public double getInsulinDose()
        {
            return bolus;
        }

        private Event prepareInstructions()
        {

            if (bolus == 0)
            {
                return null;
            }

            return this.context.spawnEvent<EventCorrection>().createNew(source, bolus);
        }

        protected double? calculateDownCorrection()
        {

            downCorrection = 0d;

            if (upperTarget < bg)
            {
                var delta = (bg - upperTarget);
                downCorrection = (delta / isf);
            }

            return downCorrection;
        }

        protected double? calculateUpCorrection()
        {
            if (status.isStalenessAtLeast(Status.STALE_LEVEL.ALERT))
            {
                return null;
            }

            // bg = (double)status.bg;

            upCorrection = 0d;

            if (upperTarget > bg)
            {
                var delta = (upperTarget - bg);
                upCorrection = (delta / isf);
            }

            return upCorrection;
        }

        protected double? calculateActiveInsulinCompensation()
        {

          
            // todo find temp target settings somewhere            
            var iob = Math.Max(0, status.metrics.getInsulinOnBoard());
            var cob = Math.Max(0, status.metrics.carb.onboard);

            var insulinForRemnantCarbs = cob / cR;
            var freeActingInsulin = iob - insulinForRemnantCarbs; // Free active insulin, take it into account

            return Math.Max(0, freeActingInsulin);
        }
    }
}

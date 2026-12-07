using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class Effect
    {

        public const string TAG = "Effect";

        public double? dose { get; set; }
        public double impact { get; set; }
        public double totalImpact { get; set; }
        public double onboard { get; set; }


        public void updateFrom(EffectModel pModel) 
        {
            this.onboard = pModel.getOnBoard();
            this.impact = pModel.getSlotImpact();
            this.totalImpact = pModel.getTotalImpact();
        }


        public double? applyChange(double pSlotDose, DateTimeOffset pSlotDateTime)
        {

            try
            {

                var ts = pSlotDateTime; // metrics.datetime;
                var now = Loop.getTime();
                var span = 5d - (now - ts).TotalMinutes; // New basal time coverage
                var fillFactor = span / 5d; // 1 full coverage, 0 near zero

                if (fillFactor < 0)
                {
                    Log.w(TAG, "Incosinstency with past situation, during slot dose (" + pSlotDose.Text() + ") adjustment for slotDate (" + pSlotDateTime + ") vs current time (" + now + ")");
                    return dose.Value;
                }

                if (fillFactor > 1)
                    throw new Exception("Part slot delta is wrong (" + span + ") with fillfactor (" + fillFactor + ")");

                var newGain = pSlotDose * fillFactor;

                var currentLoss = -1 * (dose.Value * fillFactor);

                var delta = currentLoss + newGain;

                if (Math.Abs(dose.Value + delta) < 0.0001)
                    delta = -1 * dose.Value;

                dose += delta;
                onboard += delta;

                Log.d(TAG, "Calculating from basal (" + dose.Text() + "), slotdose (" + pSlotDose.Text() + ") with fillfactor (" + fillFactor.Text() + ") new delta (" + delta.Text() + ")");

                return delta;
            }
            catch (Exception e)
            {
                Log.e(TAG, "Had error during stretched effect change (" + e.Message + ")", e);
                return null;
            }

            return null;
        }
    }

}

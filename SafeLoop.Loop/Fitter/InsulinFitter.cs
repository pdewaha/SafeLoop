using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class InsulinFitter : GeneralFitter
    {
        public const string TAG = "InsulinFitter";
        public const int MAX_RESULTS = 20;

        public InsulinFitter(List<double> pSeries, Features pFeatures, int? pAnalyzeDistance=null) : base(pSeries, pFeatures, pAnalyzeDistance)
        {            
        }
     
        protected override bool evaluate(Features pFeatures)
        {

            var effect = Distributions.generateInsulinEffect(pFeatures.iLeadtime, pFeatures.iPeaktime, pFeatures.iHalftime);

            var error = evaluateLeastSquareFit(new List<double>(effect.series).GetRange(0, this.series.Count));

            if (error.HasValue)
                addResult(error.Value, pFeatures);

         //   Log.d(TAG, "Fitting with error ("+error+") iLead ("+insulinLead+") iPeak ("+insulinPeaktime+") iHalf ("+insulinhalflife+") adj ("+insulinAdjustment+")");
            
            return true;
        }

        protected override bool setupFeatures()
        {
            if (base.setupFeatures() == false)
                return false;
            
            foreach (var item in this.stack.ToList())
                item.setEnabled(item.getID() == Feature.FEATURE.I_LEADTIME || item.getID() == Feature.FEATURE.I_HALFTIME || item.getID() == Feature.FEATURE.I_PEAKTIME);

            return true;
        }
    }
}

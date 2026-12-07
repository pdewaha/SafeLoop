using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class FitResult
    {
        double error;
        Features features;

        public FitResult(double pError, Features pFeatures)
        {
            error = pError;
            features = pFeatures;

        }

        public Features getFeatures()
        {
            return this.features;
        }

        public double getError()
        {
            return error;
        }
        
        public override string ToString()
        {
            var outstring = "Fit result with error ("+this.error+") with parameters ";

            foreach (var item in features.getDictionary())
                outstring+= item.Key.ToString()+"="+item.Value + " ";

            return outstring.Trim(' ');
        }

    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class Feature 
    {
        public enum FEATURE
        {
     //       GLYCOGEN_DRIFT,
            I_LEADTIME, // Kill?
            I_PEAKTIME,
            I_HALFTIME,
            I_ISF,
            I_ADJUSTMENT,
            C_ABSORPTION_PER_HOUR,
            C_ABSORPTION_PEAKTIME,
            C_ABSORPTION_HALTIME,
            C_CARBS,
            C_GLYX,
            C_CARBIMPACTFACTOR,
            C_ADJUSTMENT,
            PHYSICAL_ACTIVITY,
            EXPECTED_GLYCOGEN,
            HIGH_TARGET, 
            LOW_TARGET,
            MODULATION
        };

        public FEATURE id;

        protected double value;
        protected double initial;
        protected long? index;

        public Feature(FEATURE pFeature, double pValue, long? pBoundIndex=null)
        {
            this.id = pFeature;
            this.value = pValue;
            this.index = pBoundIndex;
            this.initial = pValue;
        }


        public double getInitial()
        {
            return this.initial;
        }

        public long? getIndex()
        {
            return this.index;
        }

        public void setValue(double pValue)
        {
            value = pValue;            
        }

        public double get()
        {
            return value;
        }

  
    }
}

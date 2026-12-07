using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class DriftFeature 
    {
        private int iteration;
        private double radius;
        private double maxIterations;
        private double step;
        private Feature feature;
        private bool enabled;

        public DriftFeature(Feature pFeature, bool pEnabled=true)
        {           
            configure(pFeature);

            iteration = 0;
            maxIterations = (feature.get() * radius) / step;
            enabled = pEnabled;
        }


        public void iterate()
        {
            iteration++;
        }

        public Feature.FEATURE getID()
        {
            return this.feature.id;
        }

        public void setEnabled(bool pEnabled)
        {
            enabled = pEnabled;
        }

        public Feature getFeature()
        {
            return new Feature(this.getID(), this.getCurrent());
        }

        public double getCurrent()
        {
            var direction = iteration % 2 == 0 ? -1 : 1;

            return feature.get() + (direction * iteration/2d * step);
        }

        public bool isEnabled()
        {
            return enabled && radius>0;
        }
        public void reset()
        {
            iteration = 0;
        }


        public bool isComplete()
        {
            return this.iteration >= maxIterations || this.radius == 0 || isEnabled()==false;
        }

        private void configure(Feature pFeature)
        {

            feature = pFeature;

            switch (this.feature.id)
            {
                case Feature.FEATURE.I_ADJUSTMENT:
                    step = 0.05;
                    radius = 0.3;
                    break;

                case Feature.FEATURE.C_CARBIMPACTFACTOR:
                    step = 1;
                    radius = 0.3;
                    break;

                case Feature.FEATURE.C_CARBS:
                    step = 3;
                    radius = 0.3;
                    break;

                case Feature.FEATURE.C_GLYX:
                    step = 5;
                    radius = 0.3;
                    break;

                case Feature.FEATURE.I_LEADTIME:
                    enabled = false;
                    break;

                case Feature.FEATURE.I_PEAKTIME:
                case Feature.FEATURE.I_HALFTIME:
               
                case Feature.FEATURE.C_ABSORPTION_HALTIME:
                case Feature.FEATURE.C_ABSORPTION_PEAKTIME:
                    step = 1;
                    radius = 0.3;
                    break;
            }
            
        }
    }
}

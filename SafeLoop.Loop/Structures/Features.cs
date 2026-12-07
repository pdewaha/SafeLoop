using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class Features
    {

        protected List<Feature> features;

        public double iAdjustment
        {
            get { return this.get(Feature.FEATURE.I_ADJUSTMENT); }
            set { changeFeature(Feature.FEATURE.I_ADJUSTMENT, value); }
        }
        public double isf
        {
            get { return this.get(Feature.FEATURE.I_ISF); }
            set
            {
                changeFeature(Feature.FEATURE.I_ISF, value);
            }
        }

        public double iLeadtime

        {
            get { return this.get(Feature.FEATURE.I_LEADTIME); }
            set
            {
                changeFeature(Feature.FEATURE.I_LEADTIME, value);
            }
        }
        public double iPeaktime
        {
            get { return this.get(Feature.FEATURE.I_PEAKTIME); }
            set
            {
                changeFeature(Feature.FEATURE.I_PEAKTIME, value);
            }
        }
        public double iHalftime
        {
            get { return this.get(Feature.FEATURE.I_HALFTIME); }
            set
            {
                changeFeature(Feature.FEATURE.I_HALFTIME, value);
            }
        }

        public double cAdjustment
        {
            get { return this.get(Feature.FEATURE.C_ADJUSTMENT); }
            set
            {
                changeFeature(Feature.FEATURE.C_ADJUSTMENT, value);
            }
        }

        public double cif
        {
            get { return this.get(Feature.FEATURE.C_CARBIMPACTFACTOR); }
            set
            {
                changeFeature(Feature.FEATURE.C_CARBIMPACTFACTOR, value);
            }
        }
        public double cPeaktime
        {
            get { return this.get(Feature.FEATURE.C_ABSORPTION_PEAKTIME); }
            set
            {
                changeFeature(Feature.FEATURE.C_ABSORPTION_PEAKTIME, value);
            }
        }
        public double cHalftime
        {
            get { return this.get(Feature.FEATURE.C_ABSORPTION_HALTIME); }
            set
            {
                changeFeature(Feature.FEATURE.C_ABSORPTION_HALTIME, value);
            }
        }
        public double cAbsorptionPerHour
        {
            get { return this.get(Feature.FEATURE.C_ABSORPTION_PER_HOUR); }
            set
            {
                changeFeature(Feature.FEATURE.C_ABSORPTION_PER_HOUR, value);
            }
        }

        public double lowTarget
        {
            get { return this.get(Feature.FEATURE.LOW_TARGET); }
            set
            {
                changeFeature(Feature.FEATURE.LOW_TARGET, value);
            }
        }
        public double highTarget
        {
            get { return this.get(Feature.FEATURE.HIGH_TARGET); }
            set
            {
                changeFeature(Feature.FEATURE.HIGH_TARGET, value);
            }
        }


        public double modulation
        {
            get {
                foreach (var item in features)
                    if (item.id.Equals(Feature.FEATURE.MODULATION))
                        return this.get(Feature.FEATURE.MODULATION);

                return 1d;
            }
            set
            {
                changeFeature(Feature.FEATURE.MODULATION, value);
            }
        }

        public double expectedGlycogenInflux
        {
            get { return this.get(Feature.FEATURE.EXPECTED_GLYCOGEN); }
            set
            {
                changeFeature(Feature.FEATURE.EXPECTED_GLYCOGEN, value);
            }
        }
/*

        public double glycogenDrift
        {
            get { return this.get(Feature.FEATURE.GLYCOGEN_DRIFT); }
            set
            {
                changeFeature(Feature.FEATURE.GLYCOGEN_DRIFT, value);
            }
        }
*/
        public Features()
        {
            features = new List<Feature>();
        }

        public Features(List<DriftFeature> pFeatures)
        {
            features = new List<Feature>();

            foreach (var item in pFeatures)
                features.Add(item.getFeature());
        }

        public Features add(params Feature[] args)
        {
            features.AddRange(args);

            return this;
        }

        public Dictionary<int, double> getDictionary()
        {
            var result = new Dictionary<int, double>();

            foreach (var item in this.features)
                result.Add((int)item.id, item.getInitial());

            return result;
        }

        public List<T> getList<T>() where T : Feature
        {
            var result = new List<T>();
            foreach (var item in this.features)
                result.Add(item as T);

            return result;
        }

        public double get(Feature.FEATURE pFeature, long? pIndex = null)
        {
            foreach (var item in features)
                if (item.id.Equals(pFeature))
                    if (pIndex.HasValue == false || item.getIndex().HasValue && pIndex.Equals(item.getIndex()))
                        return item.get();

            throw new NullReferenceException("Unknown feature (" + pFeature.ToString() + "), not in set");
        }

        public void changeFeature(Feature.FEATURE pFeature, double pValue)
        {
            foreach (var item in features)
                if (item.id.Equals(pFeature))
                {
                    item.setValue(pValue);
                    return;
                }

            this.features.Add(new Feature(pFeature, pValue));
        }


        public static Features fromSettingsAndProfile(Configuration pConfiguration, ProfileSetting pProfile, Target pTarget)
        {
            return new Features()
            {

                modulation = pProfile.modulation,

                cAdjustment = 1d,
                cAbsorptionPerHour = pProfile.carbsPerHour,
                cHalftime = pConfiguration.carbAbsorptionHalftime,
                cPeaktime = pConfiguration.carbAbsorptionPeaktime,
                cif = pProfile.cif,

                iAdjustment = 1d,
                iHalftime = pConfiguration.insulinEffectHalfLife,
                iPeaktime = pConfiguration.insulinEffectPeaktime,
                iLeadtime = pConfiguration.insulinLead,                
                isf = pProfile.isf,

                lowTarget = pTarget!=null &&pTarget.isActive() ? pTarget.low : pProfile.lowTarget,
                highTarget = pTarget != null && pTarget.isActive() ? pTarget.high : pProfile.highTarget,
                expectedGlycogenInflux = pProfile.glycogenInflux / 12d,

            };
        }
    }
}

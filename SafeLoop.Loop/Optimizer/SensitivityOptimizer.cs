using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class SensitivityOptimizer : OptimizationModel
    {
        public const string TAG = "SensitivityOptimizer";

        protected Snippets dataset;
        protected List<IsfPad> pads;
        protected Dispatcher<IsfPad> dispatcher;

        public override bool run()
        {
            if (base.run() == false)
                return false;

            var snippets = this.dataset.getSnippets();

            Log.i(TAG, "Sensitivity optimizer founds (" + snippets.Count() + ")");

            this.pads = new List<IsfPad>();

            foreach (var item in snippets)
            {
                var pad = this.extract(item);
                if (pad != null)
                    this.pads.Add(pad);
            }

            Log.i(TAG, "Sensitivity optimizer established (" + this.pads.Count() + ") pads");


            dispatcher = new Dispatcher<IsfPad>(this.pads);

            for (var i = 0; i < 24; i++)
            {
                var reco = analyzeHour(i);
                if (reco == null)
                    continue;

                reco.explanation = "Significant deviation of of observed glycogen over ("+reco.samples.Text()+") samples";

                this.addRecommendation(reco);
            }

            analyzeEffectCharacteristics(this.pads);

            
            return true;
        }

        public bool analyzeEffectCharacteristics(List<IsfPad> pPads)
        {

            Optimization result = null;

            var metrics = pPads.Where(x => x.metric != null).Select(x => x.metric);
            var observedHalftimes = new DataPoints(pPads.Where(x => x.iHalftime.HasValue && x.iPeaktime.HasValue).Select(x => x.iHalftime).ToList());
            var observedPeaktimes = new DataPoints(pPads.Where(x => x.iHalftime.HasValue && x.iPeaktime.HasValue).Select(x => x.iPeaktime).ToList());

            if (observedPeaktimes.Count() > 0)
            {
                result = new Optimization(Optimization.TYPE.INSULIN_PEAKTIME);
                result.hour = null;
                result.samples = observedPeaktimes.Count();
                result.observed = observedPeaktimes.Average(x=>x.Value.y.Value);
                result.active = metrics.Average(x => x.features.iPeaktime);
                result.deviation = observedPeaktimes.deviation ?? 0d;

                Log.d(TAG, "Found iPeaktime optimization with (" + result.observed.Text() + ") vs (" + result.active.Text() + ")");

                this.addRecommendation(result);
            }

            if (observedHalftimes.Count() > 0)
            {
                result = new Optimization(Optimization.TYPE.INSULIN_HALFTIME);
                result.hour = null;
                result.samples = observedHalftimes.Count();
                result.observed = observedHalftimes.Average(x => x.Value.y.Value);
                result.active = metrics.Average(x => x.features.iHalftime);
                result.deviation = observedHalftimes.deviation ?? 0d;
                
                Log.d(TAG, "Found iHalftime optimization with (" + result.observed.Text() + ") vs (" + result.active.Text() + ")");

                this.addRecommendation(result);
            }

            return true;
        }


        private Optimization analyzeHour(int pHour)
        {
            var result = new Optimization(Optimization.TYPE.INSULIN_SENSITIVITY);
            var settings = this.optimizer.getLoop().getProfileSettingFor(DateTimeOffset.UtcNow.Date.AddHours(pHour));
       
            var observedSet = dispatcher.extract(pHour, x => x.observedIsf);
            var expectedSet = dispatcher.extract(pHour, x => x.metric.features.isf);

            if (observedSet.Count() == 0 || expectedSet.Count() == 0)
                return null;

            result.hour = pHour;
            result.active = expectedSet.Average(x=>x.Value.y).GetValueOrDefault();
            result.observed = observedSet.Average(x=>x.Value.y).GetValueOrDefault();
            result.deviation = observedSet.deviation.GetValueOrDefault();
            result.samples = observedSet.Count();                

            return result;
        }


        public override bool init(DataSet pData)
        {
            if (base.init(pData) == false)
                return false;

            this.dataset = new Snippets(pData, qualifier, 18);

            return true;
        }

        public IsfPad extract(List<Metrics> pSeries)
        {
            var result = new IsfPad(pSeries[0].index, pSeries[0].datetime.LocalDateTime.Hour);

            result.metric = pSeries[0];
            result.dose = result.metric.insulin.correction.dose ?? 0d + result.metric.insulin.user.dose ?? 0d;
            result.expected = 0d;

            var series = new List<double>() { 0d };
            for (var i = 1; i < pSeries.Count; i++) {
                result.expected += pSeries[i].insulin.correction.impact + pSeries[i].insulin.user.impact;
                series.Add(pSeries[i].delta.Value);
            }

            result.observed = series.Sum();
            

            result.data.Add(0);
            for (var i = 1; i < series.Count; i++)
                result.data.Add(series[i] + result.data[i-1]);

            var fitter = new InsulinFitter(result.data, result.metric.features);

            if (fitter.fit() && fitter.getFits().Count()>0)
            {
                var bestFit = fitter.getFits().Values.First();
                result.fitPrecision = bestFit.getError();
                result.iPeaktime = bestFit.getFeatures().iPeaktime;
                result.iHalftime = bestFit.getFeatures().iHalftime;
            }

            result.observedIsf = result.metric.features.isf * result.observed / result.expected;

            // Attention, ISF will be of, if insulin response curve is off. Maybe we need to just evaluate insulin response, when we
            // find curve paramters with curve fitting, with low error. Or else no isf recommendation?
            return result;
        }
        
        public bool qualifier(int pIndex, Metrics pMetric)
        {

            var x = pMetric;

            if (x.carb.onboard > 0.1 || x.glycogen.activeDrift.HasValue==false ||Math.Abs(x.glycogen.activeDrift.Value - 1) > 0.2 || x.delta.HasValue==false)
                return false;

            if (x.insulin.basal.dose != x.insulin.basal.planned.dose)
                return false;

            if (pIndex==0)
            {
                return x.insulin.user.dose > 0 || x.insulin.correction.dose > 0;
            }

            if (pIndex > 0)
            {
                if (x.insulin.user.dose > 0 || x.insulin.correction.dose > 0)
                    return false;

                if (x.insulin.bolus.onboard == 0)
                    return false;
            }

            if (pIndex > 24)
                return false;

            return true;
        }


        public SensitivityOptimizer(Optimizer pOptimizer) : base(pOptimizer)
        {

        }
    }
}

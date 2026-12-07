using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class MetaEffectModel : EffectModel, IEnumerable, IEnumerator<double>
    {

        List<EffectModel> models;

        public MetaEffectModel(Features pFeatures, IEffectContainer pEffectContainer) : base(pFeatures, pEffectContainer)
        {
            models = new List<EffectModel>();
        }
      
        public override DataPoints getSeries()
        {

            if (this.models.Count == 1)
                return this.models[0].getSeries();

            var keys = this.models.First().getSeries().Keys.ToArray();
            var firstItems = new List<double>();
            var lastItems = new List<double>();
            var lengths = new List<double>();

            foreach (var item in this.models)
            {
                if (item == null)
                    throw new NullReferenceException("Null model in evaluator");

                lengths.Add(item.getSeries().Count());
                firstItems.Add(item.getSeries().Keys.First());
                lastItems.Add(item.getSeries().Keys.Last());
            }

            if (lengths.ToArray().AreEquals() == false || firstItems.ToArray().AreEquals() == false || lastItems.ToArray().AreEquals() == false)
                throw new Exception("Prediction series on evaluator not equally scaled");

            var effectSeries = new DataPoints();
            for (var i = 0; i < Configuration.PREDICTION_SERIES_LENGTH; i++)
                effectSeries.Add(new DataPoint(keys[i], this.evaluateAt(i)));

            return effectSeries;
        }

        public int getModelCount()
        {
            return this.models.Count();
        }

        public bool addModel(EffectModel pModel)
        {
            if (pModel == null)
                throw new ArgumentNullException("Received null model");

            this.models.Add(pModel);

            return true;
        }

        public override double evaluateAt(int pIndex)
        {
            var key = allocate(pIndex);

            if (effectSeries[key].y.HasValue)
                return effectSeries[key].y.Value;

            effectSeries[key].y = 0d;

            onboard = 0;
            foreach (var model in this.models)
            {
                effectSeries[key].y += model.evaluateAt(pIndex);
                onboard += model.getOnBoard();
            }

            
            return effectSeries[key].y ?? 0d;
        }

        public override void Reset()
        {
            base.Reset();

            foreach (var item in models)
                item.Reset();

        }
    }
}

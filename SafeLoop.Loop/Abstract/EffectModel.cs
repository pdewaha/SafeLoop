using SafeLoop.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    abstract public class EffectModel  : IEnumerable, IEnumerator<double>
    {

        int pointer;
        protected DataPoints effectSeries;
        protected double totalEffectImpact;
        protected double effectImpact;
        protected double onboard;
        protected List<Metrics> workingSet;
        protected long pivotIndex;
        protected Metrics pivot;
        protected int startIndex;
        protected Features features;
        protected IEffectContainer effectContainer;
        protected int latency;
        protected DataSet history;
        protected Metrics current;
        protected IEffectContainer container;

    public double Current => this.evaluateAt(pointer);

        object IEnumerator.Current => this.evaluateAt(pointer);

        public EffectModel(Features pFeatures, IEffectContainer pContainer) 
        {
            features = pFeatures;
            latency = 0;
            container = pContainer;
        }

        public virtual bool configure(List<Metrics> pWorkingSet, Metrics pPivot, int pEffectDelay=1)
        {
            this.workingSet = pWorkingSet;            
            this.effectSeries = new DataPoints();
            this.startIndex = (int)pPivot.index+pEffectDelay; //+ (pPivot.HasValue ? 0 : 1);
            this.pivot = pPivot;
            this.pivotIndex = this.workingSet!=null ? this.workingSet.FindIndex(x => x.index.Equals(pPivot.index)) : -1;

            if (this.pivotIndex == -1)
                throw new Exception("Couldn't find pivot for effectModel (" + this.GetType().Name + ")");
                //this.pivot = pPivot.index < this.workingSet.First().index ? this.workingSet.First().index - 1 : this.workingSet.Last().index + 1;

            container.addModel(this);

            return true;
        }

        protected int allocate(int pIndex)
        {
            var key = (int)pIndex + startIndex;

            if (effectSeries.ContainsKey(key)==false)
                effectSeries.Add(key, null);

            return key;
        }

        public double evaluateCompoundAt(int pIndex, double pStartPoint)
        {
            return pIndex == 0 ? evaluateAt(0) + pStartPoint : evaluateCompoundAt(pIndex - 1, pStartPoint) + evaluateAt(pIndex);
        }

        public abstract double evaluateAt(int pIndex);

        public DataPoints getCompoundSeries(double pStartPoint)
        {
            var series = this.getSeries();
            var values = series.Values.ToArray();
            var result = new DataPoints();

            for (var i = 0; i < series.Count; i++)
                result.Add(new DataPoint(values[i].x, (i == 0 ? pStartPoint : result.Values.Last().y) + values[i].y));

            return result;
        }

        public virtual DataPoints getSeries()
        {
            for (var i = 0; i < Configuration.PREDICTION_SERIES_LENGTH; i++)
                this.evaluateAt(i);

            return effectSeries;
        }

        public double getOnBoard()
        {
            if (this.effectSeries.Count < Configuration.PREDICTION_SERIES_LENGTH)
                getSeries();

            return this.onboard;
        }

        public double getSlotImpact()
        {
            if (this.effectSeries.Count < Configuration.PREDICTION_SERIES_LENGTH)
                getSeries();

            return this.effectSeries.Values.ElementAt(0).y ?? 0d;
        }

        public double getTotalImpact()
        {
            if (this.effectSeries.Count < Configuration.PREDICTION_SERIES_LENGTH)
                getSeries();


            return this.effectSeries.getSubSet(latency).Select(x=>x.Value.y ?? 0d).Sum();
        }

        public virtual int evaluateCount()
        {
            return effectSeries.Count;
        }


        public void Dispose()
        {
            pointer = -1;

            effectSeries.Clear();

        }

        public bool MoveNext()
        {
            pointer++;

            return (pointer < Configuration.PREDICTION_SERIES_LENGTH);
        }

        public virtual void Reset()
        {
            pointer = -1;

            effectSeries.Clear();
            totalEffectImpact = 0;
            effectImpact = 0;
            onboard = 0;
        }

        public IEnumerator GetEnumerator()
        {
            return this;
        }
    }
}

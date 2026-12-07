using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class Optimizer
    {
        public const string TAG = "Optimizer";

        protected Loop loop;
        protected DataSet data;
        protected List<Optimization> recommandations;
        protected List<OptimizationModel> models;

        public Optimizer(Loop pLoop)
        {
            this.loop = pLoop;            
        }

        public virtual bool init(DataSet pData)
        {
            this.data = pData;
            this.recommandations = new List<Optimization>();

            this.models = new List<OptimizationModel>();
            this.models.Add(new GlycogenOptimizer(this));
            this.models.Add(new BasalOptimizer(this));
            this.models.Add(new SensitivityOptimizer(this));
            this.models.Add(new CarbImpactOptimizer(this));

            foreach (var item in this.models)
                if (item.init(pData) == false)
                    return false;

            return true;
        }

   

        public virtual bool run()
        {

            foreach (var item in this.models)
            {
                if (item.run() == false)
                {
                    Log.e(TAG, "Error during running of ("+item.GetType().Name+")");
                    return false;
                }
            }

            return true;
        }

        public List<Optimization> getOptimizationsFor(Optimization.TYPE pModel)
        {
            return getRecommendations().Where(x => x.source == pModel).ToList();
        }

        public void addRecommendation(Optimization pOpt)
        {
            this.recommandations.Add(pOpt);
        }

        public List<Optimization> getRecommendations()
        {
            return this.recommandations;
        }

        public Loop getLoop()
        {
            return this.loop;
        }
    }
}

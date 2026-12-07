using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    abstract public class OptimizationModel
    {
        public const string TAG = "OptimizationModel";

        protected Optimizer optimizer;
        protected DataSet history;
        protected List<Metrics> data;
        
        public OptimizationModel(Optimizer pOptimizer)
        {
            this.optimizer = pOptimizer;
        }

        public virtual bool init(DataSet pData)
        {
            this.history = pData;

            return true;
        }

        public ProfileSetting getProfileSetting(int pHour)
        {
            return this.optimizer.getLoop().getProfileSettingFor(DateTimeOffset.UtcNow.LocalDateTime.Date.AddMinutes(pHour * 61), 1);
        }
        public virtual bool run()
        {
            return true;
        }

        public void addRecommendation(Optimization pOpt)
        {
            this.optimizer.addRecommendation(pOpt);
        }
    }
}

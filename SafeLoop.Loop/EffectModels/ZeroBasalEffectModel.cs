using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class ZeroBasalEffectModel : MetaEffectModel
    {
        public ZeroBasalEffectModel(Features pFeatures, IEffectContainer pEffectContainer) : base(pFeatures, pEffectContainer)
        {
            this.addModel(pEffectContainer.getEffectModel<ActualBasalEffectModel>());
            this.addModel(pEffectContainer.getEffectModel<GlycogenEffectModel>());
        }
    }
}

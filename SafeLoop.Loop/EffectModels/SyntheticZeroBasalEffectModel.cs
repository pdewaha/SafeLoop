using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    class SyntheticZeroBasalEffectModel : MetaEffectModel
    {
        public const string TAG = "SyntheticZeroBasalEffectModel";

        public SyntheticZeroBasalEffectModel(Features pFeatures, IEffectContainer pEffectContainer) : base(pFeatures, pEffectContainer)
        {
            addModel(pEffectContainer.getEffectModel<CarbEffectModel>());
            addModel(pEffectContainer.getEffectModel<ZeroBasalEffectModel>());
            //addModel(pEffectContainer.getEffectModel<eBolusEffectModel>());
            addModel(pEffectContainer.getEffectModel<BolusEffectModel>());
        }
    }
}

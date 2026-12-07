using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{

    class SyntheticEffectModel : MetaEffectModel
    {
        public const string TAG = "SyntheticZeroBasalEffectModel";

        public SyntheticEffectModel(Features pFeatures, IEffectContainer pEffectContainer) : base(pFeatures, pEffectContainer)
        {
            addModel(pEffectContainer.getEffectModel<CarbEffectModel>());
            addModel(pEffectContainer.getEffectModel<AnticipatedBasalGlycogenModel>());
            //addModel(pEffectContainer.getEffectModel<eBolusEffectModel>());
            addModel(pEffectContainer.getEffectModel<BolusEffectModel>());
            
        }
    }
}

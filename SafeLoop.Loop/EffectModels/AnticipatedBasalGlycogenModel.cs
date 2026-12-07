using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    class AnticipatedBasalGlycogenModel : MetaEffectModel
    {
        public const string TAG = "AnticipatedBasalGlycogenModel";

        public AnticipatedBasalGlycogenModel(Features pFeatures, IEffectContainer pEffectContainer) : base(pFeatures, pEffectContainer)
        {
            addModel(pEffectContainer.getEffectModel<GlycogenEffectModel>());
            addModel(pEffectContainer.getEffectModel<AnticipatedBasalEffectModel>());
        }
    }
}

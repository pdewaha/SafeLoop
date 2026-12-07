using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{

    class BolusEffectModel : MetaEffectModel
    {
        public const string TAG = "BolusEffectModel";

        public BolusEffectModel(Features pFeatures, IEffectContainer pEffectContainer) : base(pFeatures, pEffectContainer)
        {
            addModel(pEffectContainer.getEffectModel<CarbBolusEffectModel>());
            addModel(pEffectContainer.getEffectModel<UserBolusEffectModel>());
            addModel(pEffectContainer.getEffectModel<CorrectionBolusEffectModel>());
            addModel(pEffectContainer.getEffectModel<eBolusEffectModel>());
        }
    }
}

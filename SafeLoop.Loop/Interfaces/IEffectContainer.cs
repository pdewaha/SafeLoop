using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public interface IEffectContainer
    {
        void addModel(EffectModel pModel);
        T getEffectModel<T>() where T : EffectModel;
    }
}

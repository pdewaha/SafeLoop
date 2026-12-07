using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class BasalEffect : Effect
    {
        public BasalEffect()
        {
            planned = new Effect();            
        }

        public Effect planned { get; set; }
        public double? drift { get; set; }
    }
}

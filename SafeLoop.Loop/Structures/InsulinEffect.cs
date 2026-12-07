using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class InsulinEffect
    {

        public InsulinEffect()
        {
            this.basal = new BasalEffect();
            this.carbs = new BolusEffect() { dose = 0 };
            this.bolus = new BolusEffect() { dose = 0 };
            this.user = new BolusEffect() { dose = 0 };
            this.correction = new BolusEffect() { dose = 0 };
            this.eBolus = new Effect() { dose = 0 };
        }

        public BolusEffect carbs { get; set; }
        public BolusEffect bolus { get; set; }
        public BolusEffect correction { get; set; }
        public BasalEffect basal { get; set; }
        public BolusEffect user { get; set; }
        public Effect eBolus { get; set; }

    }
}

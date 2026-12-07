namespace SafeLoop.Droid
{
    class Calculator
    {
        private static Calculator instance;

        // not necessarily glycemic index, but in early morning, things go faster too 


        public Calculator()
        {

        }
        /*
        public Instructions evaluateFoodCart(Cart pFoodCart)
        {

            return Instructions.NewInstance(Instructions.SOURCE.FOOD_CALCULATOR, "Issuing meal insulin").addBolus(1.0);
        }
        */

        public static Calculator GetInstance()
        {
            if (instance == null)
            {
                instance = new Calculator();
            }

            return instance;
        }
    }
}
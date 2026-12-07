using System;


namespace SafeLoop.BCL
{
    abstract public class Update
    {
        public const string Tag = "Update";

        private bool intercepted;
        abstract public string getTag();

        public Update()
        {
            intercepted = false;
        }

        public bool isIntercepted()
        {
            return intercepted;
        }

        public void setIntercepted(bool pIntercepted = true)
        {
            intercepted = pIntercepted;
        }
    }
}
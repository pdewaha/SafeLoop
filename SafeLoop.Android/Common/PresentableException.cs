using System;

namespace SafeLoop.Droid
{
    public class PresentableException : Exception
    {
        public PresentableException(string pMessage) : base(pMessage)
        {

        }
    }
}
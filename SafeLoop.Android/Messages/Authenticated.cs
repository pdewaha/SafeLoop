using System;
using SafeLoop.BCL;

namespace SafeLoop.Droid.Messages
{
    public class Authenticated : Update

    {   public const string TAG = "AuthenticationUpdate";

        SessionUser payload;

        public override string getTag()
        {
            return Tag;
        }

        public Authenticated(SessionUser pResult)
        {
            payload = pResult;
        }

        public SessionUser getUser()
        {
            return payload;
        }

        public bool isAuthenticated()
        {
            return SL.session.haveSession();
            //return payload.User != null;
        }
    }
}

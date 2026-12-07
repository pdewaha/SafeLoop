/*using System;
using System.Threading.Tasks;
using SafeLoop.Droid.Messages;
//using Firebase.Auth;

namespace SafeLoop.Droid.Common
{
    public class FAuth
    {

        public const string TAG = "FirebaseAuth";

        public async Task<IAuthResult> LoginWithEmailPassword(string email, string password)
        {
            var authDataResult = await FirebaseAuth.Instance.SignInWithEmailAndPasswordAsync(
                email,
                password);

            return authDataResult; // await authDataResult.User.GetIdTokenAsync(false);

        }

        public async Task<IAuthResult> SignupWithEmailPassword(string email, string password)
        {
            var authDataResult = await FirebaseAuth.Instance.CreateUserWithEmailAndPasswordAsync(
          email,
          password);

            return authDataResult; //await authDataResult.User.GetIdTokenAsync(false);
        }


        public async Task<IAuthResult> anonymous()
        {
            var authDataResult = await FirebaseAuth.Instance.SignInWithCustomTokenAsync("Xavier");

            // AndroidX
//            var token = await authDataResult.User.GetIdTokenAsync(false);
            //var token = await authDataResult.User.GetIdTokenAsync(false);

            Log.i(TAG, "Anonymous auth result ("+(authDataResult.User!=null).ToString()+")");

            SL.bus.post<Authenticated>(new Authenticated(authDataResult));

            return authDataResult;
        }

    }
}
*/
using Android.Text;
using Android.Views;
using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.Droid.Dialogs;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
 
using System;
using SafeLoop.Droid.Messages;
//using Android.Support.Design.Widget;
using SafeLoop.Droid.Background;
//using Google.Android.Material.TextField;

namespace SafeLoop.Droid
{
    public class loginController : viewController
    {
        public const string TAG = "LoginController";

        Button loginButton;
        Button signupButton;
        bool loginBlocked;
        bool signupBlocked;

        EditText emailInput;
        EditText passwordInput;

        public loginController() : base()
        {
        }

        public override void OnCreate()
        {
            base.OnCreate();

            emailInput = this.addTextInputHandler(Resource.Id.loginEmail, emailTextChanged);
            passwordInput = this.addTextInputHandler(Resource.Id.loginPassword, passwordTextChanged);

            loginButton = view.FindViewById<Button>(Resource.Id.loginButton);
            signupButton = view.FindViewById<Button>(Resource.Id.signupButton);

            addClickHandler(loginButton.Id, login);
            addClickHandler(signupButton.Id, signup);
            //stopBox.LongClick += stopAllInsulinLong;


            if (SL.session.haveSession())
                SL.session.logout();

            var text = this.view.FindViewById<TextView>(Resource.Id.introText);
            text.setHTMLWithFading("<p>SafeLoop is a simple to use app, which allows remote monitoring with a special focus on remote treatments like <b>bolus</b>, <b>meals</b>, <b>targets</b> and more.</p><p>SafeLoop requires a functional <b>Nightscout</b> and <b>AndroidAPS</b> setup.</p>", null, false);
        }

        public override void OnResume()
        {
            base.OnResume();
        }

        private void emailTextChanged(object sender, AfterTextChangedEventArgs e)
        {
            //throw new NotImplementedException();
        }

        private void passwordTextChanged(object sender, AfterTextChangedEventArgs e)
        {
            //throw new NotImplementedException();
        }

        private async void signup()
        {
            if (signupBlocked)
                return;

            signupBlocked = true;

            this.think(true);

            var error = await SL.session.signup(emailInput.Text, passwordInput.Text);

            signupBlocked = false;

            if (error.HasValue == false)
            {
                this.think(false);
                this.hideKeyboard();
                executeLogin();
                return;
            }
            else
            {
                this.think(false);
                loginFailed(error.Value);
            }
        }

        private void loginFailed(BCL.AuthErrorType pError)
        {

            string message = "Sorry, couldn't login.";
            switch (pError)
            {
                case BCL.AuthErrorType.InvalidCredentials:
                    message = "Email or password wrong.";
                    break;

                case BCL.AuthErrorType.InvalidUser:
                    message = "Account unknown, please signup.";
                    break;

                case BCL.AuthErrorType.UserCollision:
                    message = "Account already exists, please login.";
                    break;

                case BCL.AuthErrorType.WeakPassword:
                    message = "Password must be at least 6 characters";
                    break;
            }

            this.showToast(message, ViewUtils.ATTENTION_LEVEL.WARNING);
        }



        private async void login()
        {

            try
            {
                if (loginBlocked)
                    return;

                loginBlocked = true;

                this.think(true);
                //progress.SetProgress(100, true);

                var error = await SL.session.login(emailInput.Text, passwordInput.Text);

                loginBlocked = false;

                //progress.SetProgress(100, false);

                if (error.HasValue == false)
                {
                    this.think(false);
                    this.hideKeyboard();
                    executeLogin();
                    return;
                }
                else
                {
                    this.think(false);
                    loginFailed(error.Value);
                }
            } catch (Exception e)
            {
                Log.e(TAG, "Had auth exception (" + e.Message + ")", e);
            } finally
            {
                loginBlocked = false;
            }

            
            return;
        }

        private async void executeLogin()
        {
            /*var state = await PlatformState.fetch();

            if (state != null)
            {
                if (await state.invokeNecessaryDialog(this.Activity, false, false) == false)
                    return;
            }*/
         

            if (SL.session.isInited() == false)
                await SL.session.initCloud();


            if (SL.session.isInited() == false)
            {
                this.Activity.showToast("Login failed", ViewUtils.ATTENTION_LEVEL.WARNING);
                return;
            }

            SL.bus.post<Authenticated>(new Authenticated(null));

            Users.syncLocalSettings();

            var agreed = SL.storage.getBoolValue(Storage.AGREED_TO_TERMS, false);

            this.Activity.loadFragment(agreed ? SetupFragment.TAG : DisclaimerFragment.TAG, false, true);
        }



        public override void receiveUpdate(Update pUpdate)
        {
            base.receiveUpdate(pUpdate);

            try
            {

            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during dataupdate (" + e.Message + ")", e);
            }
        }
    }
}
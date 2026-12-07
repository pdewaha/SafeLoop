using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SafeLoop.BCL
{
    public enum AuthErrorType
    {
        Other = 0,
        InvalidCredentials = 1,
        InvalidUser = 2,
        UserCollision = 3,
        WeakPassword = 4,
    }

    public class SessionUser
    {
        public string Uid { get; set; }
        public string Email { get; set; }
    }

    abstract public class Session : module
    {
        public const string TAG = "Session";

        private const string STORAGE_AUTH_UID = "authUid";
        private const string STORAGE_AUTH_EMAIL = "authEmail";
        private const string STORAGE_AUTH_ID_TOKEN = "authIdToken";
        private const string STORAGE_AUTH_REFRESH_TOKEN = "authRefreshToken";
        private const string STORAGE_AUTH_EXPIRES_AT = "authExpiresAt";

        private const string IDENTITY_TOOLKIT_BASE = "https://identitytoolkit.googleapis.com/v1";
        private const string SECURE_TOKEN_URL = "https://securetoken.googleapis.com/v1/token";

        private static readonly SemaphoreSlim TokenRefreshLock = new SemaphoreSlim(1, 1);

        public Session(SL core) : base(core)
        {
        }

        /// <summary>
        /// Returns the Firebase Web API key used for Identity Toolkit REST calls.
        /// Implemented by the platform host (e.g. read from google-services.json resources).
        /// </summary>
        public virtual string getFirebaseApiKey()
        {
            return null;
        }

        public string getSessionID()
        {
            return this.haveSession() ? this.getUser().Uid : null;
        }

        /// <summary>
        /// Returns a valid Firebase ID token, refreshing via REST if near expiration.
        /// </summary>
        public async Task<string> getIdTokenAsync()
        {
            var uid = SL.storage.getString(STORAGE_AUTH_UID, null);
            var idToken = SL.storage.getString(STORAGE_AUTH_ID_TOKEN, null);
            var refreshToken = SL.storage.getString(STORAGE_AUTH_REFRESH_TOKEN, null);

            if (string.IsNullOrEmpty(uid) || string.IsNullOrEmpty(refreshToken))
                return null;

            var expiresAt = SL.storage.getIntValue(STORAGE_AUTH_EXPIRES_AT, 0);
            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            if (!string.IsNullOrEmpty(idToken) && expiresAt > now + 300)
                return idToken;

            await TokenRefreshLock.WaitAsync();
            try
            {
                idToken = SL.storage.getString(STORAGE_AUTH_ID_TOKEN, null);
                expiresAt = SL.storage.getIntValue(STORAGE_AUTH_EXPIRES_AT, 0);
                now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

                if (!string.IsNullOrEmpty(idToken) && expiresAt > now + 300)
                    return idToken;

                var apiKey = getFirebaseApiKey();
                if (string.IsNullOrEmpty(apiKey))
                {
                    Log.e(TAG, "Cannot refresh auth token: Firebase API key is missing");
                    return idToken;
                }

                var client = new RestClient($"{SECURE_TOKEN_URL}?key={Uri.EscapeDataString(apiKey)}");
                var request = new RestRequest() { Method = Method.Post };
                request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                request.AddParameter("grant_type", "refresh_token");
                request.AddParameter("refresh_token", refreshToken);

                var response = await client.ExecuteAsync(request);
                if (!response.IsSuccessful || string.IsNullOrEmpty(response.Content))
                {
                    Log.e(TAG, $"Token refresh failed: {response.StatusCode} - {response.Content}");

                    if ((int)response.StatusCode == 400 && response.Content != null &&
                        (response.Content.Contains("TOKEN_EXPIRED") ||
                         response.Content.Contains("USER_DISABLED") ||
                         response.Content.Contains("USER_NOT_FOUND") ||
                         response.Content.Contains("INVALID_REFRESH_TOKEN")))
                    {
                        clearAuthTokens();
                        destroySession();
                        return null;
                    }

                    return idToken;
                }

                var json = JObject.Parse(response.Content);
                var newIdToken = json["id_token"]?.ToString();
                var newRefreshToken = json["refresh_token"]?.ToString() ?? refreshToken;
                var expiresIn = long.TryParse(json["expires_in"]?.ToString(), out var secs) ? secs : 3600L;

                if (!string.IsNullOrEmpty(newIdToken))
                {
                    SL.storage.setString(STORAGE_AUTH_ID_TOKEN, newIdToken);
                    SL.storage.setString(STORAGE_AUTH_REFRESH_TOKEN, newRefreshToken);
                    SL.storage.setIntValue(STORAGE_AUTH_EXPIRES_AT, DateTimeOffset.UtcNow.ToUnixTimeSeconds() + expiresIn);
                    return newIdToken;
                }

                return idToken;
            }
            catch (Exception e)
            {
                Log.e(TAG, "Exception refreshing Firebase ID token (" + e.Message + ")", e);
                return idToken;
            }
            finally
            {
                TokenRefreshLock.Release();
            }
        }

        public bool isInited()
        {
            return SL.storage.getBoolValue(Storage.SESSION_INITED, false);
        }

        public async Task<AuthErrorType?> signup(string pEmail, string pPassword)
        {
            return await authenticateWithPasswordAsync("accounts:signUp", pEmail, pPassword);
        }

        public async Task<AuthErrorType?> login(string pEmail, string pPassword)
        {
            return await authenticateWithPasswordAsync("accounts:signInWithPassword", pEmail, pPassword);
        }

        private async Task<AuthErrorType?> authenticateWithPasswordAsync(string pEndpoint, string pEmail, string pPassword)
        {
            try
            {
                var apiKey = getFirebaseApiKey();
                if (string.IsNullOrEmpty(apiKey))
                {
                    Log.e(TAG, "Firebase API key is missing");
                    return AuthErrorType.Other;
                }

                var client = new RestClient($"{IDENTITY_TOOLKIT_BASE}/{pEndpoint}?key={Uri.EscapeDataString(apiKey)}");
                var request = new RestRequest() { Method = Method.Post };
                request.AddJsonBody(new
                {
                    email = pEmail?.Trim(),
                    password = pPassword,
                    returnSecureToken = true
                });

                var response = await client.ExecuteAsync(request);
                if (!response.IsSuccessful || string.IsNullOrEmpty(response.Content))
                {
                    var code = extractFirebaseErrorCode(response.Content);
                    Log.w(TAG, $"Auth {pEndpoint} failed ({response.StatusCode}): {code}");
                    return mapFirebaseError(code);
                }

                var json = JObject.Parse(response.Content);
                var uid = json["localId"]?.ToString();
                var email = json["email"]?.ToString() ?? pEmail?.Trim();
                var idToken = json["idToken"]?.ToString();
                var refreshToken = json["refreshToken"]?.ToString();
                var expiresIn = long.TryParse(json["expiresIn"]?.ToString(), out var secs) ? secs : 3600L;

                if (string.IsNullOrEmpty(uid) || string.IsNullOrEmpty(idToken))
                    return AuthErrorType.Other;

                SL.storage.setString(STORAGE_AUTH_UID, uid);
                if (!string.IsNullOrEmpty(email))
                    SL.storage.setString(STORAGE_AUTH_EMAIL, email);
                SL.storage.setString(STORAGE_AUTH_ID_TOKEN, idToken);
                if (!string.IsNullOrEmpty(refreshToken))
                    SL.storage.setString(STORAGE_AUTH_REFRESH_TOKEN, refreshToken);
                SL.storage.setIntValue(STORAGE_AUTH_EXPIRES_AT, DateTimeOffset.UtcNow.ToUnixTimeSeconds() + expiresIn);

                return null;
            }
            catch (Exception e)
            {
                Log.e(TAG, $"Error during {pEndpoint} ({e.Message})", e);
                return AuthErrorType.Other;
            }
        }

        private static string extractFirebaseErrorCode(string pContent)
        {
            if (string.IsNullOrEmpty(pContent))
                return null;

            try
            {
                var json = JObject.Parse(pContent);
                return json["error"]?["message"]?.ToString();
            }
            catch
            {
                return null;
            }
        }

        private static AuthErrorType mapFirebaseError(string pCode)
        {
            if (string.IsNullOrEmpty(pCode))
                return AuthErrorType.Other;

            if (pCode.Contains("EMAIL_NOT_FOUND") || pCode.Contains("USER_NOT_FOUND"))
                return AuthErrorType.InvalidUser;

            if (pCode.Contains("INVALID_PASSWORD") || pCode.Contains("INVALID_LOGIN_CREDENTIALS") || pCode.Contains("INVALID_EMAIL"))
                return AuthErrorType.InvalidCredentials;

            if (pCode.Contains("EMAIL_EXISTS"))
                return AuthErrorType.UserCollision;

            if (pCode.Contains("WEAK_PASSWORD"))
                return AuthErrorType.WeakPassword;

            return AuthErrorType.Other;
        }

        public bool haveSession()
        {
            return this.getUser() != null;
        }

        public bool finishedSetup()
        {
            return SL.storage.getBoolValue(Storage.SETUP_FINALIZED, false);
        }

        public void setInited(bool pEnabled)
        {
            SL.storage.setBoolValue(Storage.SESSION_INITED, pEnabled);
        }

        public SessionUser getUser()
        {
            var uid = SL.storage.getString(STORAGE_AUTH_UID, null);
            if (string.IsNullOrEmpty(uid))
                return null;

            return new SessionUser
            {
                Uid = uid,
                Email = SL.storage.getString(STORAGE_AUTH_EMAIL, null)
            };
        }

        public async Task<bool> initCloud()
        {
            try
            {
                var tasks = new List<Task>();

                tasks.Add(CloudSettings.create<CloudSettings>());
                tasks.Add(Users.create<Users>());
                tasks.Add(Events.create<Events>());
                tasks.Add(Statuses.create<Statuses>());
                tasks.Add(Profiles.create<Profiles>());

                await Task.WhenAll(tasks);

                setInited(true);

                return true;
            }
            catch (Exception e)
            {
                Log.e(TAG, "Exception during cloud init (" + e.Message + ")", e);
                setInited(false);
            }

            return false;
        }

        public bool isSane()
        {
            try
            {
                if (haveSession() == false)
                    return false;

                var cs = CloudSettings.get<CloudSettings>();
                if (cs != null)
                    return true;
            }
            catch (Exception e)
            {
                Log.e(TAG, "Had error during session sanity check (" + e.Message + ")", e);
            }

            return false;
        }

        public void logout()
        {
            if (Coordinator.get().inMasterMode())
                Coordinator.get().resetMasterMode();

            clearAuthTokens();
            destroySession();
        }

        private void clearAuthTokens()
        {
            SL.storage.removeKey(STORAGE_AUTH_UID);
            SL.storage.removeKey(STORAGE_AUTH_EMAIL);
            SL.storage.removeKey(STORAGE_AUTH_ID_TOKEN);
            SL.storage.removeKey(STORAGE_AUTH_REFRESH_TOKEN);
            SL.storage.removeKey(STORAGE_AUTH_EXPIRES_AT);
        }

        private void destroySession()
        {
            setInited(false);

            SL.storage.setIntValue(Storage.LATEST_CONFIRMED_TRACK, 0);
            SL.storage.setBoolValue(Storage.USER_SYNC_NECESSARY, false);
            SL.storage.setBoolValue(Storage.SETUP_FINALIZED, false);
            SL.storage.setBoolValue(Storage.AGREED_TO_TERMS, false);
            SL.storage.setIntValue(Storage.TIP_TRACKER, 0);

            SL.bus.post<SessionEnded>(new SessionEnded());
        }
    }
}

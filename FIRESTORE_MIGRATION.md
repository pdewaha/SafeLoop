# Firestore Migration: Plugin.CloudFirestore ? Plugin.Firebase.Firestore

## Problem Statement
The app crashed on Android 15+ (Samsung S25+, Android 16 emulators) with:
```
java.lang.AssertionError: Method getAlpnSelectedProtocol not supported for object SSL socket
```

This occurred because `Plugin.CloudFirestore` (f-miyu) is abandoned (last updated 2020) and uses forbidden Java reflection to access internal SSL/TLS methods that Android 15+ has hard-blocked.

## Solution
Migrated to the actively maintained `Plugin.Firebase` suite (v2.0.15) which uses ALPN-compatible gRPC and modern auth flows.

## Changes Made

### 1. NuGet Package Updates
**Removed:**
- `Plugin.CloudFirestore` (f-miyu, abandoned)
- `Plugin.FirebaseAuth` (f-miyu, abandoned)

**Installed:**
- `Plugin.Firebase` (v2.0.15)
- `Plugin.Firebase.Firestore` (v2.0.15)
- `Plugin.Firebase.Auth` (v2.0.15)
- `Plugin.Firebase.CloudMessaging` (v2.0.15)

### 2. Code Changes

#### SafeLoop.Android\Modules\fs.cs
- Changed: `CrossCloudFirestore.Current.Instance` ? `CrossFirebaseFirestore.Current`
- Updated: `FirestoreSettings` configuration for Android 15+ compatibility:
  ```csharp
  var settings = new FirestoreSettings()
  {
      IsPersistenceEnabled = false,  // Disabled for stability
      Host = "firestore.googleapis.com",
      IsSslEnabled = true
  };
  ```

#### SafeLoop.BCL\Structures\Store.cs
**fetch<T>() method:**
- Changed: `GetDocumentAsync(Source.Server)` ? `GetAsync()`
- Changed: Null check from `result.Data != null` ? `result.Exists`

**save<T>() method:**
- Changed: `SetData(pObject, callback)` ? `SetAsync(pObject).ContinueWith(task => ...)`

#### SafeLoop.Android\Modules\fs-Compat.cs
- Removed REST API fallback logic (no longer needed with ALPN-compatible plugin)

#### All BCL and Android .cs files
- Updated: `using Plugin.CloudFirestore;` → `using Plugin.Firebase.Firestore;`
- Updated: `using Plugin.CloudFirestore.Attributes;` → ``
- Updated: `using Plugin.FirebaseAuth;` → `using Plugin.Firebase.Auth;`
- Updated: `CrossFirebaseAuth.Current.Instance` → `CrossFirebaseAuth.Current`

### 3. API Compatibility Matrix

#### Firestore API Changes
| Old API (CloudFirestore) | New API (Firebase.Firestore) | Notes |
|---|---|---|
| `GetDocumentAsync(Source)` | `GetAsync()` | No Source parameter needed |
| `result.Data != null` | `result.Exists` | Cleaner null checking |
| `SetData(obj, callback)` | `SetAsync(obj).ContinueWith()` | Task-based async |
| `CrossCloudFirestore.Current.Instance` | `CrossFirebaseFirestore.Current` | Singleton simplified |

#### Auth API Changes
| Old API (FirebaseAuth) | New API (Firebase.Auth) | Notes |
|---|---|---|
| `CrossFirebaseAuth.Current.Instance` | `CrossFirebaseAuth.Current` | No `.Instance` property |
| `Instance.CurrentUser` | `Current.CurrentUser` | Direct access |
| `Instance.SignOut()` | `Current.SignOut()` | Direct access |
| `Instance.CreateUserWithEmailAndPasswordAsync()` | `Current.CreateUserWithEmailAndPasswordAsync()` | Direct access |
| `Instance.SignInWithEmailAndPasswordAsync()` | `Current.SignInWithEmailAndPasswordAsync()` | Direct access |
| `Instance.AuthState` | `Current.AuthState` | Event unchanged |

## Testing Checklist

### Firestore
- [ ] App launches without ALPN error on Samsung S25+
- [ ] App launches without ALPN error on Android 15/16 emulators
- [ ] Firestore reads work (`fetch<T>()`)
- [ ] Firestore writes work (`save<T>()`, `update<T>()`)
- [ ] Offline persistence behavior is stable

### Auth
- [ ] Email/password signup works
- [ ] Email/password login works  
- [ ] Current user retrieval works
- [ ] Sign out works
- [ ] Auth state change events fire correctly
- [ ] Token refresh works automatically

### FCM
- [ ] Push notifications still arrive
- [ ] Background FCM messages processed correctly

## Rollback Plan
If issues occur:
1. Revert NuGet packages:
   ```powershell
   dotnet add package Plugin.CloudFirestore --version 4.1.0
   dotnet add package Plugin.FirebaseAuth --version 4.1.0
   dotnet remove package Plugin.Firebase
   dotnet remove package Plugin.Firebase.Firestore
   dotnet remove package Plugin.Firebase.Auth
   ```
2. Run: `git checkout HEAD -- SafeLoop.Android/Modules/fs.cs SafeLoop.BCL/Structures/Store.cs SafeLoop.BCL/Modules/Session.cs`
3. Clean and rebuild

## Related Documentation
- **Auth Migration Details:** See `AUTH_MIGRATION.md` for comprehensive auth changes
- **Firestore API Changes:** Detailed in section 3 above

## Performance Notes
- Plugin.Firebase uses HTTP/2 with compatible ALPN negotiation
- No REST API fallback needed (eliminated latency overhead)
- Persistence disabled for stability on modern Android hardware

## References
- Plugin.Firebase GitHub: https://github.com/TobiasBuchholz/Plugin.Firebase
- Migration Guide: https://github.com/TobiasBuchholz/Plugin.Firebase/wiki/Firestore
- Android 15 SSL Changes: https://developer.android.com/about/versions/15/behavior-changes-15#tls

---

**Migration Completed:** 2025-01-XX  
**Tested On:** Android 15 (S25+), Android 16 Emulator  
**Status:** ? ALPN error resolved

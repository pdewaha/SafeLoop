# Build & Deployment Checklist

## Pre-Build Steps

### 1. Remove Old Packages (Package Manager Console)
```powershell
cd SafeLoop.Android
dotnet remove package Plugin.CloudFirestore
dotnet remove package Plugin.FirebaseAuth
```

### 2. Install New Plugin.Firebase Packages
```powershell
dotnet add package Plugin.Firebase --version 2.0.15
dotnet add package Plugin.Firebase.Firestore --version 2.0.15
dotnet add package Plugin.Firebase.Auth --version 2.0.15
dotnet add package Plugin.Firebase.CloudMessaging --version 2.0.15
```

### 3. Verify Package References
Open `SafeLoop.Android.csproj` and confirm:
```xml
<PackageReference Include="Plugin.Firebase" Version="2.0.15" />
<PackageReference Include="Plugin.Firebase.Firestore" Version="2.0.15" />
<PackageReference Include="Plugin.Firebase.Auth" Version="2.0.15" />
<PackageReference Include="Plugin.Firebase.CloudMessaging" Version="2.0.15" />
```

And ensure these are **removed**:
```xml
<!-- Should NOT be present -->
<PackageReference Include="Plugin.CloudFirestore" ... />
<PackageReference Include="Plugin.FirebaseAuth" ... />
```

### 4. Clean Build Artifacts
```powershell
Remove-Item -Recurse -Force "SafeLoop.Android\obj"
Remove-Item -Recurse -Force "SafeLoop.Android\bin"
Remove-Item -Recurse -Force "SafeLoop.BCL\obj"
Remove-Item -Recurse -Force "SafeLoop.BCL\bin"
Remove-Item -Recurse -Force "SafeLoop.Loop\obj"
Remove-Item -Recurse -Force "SafeLoop.Loop\bin"
```

### 5. Restore NuGet Packages
In Visual Studio: **Tools** ? **NuGet Package Manager** ? **Manage NuGet Packages for Solution** ? Click **Restore**

Or via command line:
```powershell
dotnet restore SafeLoop.sln
```

## Build Steps

### 6. Build SafeLoop.BCL First
```
Right-click SafeLoop.BCL ? Build
```
**Expected:** ? Build succeeded, 0 errors

### 7. Build SafeLoop.Loop
```
Right-click SafeLoop.Loop ? Build  
```
**Expected:** ? Build succeeded, 0 errors

### 8. Build SafeLoop.Android
```
Right-click SafeLoop.Android ? Rebuild
```
**Expected:** ? Build succeeded, 0 errors

**If errors occur:** Check the Error List window for:
- Missing `Plugin.Firebase.*` references ? Re-run step 2
- `CrossCloudFirestore` not found ? Check that code changes were applied (see FIRESTORE_MIGRATION.md)
- `CrossFirebaseAuth.Current.Instance` ? Should be `CrossFirebaseAuth.Current` (see AUTH_MIGRATION.md)

## Deployment Steps

### 9. Deploy to Device
- Connect Samsung S25+ (or Android 15+ device/emulator) via USB
- Set SafeLoop.Android as startup project
- Press **F5** (Debug) or **Ctrl+F5** (Run without debugging)

### 10. Monitor Logcat for ALPN Errors
In Visual Studio: **View** ? **Other Windows** ? **Device Log**

Filter for: `getAlpnSelectedProtocol`

**Expected:** ? No ALPN errors should appear  
**If ALPN errors still occur:** See Troubleshooting section below

### 11. Test App Functionality
Follow the test checklist in FIRESTORE_MIGRATION.md:

#### Firestore Tests
- [ ] App launches successfully (no crash)
- [ ] Login screen appears
- [ ] Can fetch user data from Firestore
- [ ] Can save data to Firestore  
- [ ] Offline mode works (turn on Airplane mode, app still usable)

#### Auth Tests
- [ ] Can sign in with email/password
- [ ] Can sign up new user
- [ ] Can sign out
- [ ] Auth state persists across app restarts

#### FCM Tests
- [ ] Push notifications arrive when app is in background
- [ ] Push notifications are processed correctly

## Troubleshooting

### Error: "Could not find type Plugin.Firebase.Firestore.CrossFirebaseFirestore"
**Solution:**
1. Close Visual Studio
2. Delete all `bin` and `obj` folders
3. Reopen Visual Studio
4. Restore NuGet packages
5. Rebuild solution

### Error: "CrossFirebaseAuth.Current.Instance" not found
**Solution:** Some files still have the old `.Instance` property. Search for:
```powershell
Get-ChildItem . -Recurse -Filter "*.cs" | Select-String "CrossFirebaseAuth.Current.Instance"
```
Replace with: `CrossFirebaseAuth.Current`

### ALPN Error Still Occurs
**Check:**
1. Confirm Package Manager Console shows `Plugin.Firebase.Firestore 2.0.15` (not `Plugin.CloudFirestore`)
2. Search codebase for old imports:
   ```powershell
   Get-ChildItem . -Recurse -Filter "*.cs" | Select-String "Plugin.CloudFirestore"
   ```
   Should return **0 results**
3. Check `SafeLoop.Android\Modules\fs.cs` line 36:
   ```csharp
   store = CrossFirebaseFirestore.Current;  // NOT CrossCloudFirestore
   ```

### Build Succeeds but App Crashes on Launch
**Check logcat for:**
- `Java.Lang.ClassNotFoundException` ? Old plugin DLLs still cached, clean and rebuild
- `Firebase not initialized` ? Check `google-services.json` is present and Build Action = `GoogleServicesJson`
- `NoSuchMethodError` ? Incompatible Firebase SDK versions, verify all Plugin.Firebase packages are 2.0.15

## Success Criteria
? App launches on Samsung S25+ without crash  
? No `getAlpnSelectedProtocol` errors in logcat  
? User can sign in and access Firestore data  
? Push notifications work  
? No regression in existing functionality

## Final Verification Command
Run this to confirm no old plugin references exist:
```powershell
Get-ChildItem "C:\Users\AlphaByte\Documents\Code\SafeLoop" -Recurse -Filter "*.cs" -Exclude "*.designer.cs" | Select-String "Plugin\.FirebaseAuth|Plugin\.CloudFirestore"
```
**Expected output:** 0 matches

---

**Last Updated:** 2025-01-XX  
**Target Platform:** Android 13.0 (API 33), tested on Android 15+ devices

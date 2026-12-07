# SafeLoop

SafeLoop is a `.NET 10` Android diabetes monitoring and closed-loop companion application with Nightscout integration, AndroidAPS messaging, local SQLite storage, and Firebase (Auth, Firestore, Cloud Messaging, and Cloud Functions) synchronization.

For more information, visit [safeloop.com](https://safeloop.com).

> [!CAUTION]
> **Medical & Regulatory Disclaimer**
>
> SafeLoop is an **experimental, educational, and research project**. It is **not** a medical device, has **not** been reviewed, cleared, or approved by the FDA, EMA, or any other regulatory authority (no CE marking), and is **not** intended for the diagnosis, cure, mitigation, treatment, or prevention of any disease.
>
> **Do not rely on this software for insulin dosing or clinical decisions** without qualified medical supervision and independent verification against approved medical devices. Insulin and diabetes management carry serious risks, including severe hypoglycemia, hyperglycemia, diabetic ketoacidosis (DKA), injury, or death.
>
> This repository is distributed in **source-code form only** and is provided **"AS IS"**, without warranty of any kind, express or implied, as detailed in the [LICENSE](LICENSE). You assume full responsibility and all risk for compiling, configuring, deploying, and using this software.

---

## Repository Structure

| Project / Folder | Target | Purpose |
| --- | --- | --- |
| `SafeLoop.Android` | `net10.0-android` | Android client (`org.safeloop.app`, min SDK 27, target SDK 35) |
| `SafeLoop.BCL` | `netstandard2.0` | Business logic, Firestore REST client, SQLite persistence, OxyPlot view models |
| `SafeLoop.Loop` | `netstandard2.0` | Loop assessment, prediction, and optimization models |
| `Safeloop.Common` | `netstandard2.0` | Shared entities, time/formatting helpers, and constants |
| `SafeLoop.Loop.Tests` | `net10.0` | xUnit unit test suite |
| `SafeLoop.Studio` | Windows Desktop | Desktop simulation and inspection tool |
| `SafeLoop.Cloud Hook` | Node.js 20 | Firebase Cloud Functions (`functions/index.js`) |

---

## Prerequisites

1. **.NET & Android Tooling**
   - [.NET 10 SDK](https://dotnet.microsoft.com/)
   - .NET Android workload (`dotnet workload install android`) or **Visual Studio 2026** (`MSBuild` 18+) with the **.NET for Android** workload
   - Android SDK Platform 36, Build-Tools, and JDK 17+
2. **Firebase Backend Tooling** *(for Cloud Functions deployment)*
   - Node.js `20`
   - Firebase CLI:
     ```bash
     npm install -g firebase-tools
     firebase login
     ```

---

## 1. Configure Firebase & App Settings

`SafeLoop.Android/google-*.json` files are ignored by `.gitignore` so project credentials stay local.

1. In the [Firebase Console](https://console.firebase.google.com/), create or select your Firebase project(s) (for example, separate **UAT** and **Production** projects) and register an Android app with package name **`org.safeloop.app`**.
2. Enable **Firebase Authentication** (Email/Password), **Cloud Firestore**, and **Cloud Messaging**.
3. Copy the template and place your downloaded `google-services.json` files locally:
   - `SafeLoop.Android/google-services.json` — used by `Debug` and `Release` builds
   - `SafeLoop.Android/google-UAT.json` — used by `UAT` builds

   See [SafeLoop.Android/google-services.example.json](SafeLoop.Android/google-services.example.json) for the expected structure.
4. Update Firebase project IDs to match your projects:
   - [SafeLoop.BCL/Modules/fs.cs](SafeLoop.BCL/Modules/fs.cs): `FIREBASE_PROJECT_ID` under `#if UAT` and `#else`
   - [SafeLoop.Cloud Hook/.firebaserc](SafeLoop.Cloud%20Hook/.firebaserc): default Firebase project alias
5. *(Optional)* Configure Nightscout defaults for `UAT` in [SafeLoop.BCL/Modules/Settings.cs](SafeLoop.BCL/Modules/Settings.cs) (`#if UAT`), or configure Nightscout URL/API secret in the app's Setup/Settings UI.

---

## 2. Build & Run the Android App

### Restore Dependencies
```powershell
dotnet restore SafeLoop.sln
```

### Build Solution Configurations
Open `SafeLoop.sln` in Visual Studio or build via `MSBuild.exe`:

```powershell
# Debug
MSBuild.exe SafeLoop.sln /t:Build /p:Configuration=Debug /p:Platform="Any CPU" /m:1

# UAT (uses SafeLoop.Android/google-UAT.json and UAT constants)
MSBuild.exe SafeLoop.sln /t:Build /p:Configuration=UAT /p:Platform="Any CPU" /m:1

# Release (ILLink + AOT)
MSBuild.exe SafeLoop.sln /t:Build /p:Configuration=Release /p:Platform="Any CPU" /m:1 /p:BuildInParallel=false /nr:false
```

### Package & Install APK on a Device or Emulator
```powershell
# Create signed APK for UAT (or Debug / Release)
MSBuild.exe SafeLoop.Android\SafeLoop.Android.csproj /t:SignAndroidPackage /p:Configuration=UAT /p:Platform="Any CPU" /m:1

# Install via adb
adb install -r SafeLoop.Android\bin\UAT\net10.0-android\org.safeloop.app-Signed.apk
```

> **Release Signing:** Configure your Android release keystore in Visual Studio / MSBuild signing properties before distributing `Release` builds. Never commit `.keystore` or `.jks` files to source control.

---

## 3. Deploy Firebase Cloud Functions

```powershell
cd "SafeLoop.Cloud Hook/functions"
npm install
```

Set the Nightscout environment variables used by `SafeLoop.Cloud Hook/functions/index.js` (`NS_SERVER` and `NS_SECRET`) using Firebase Functions config / `.env.<project-id>`, then deploy from `SafeLoop.Cloud Hook`:

```powershell
cd ..
firebase use <your-firebase-project-id>
firebase deploy --only functions
```

---

## 4. Run Unit Tests

```powershell
dotnet test SafeLoop.Loop.Tests\SafeLoop.Loop.Tests.csproj
```

---

## 5. License & Commercial Licensing

`Copyright (C) 2026 pdewaha`

SafeLoop is open-source software licensed under the **GNU General Public License v3.0 (GPL-3.0)** — see [LICENSE](LICENSE) for the full license text.

- **Attribution & Copyleft:** If you distribute or modify SafeLoop (or create derivative works based on it), you must preserve copyright and attribution notices and release your complete corresponding source code under **GPL-3.0**.
- **Commercial Licensing:** If you wish to use, integrate, or distribute SafeLoop in a proprietary, closed-source, or commercial product without the copyleft requirements of the GPL-3.0, a separate commercial license is available. Please contact the author via [https://github.com/pdewaha/SafeLoop](https://github.com/pdewaha/SafeLoop).
- **Contributing:** See [CONTRIBUTING.md](CONTRIBUTING.md) for contributor guidelines and dual-licensing terms.

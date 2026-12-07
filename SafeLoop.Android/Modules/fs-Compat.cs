using Android.App;
using Android.Content;
using Firebase;
using Firebase.Firestore;
using Firebase.Messaging;
using Plugin.Firebase.Firestore;
using Plugin.Firebase.Auth;
using System;
using System.Threading.Tasks;
using Android.Runtime;

namespace SafeLoop.Droid
{
    /// <summary>
    /// This partial class previously contained REST API fallback logic for ALPN errors.
    /// With Plugin.Firebase.Firestore migration, this is no longer needed.
    /// The new plugin uses HTTP/1.1 compatible gRPC which works on Android 15+.
    /// </summary>
    public partial class fs : BCL.fs
    {
        // No custom fetch override needed - BCL Store.fetch<T>() now uses Plugin.Firebase
        // which is ALPN-compatible on Samsung S25+ and Android 15/16 emulators
    }
}

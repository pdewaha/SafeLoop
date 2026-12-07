# Critical API Differences - Plugin.CloudFirestore vs Plugin.Firebase.Firestore

## Problem
The migration is failing because Plugin.Firebase.Firestore has **fundamentally different APIs** than Plugin.CloudFirestore.

## Key API Differences

### Document Snapshots
| Old API (CloudFirestore) | New API (Firebase.Firestore) | Issue |
|---|---|---|
| `IDocumentSnapshot.Data` | No `.Data` property | Data is NOT directly accessible |
| `IDocumentSnapshot.ToObject<T>()` | Must use generic extension | Need to implement custom extension |
| `IDocumentSnapshot.Id` | `IDocumentSnapshot.Reference.Id` | Different property path |

### Document References
| Old API | New API | Issue |
|---|---|---|
| `IFirestore.Document(path)` | `IFirebaseFirestore.GetDocument(path)` | ? Fixed |
| `IDocumentReference.SetAsync(obj)` | `IDocumentReference.SetDataAsync(data)` | Requires Dictionary |
| `IDocumentReference.GetAsync()` | `IDocumentReference.GetDocumentSnapshotAsync<T>()` | Generic required |
| `IDocumentReference.UpdateAsync(obj)` | `IDocumentReference.UpdateDataAsync(dict)` | Requires Dictionary |

### Query Snapshots  
| Old API | New API | Issue |
|---|---|---|
| `IQuerySnapshot.Documents` | `IQuerySnapshot<T>.Documents` | Generic required |
| Documents are `IDocumentSnapshot` | Documents are typed `T` | Completely different |

## Recommendation

**Plugin.Firebase.Firestore is NOT a drop-in replacement** for Plugin.CloudFirestore. The architectural differences are too significant for a simple migration.

### Options:

1. **Stay on Plugin.CloudFirestore 4.1.0** - Keep API 32 target (no Android 15+ support)
2. **Implement wrapper layer** - Create adapter classes to bridge the APIs (2-3 days work)
3. **Migrate to MAUI** - Use modern .NET MAUI with up-to-date bindings
4. **Use REST API** - Bypass gRPC entirely (already partially implemented in fs-Compat.cs)

### Immediate Fix for Android 15+

Since you're hitting ALPN errors on Samsung S25+, the **fastest workaround** is:

1. **Revert to Plugin.CloudFirestore**
2. **Target API 32 instead of API 33**
3. App will still run on Android 15 devices (backward compatible)

This avoids the ALPN issue while keeping your existing codebase working.


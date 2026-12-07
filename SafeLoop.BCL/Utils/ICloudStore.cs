using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SafeLoop.BCL
{
    public enum CloudSource
    {
        Default = 0,
        Server = 1
    }

    public interface ICloudStore
    {
        ICloudDocument Document(string pPath);
        ICloudDocument GetDocument(string pPath);
        ICloudCollection GetCollection(string pPath);
        Task EnableNetworkAsync();
    }

    public interface ICloudQuery
    {
        ICloudQuery OrderBy(string pField, bool pDescending);
        ICloudQuery WhereGreaterThan(string pField, object pValue);
        ICloudQuery LimitTo(long pLimit);
        Task<ICloudQuerySnapshot> GetDocumentsAsync(CloudSource pSource = CloudSource.Default);
    }

    public interface ICloudCollection : ICloudQuery
    {
        ICloudDocument GetDocument(string pPath);
    }

    public interface ICloudDocument
    {
        void SetData<T>(T pValue, Action<Exception> pCallback) where T : class;
        Task SetAsync<T>(T pValue) where T : class;
        Task UpdateAsync(object pDiff);
        Task<T> GetAsync<T>(CloudSource pSource = CloudSource.Default) where T : class, new();
        ICloudCollection GetCollection(string pPath);
    }

    public interface ICloudDocumentSnapshot
    {
        string Id { get; }
        T ToObject<T>() where T : class;
    }

    public interface ICloudQuerySnapshot
    {
        int Count { get; }
        bool IsEmpty { get; }
        IReadOnlyList<ICloudDocumentSnapshot> Documents { get; }
    }
}
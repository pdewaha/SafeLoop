using System;
using System.Collections.Generic;

namespace SafeLoop.Droid
{
    /// <summary>
    /// Thread-safe in-process pub/sub replacing Xamarin.Forms.MessagingCenter.
    /// </summary>
    public static class MessagingCenter
    {
        private readonly struct SubscriptionKey : IEquatable<SubscriptionKey>
        {
            public readonly string Message;
            public readonly Type SenderType;
            public readonly Type ArgType;

            public SubscriptionKey(string message, Type senderType, Type argType)
            {
                Message = message ?? string.Empty;
                SenderType = senderType;
                ArgType = argType;
            }

            public bool Equals(SubscriptionKey other) =>
                Message == other.Message && SenderType == other.SenderType && ArgType == other.ArgType;

            public override bool Equals(object obj) => obj is SubscriptionKey other && Equals(other);

            public override int GetHashCode()
            {
                unchecked
                {
                    int hash = Message.GetHashCode();
                    hash = (hash * 397) ^ SenderType.GetHashCode();
                    hash = (hash * 397) ^ ArgType.GetHashCode();
                    return hash;
                }
            }
        }

        private sealed class Subscription
        {
            public readonly WeakReference Subscriber;
            public readonly WeakReference Source;
            public readonly Delegate Callback;

            public Subscription(object subscriber, object source, Delegate callback)
            {
                Subscriber = new WeakReference(subscriber);
                Source = source != null ? new WeakReference(source) : null;
                Callback = callback;
            }

            public bool MatchesSource(object sender)
            {
                if (Source == null)
                    return true;
                var target = Source.Target;
                return target != null && ReferenceEquals(target, sender);
            }
        }

        private static readonly object SyncLock = new object();
        private static readonly Dictionary<SubscriptionKey, List<Subscription>> Subscriptions =
            new Dictionary<SubscriptionKey, List<Subscription>>();

        public static void Subscribe<TSender>(object subscriber, string message, Action<TSender> callback, TSender source = null)
            where TSender : class
        {
            if (subscriber == null) throw new ArgumentNullException(nameof(subscriber));
            if (callback == null) throw new ArgumentNullException(nameof(callback));

            var key = new SubscriptionKey(message, typeof(TSender), typeof(object));
            lock (SyncLock)
            {
                if (!Subscriptions.TryGetValue(key, out var list))
                {
                    list = new List<Subscription>();
                    Subscriptions[key] = list;
                }
                list.RemoveAll(s => !s.Subscriber.IsAlive || ReferenceEquals(s.Subscriber.Target, subscriber));
                list.Add(new Subscription(subscriber, source, callback));
            }
        }

        public static void Subscribe<TSender, TArgs>(object subscriber, string message, Action<TSender, TArgs> callback, TSender source = null)
            where TSender : class
        {
            if (subscriber == null) throw new ArgumentNullException(nameof(subscriber));
            if (callback == null) throw new ArgumentNullException(nameof(callback));

            var key = new SubscriptionKey(message, typeof(TSender), typeof(TArgs));
            lock (SyncLock)
            {
                if (!Subscriptions.TryGetValue(key, out var list))
                {
                    list = new List<Subscription>();
                    Subscriptions[key] = list;
                }
                list.RemoveAll(s => !s.Subscriber.IsAlive || ReferenceEquals(s.Subscriber.Target, subscriber));
                list.Add(new Subscription(subscriber, source, callback));
            }
        }

        public static void Unsubscribe<TSender>(object subscriber, string message) where TSender : class =>
            Unsubscribe<TSender, object>(subscriber, message);

        public static void Unsubscribe<TSender, TArgs>(object subscriber, string message) where TSender : class
        {
            if (subscriber == null) throw new ArgumentNullException(nameof(subscriber));

            var key = new SubscriptionKey(message, typeof(TSender), typeof(TArgs));
            lock (SyncLock)
            {
                if (!Subscriptions.TryGetValue(key, out var list))
                    return;

                list.RemoveAll(s => !s.Subscriber.IsAlive || ReferenceEquals(s.Subscriber.Target, subscriber));
                if (list.Count == 0)
                    Subscriptions.Remove(key);
            }
        }

        public static void Send<TSender>(TSender sender, string message) where TSender : class
        {
            if (sender == null) return;

            var key = new SubscriptionKey(message, typeof(TSender), typeof(object));
            List<Action<TSender>> targets = null;

            lock (SyncLock)
            {
                if (!Subscriptions.TryGetValue(key, out var list) || list.Count == 0)
                    return;

                list.RemoveAll(s => !s.Subscriber.IsAlive);
                targets = new List<Action<TSender>>(list.Count);
                foreach (var sub in list)
                {
                    if (sub.MatchesSource(sender) && sub.Callback is Action<TSender> action)
                        targets.Add(action);
                }
            }

            foreach (var action in targets)
                action(sender);
        }

        public static void Send<TSender, TArgs>(TSender sender, string message, TArgs args) where TSender : class
        {
            if (sender == null) return;

            var key = new SubscriptionKey(message, typeof(TSender), typeof(TArgs));
            List<Action<TSender, TArgs>> targets = null;

            lock (SyncLock)
            {
                if (!Subscriptions.TryGetValue(key, out var list) || list.Count == 0)
                    return;

                list.RemoveAll(s => !s.Subscriber.IsAlive);
                targets = new List<Action<TSender, TArgs>>(list.Count);
                foreach (var sub in list)
                {
                    if (sub.MatchesSource(sender) && sub.Callback is Action<TSender, TArgs> action)
                        targets.Add(action);
                }
            }

            foreach (var action in targets)
                action(sender, args);
        }
    }
}

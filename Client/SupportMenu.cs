using System;
using System.Threading;
using SamSWAT.FireSupport.Unity;

namespace SamSWAT.FireSupport
{
    // A trader may consume a wheel click before the standard UI spends a request.
    public static class SupportMenu
    {
        private static Func<ESupportType, bool> handler;

        public static bool TryRegister(Func<ESupportType, bool> callback)
        {
            if (callback == null) throw new ArgumentNullException(nameof(callback));
            return Interlocked.CompareExchange(ref handler, callback, null) == null;
        }

        public static void Unregister(Func<ESupportType, bool> callback)
        {
            Interlocked.CompareExchange(ref handler, null, callback);
        }

        internal static bool TryConsume(ESupportType option)
        {
            var current = Volatile.Read(ref handler);
            if (current == null) return false;
            try
            {
                return current(option);
            }
            catch (Exception error)
            {
                // A failing handler may have already committed a transaction.
                UnityEngine.Debug.LogException(error);
                return true;
            }
        }
    }
}

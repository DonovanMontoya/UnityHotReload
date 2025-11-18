using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnityHotReload
{
    /// <summary>
    /// Runtime manager for hot reload functionality.
    /// Handles callbacks and coordination between editor and runtime.
    /// </summary>
    public static class HotReloadManager
    {
        private static readonly List<WeakReference<IHotReloadable>> registeredObjects = new List<WeakReference<IHotReloadable>>();

        /// <summary>
        /// Event fired when a hot reload is about to occur.
        /// </summary>
        public static event Action OnBeforeReload;

        /// <summary>
        /// Event fired after a hot reload completes.
        /// </summary>
        public static event Action OnAfterReload;

        /// <summary>
        /// Register an object to receive hot reload callbacks.
        /// </summary>
        public static void Register(IHotReloadable obj)
        {
            if (obj == null) return;

            // Clean up dead references
            registeredObjects.RemoveAll(wr => !wr.TryGetTarget(out _));

            // Add new reference
            registeredObjects.Add(new WeakReference<IHotReloadable>(obj));
        }

        /// <summary>
        /// Unregister an object from hot reload callbacks.
        /// </summary>
        public static void Unregister(IHotReloadable obj)
        {
            if (obj == null) return;
            registeredObjects.RemoveAll(wr =>
            {
                if (wr.TryGetTarget(out var target))
                    return target == obj;
                return true; // Remove dead references too
            });
        }

        internal static void NotifyBeforeReload()
        {
            try
            {
                OnBeforeReload?.Invoke();

                foreach (var weakRef in registeredObjects.ToArray())
                {
                    if (weakRef.TryGetTarget(out var target))
                    {
                        try
                        {
                            target.OnBeforeHotReload();
                        }
                        catch (Exception e)
                        {
                            Debug.LogError($"Error in OnBeforeHotReload: {e}");
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Error notifying before reload: {e}");
            }
        }

        internal static void NotifyAfterReload()
        {
            try
            {
                foreach (var weakRef in registeredObjects.ToArray())
                {
                    if (weakRef.TryGetTarget(out var target))
                    {
                        try
                        {
                            target.OnAfterHotReload();
                        }
                        catch (Exception e)
                        {
                            Debug.LogError($"Error in OnAfterHotReload: {e}");
                        }
                    }
                }

                OnAfterReload?.Invoke();
            }
            catch (Exception e)
            {
                Debug.LogError($"Error notifying after reload: {e}");
            }
        }
    }
}

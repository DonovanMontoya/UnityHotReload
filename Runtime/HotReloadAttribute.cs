using System;

namespace UnityHotReload
{
    /// <summary>
    /// Mark a class to enable hot reload functionality.
    /// When code changes are detected, methods in this class will be automatically patched.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public class HotReloadAttribute : Attribute
    {
    }

    /// <summary>
    /// Mark a method to be excluded from hot reload.
    /// Useful for constructors or methods that shouldn't be patched at runtime.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Constructor, AllowMultiple = false)]
    public class NoHotReloadAttribute : Attribute
    {
    }

    /// <summary>
    /// Implement this interface to receive callbacks when hot reload occurs.
    /// </summary>
    public interface IHotReloadable
    {
        /// <summary>
        /// Called before the hot reload patch is applied.
        /// Use this to save state that should survive the reload.
        /// </summary>
        void OnBeforeHotReload();

        /// <summary>
        /// Called after the hot reload patch is applied.
        /// Use this to restore state or reinitialize after reload.
        /// </summary>
        void OnAfterHotReload();
    }
}

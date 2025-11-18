using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace UnityHotReload.Editor
{
    /// <summary>
    /// Patches methods at runtime using Harmony.
    /// </summary>
    public class MethodPatcher
    {
        private readonly Harmony harmony;
        private readonly Dictionary<MethodBase, MethodInfo> patchedMethods = new Dictionary<MethodBase, MethodInfo>();

        public MethodPatcher()
        {
            harmony = new Harmony("com.donovan.unityhotreload");
        }

        /// <summary>
        /// Patches methods from the compiled assembly into the running application.
        /// </summary>
        public PatchResult PatchAssembly(byte[] assemblyBytes, byte[] pdbBytes)
        {
            try
            {
                // Load the new assembly
                var newAssembly = Assembly.Load(assemblyBytes, pdbBytes);

                if (newAssembly == null)
                {
                    return PatchResult.Failure("Failed to load compiled assembly");
                }

                var patchedCount = 0;
                var skippedCount = 0;
                var errors = new List<string>();

                // Find all types in the new assembly
                foreach (var newType in newAssembly.GetTypes())
                {
                    // Find the original type in currently loaded assemblies
                    var originalType = FindOriginalType(newType);

                    if (originalType == null)
                    {
                        // This is a new type, we can't hot reload it (would need to instantiate)
                        if (HotReloadSettings.Instance.VerboseLogging)
                        {
                            Debug.Log($"[Hot Reload] New type detected, skipping: {newType.FullName}");
                        }
                        continue;
                    }

                    // Check if type has HotReload attribute or if we should patch all methods
                    var shouldPatch = ShouldPatchType(originalType);

                    if (!shouldPatch)
                    {
                        skippedCount++;
                        continue;
                    }

                    // Patch all methods in the type
                    var result = PatchType(originalType, newType);
                    patchedCount += result.PatchedCount;

                    if (result.Errors.Count > 0)
                    {
                        errors.AddRange(result.Errors);
                    }
                }

                if (patchedCount > 0)
                {
                    if (HotReloadSettings.Instance.ShowNotifications)
                    {
                        Debug.Log($"[Hot Reload] Patched {patchedCount} methods successfully");
                    }
                }

                if (errors.Count > 0)
                {
                    return PatchResult.PartialSuccess(patchedCount, string.Join("\n", errors));
                }

                return PatchResult.Success(patchedCount);
            }
            catch (Exception e)
            {
                var error = $"Patch exception: {e.Message}\n{e.StackTrace}";
                Debug.LogError($"[Hot Reload] {error}");
                return PatchResult.Failure(error);
            }
        }

        private Type FindOriginalType(Type newType)
        {
            var typeName = newType.FullName;

            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (assembly.IsDynamic || assembly == newType.Assembly)
                {
                    continue;
                }

                try
                {
                    var type = assembly.GetType(typeName);
                    if (type != null)
                    {
                        return type;
                    }
                }
                catch
                {
                    // Skip assemblies we can't search
                }
            }

            return null;
        }

        private bool ShouldPatchType(Type type)
        {
            // Check for HotReload attribute
            if (type.GetCustomAttribute<HotReloadAttribute>() != null)
            {
                return true;
            }

            // Check if type is a MonoBehaviour or ScriptableObject (common Unity types)
            if (typeof(MonoBehaviour).IsAssignableFrom(type) ||
                typeof(ScriptableObject).IsAssignableFrom(type))
            {
                return true;
            }

            // By default, patch all non-system types
            return !type.Namespace?.StartsWith("System") == true &&
                   !type.Namespace?.StartsWith("Unity") == true &&
                   !type.Namespace?.StartsWith("UnityEngine") == true &&
                   !type.Namespace?.StartsWith("UnityEditor") == true;
        }

        private TypePatchResult PatchType(Type originalType, Type newType)
        {
            var patchedCount = 0;
            var errors = new List<string>();

            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic |
                                      BindingFlags.Instance | BindingFlags.Static |
                                      BindingFlags.DeclaredOnly;

            // Get all methods from both types
            var originalMethods = originalType.GetMethods(flags);
            var newMethods = newType.GetMethods(flags);

            foreach (var newMethod in newMethods)
            {
                // Skip special methods and methods marked with NoHotReload
                if (newMethod.IsSpecialName ||
                    newMethod.GetCustomAttribute<NoHotReloadAttribute>() != null)
                {
                    continue;
                }

                // Find matching original method
                var originalMethod = FindMatchingMethod(originalMethods, newMethod);

                if (originalMethod == null)
                {
                    if (HotReloadSettings.Instance.VerboseLogging)
                    {
                        Debug.Log($"[Hot Reload] New method detected: {newMethod.Name}");
                    }
                    continue;
                }

                try
                {
                    // Create a replacement method that calls the new implementation
                    var prefix = CreatePrefixPatch(newMethod);

                    // Apply the patch
                    harmony.Patch(originalMethod, prefix: new HarmonyMethod(prefix));

                    patchedMethods[originalMethod] = newMethod;
                    patchedCount++;

                    if (HotReloadSettings.Instance.VerboseLogging)
                    {
                        Debug.Log($"[Hot Reload] Patched: {originalType.Name}.{originalMethod.Name}");
                    }
                }
                catch (Exception e)
                {
                    var error = $"Failed to patch {originalType.Name}.{originalMethod.Name}: {e.Message}";
                    errors.Add(error);
                    Debug.LogError($"[Hot Reload] {error}");
                }
            }

            return new TypePatchResult { PatchedCount = patchedCount, Errors = errors };
        }

        private MethodInfo FindMatchingMethod(MethodInfo[] originalMethods, MethodInfo newMethod)
        {
            foreach (var original in originalMethods)
            {
                if (original.Name != newMethod.Name)
                {
                    continue;
                }

                var originalParams = original.GetParameters();
                var newParams = newMethod.GetParameters();

                if (originalParams.Length != newParams.Length)
                {
                    continue;
                }

                var paramsMatch = true;
                for (int i = 0; i < originalParams.Length; i++)
                {
                    if (originalParams[i].ParameterType.FullName != newParams[i].ParameterType.FullName)
                    {
                        paramsMatch = false;
                        break;
                    }
                }

                if (paramsMatch && original.ReturnType.FullName == newMethod.ReturnType.FullName)
                {
                    return original;
                }
            }

            return null;
        }

        private MethodInfo CreatePrefixPatch(MethodInfo newMethod)
        {
            // For now, we'll use a simple delegation approach
            // In a more advanced implementation, we would dynamically generate IL
            return newMethod;
        }

        public void UnpatchAll()
        {
            harmony.UnpatchAll(harmony.Id);
            patchedMethods.Clear();
        }

        private class TypePatchResult
        {
            public int PatchedCount { get; set; }
            public List<string> Errors { get; set; } = new List<string>();
        }

        public class PatchResult
        {
            public bool IsSuccess { get; private set; }
            public int PatchedMethodCount { get; private set; }
            public string ErrorMessage { get; private set; }

            public static PatchResult Success(int patchedCount)
            {
                return new PatchResult
                {
                    IsSuccess = true,
                    PatchedMethodCount = patchedCount
                };
            }

            public static PatchResult PartialSuccess(int patchedCount, string errors)
            {
                return new PatchResult
                {
                    IsSuccess = true,
                    PatchedMethodCount = patchedCount,
                    ErrorMessage = errors
                };
            }

            public static PatchResult Failure(string errorMessage)
            {
                return new PatchResult
                {
                    IsSuccess = false,
                    ErrorMessage = errorMessage
                };
            }
        }
    }
}

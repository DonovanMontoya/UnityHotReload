using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace UnityHotReload.Editor
{
    /// <summary>
    /// Main engine that orchestrates the hot reload system.
    /// </summary>
    [InitializeOnLoad]
    public class HotReloadEngine
    {
        private static HotReloadEngine instance;
        private CodeFileWatcher fileWatcher;
        private HotReloadCompiler compiler;
        private MethodPatcher patcher;
        private bool isProcessing;

        public static HotReloadEngine Instance => instance ?? (instance = new HotReloadEngine());

        public bool IsEnabled => HotReloadSettings.Instance.Enabled;
        public bool IsProcessing => isProcessing;

        static HotReloadEngine()
        {
            // Initialize on editor load
            EditorApplication.delayCall += () =>
            {
                var _ = Instance; // Force initialization
            };
        }

        private HotReloadEngine()
        {
            Initialize();
        }

        private void Initialize()
        {
            try
            {
                compiler = new HotReloadCompiler();
                patcher = new MethodPatcher();

                if (HotReloadSettings.Instance.Enabled)
                {
                    StartWatching();
                }

                HotReloadSettings.OnSettingsChanged += OnSettingsChanged;

                // Subscribe to play mode changes
                EditorApplication.playModeStateChanged += OnPlayModeStateChanged;

                Debug.Log("[Hot Reload] System initialized successfully");
            }
            catch (Exception e)
            {
                Debug.LogError($"[Hot Reload] Failed to initialize: {e.Message}\n{e.StackTrace}");
            }
        }

        private void OnSettingsChanged()
        {
            if (HotReloadSettings.Instance.Enabled)
            {
                StartWatching();
            }
            else
            {
                StopWatching();
            }
        }

        private void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            switch (state)
            {
                case PlayModeStateChange.EnteredPlayMode:
                    if (HotReloadSettings.Instance.Enabled)
                    {
                        Debug.Log("[Hot Reload] Play mode started - Hot reload is active");
                    }
                    break;

                case PlayModeStateChange.ExitingPlayMode:
                    // Clean up patches when exiting play mode
                    if (patcher != null)
                    {
                        patcher.UnpatchAll();
                    }
                    break;
            }
        }

        private void StartWatching()
        {
            if (fileWatcher != null)
            {
                return; // Already watching
            }

            try
            {
                fileWatcher = new CodeFileWatcher();
                fileWatcher.OnFilesChanged += OnFilesChanged;

                if (HotReloadSettings.Instance.VerboseLogging)
                {
                    Debug.Log("[Hot Reload] File watching started");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[Hot Reload] Failed to start file watcher: {e.Message}");
            }
        }

        private void StopWatching()
        {
            if (fileWatcher != null)
            {
                fileWatcher.Dispose();
                fileWatcher = null;

                if (HotReloadSettings.Instance.VerboseLogging)
                {
                    Debug.Log("[Hot Reload] File watching stopped");
                }
            }
        }

        private void OnFilesChanged(HashSet<string> changedFiles)
        {
            if (!HotReloadSettings.Instance.Enabled ||
                !HotReloadSettings.Instance.AutoReloadOnSave ||
                !EditorApplication.isPlaying ||
                isProcessing)
            {
                return;
            }

            // Trigger hot reload
            EditorApplication.delayCall += () => ProcessChangedFiles(changedFiles);
        }

        private void ProcessChangedFiles(HashSet<string> changedFiles)
        {
            if (isProcessing)
            {
                return;
            }

            isProcessing = true;

            try
            {
                var fileList = string.Join("\n  ", changedFiles.Select(f => System.IO.Path.GetFileName(f)));
                Debug.Log($"[Hot Reload] Processing {changedFiles.Count} changed file(s):\n  {fileList}");

                // Notify before reload
                if (HotReloadSettings.Instance.PreserveState)
                {
                    HotReloadManager.NotifyBeforeReload();
                }

                // Compile the changed files
                var compilationResult = compiler.Compile(changedFiles);

                if (!compilationResult.IsSuccess)
                {
                    Debug.LogError($"[Hot Reload] Compilation failed:\n{compilationResult.ErrorMessage}");
                    return;
                }

                // Patch the methods
                var patchResult = patcher.PatchAssembly(
                    compilationResult.AssemblyBytes,
                    compilationResult.PdbBytes
                );

                if (!patchResult.IsSuccess)
                {
                    Debug.LogError($"[Hot Reload] Patching failed:\n{patchResult.ErrorMessage}");
                    return;
                }

                // Notify after reload
                if (HotReloadSettings.Instance.PreserveState)
                {
                    HotReloadManager.NotifyAfterReload();
                }

                if (HotReloadSettings.Instance.ShowNotifications)
                {
                    var message = $"Hot reload complete! {patchResult.PatchedMethodCount} methods updated.";
                    Debug.Log($"[Hot Reload] {message}");

                    // Show a toast notification
                    EditorWindow.focusedWindow?.ShowNotification(new GUIContent(message));
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[Hot Reload] Unexpected error: {e.Message}\n{e.StackTrace}");
            }
            finally
            {
                isProcessing = false;
            }
        }

        /// <summary>
        /// Manually trigger a hot reload of specific files.
        /// </summary>
        public void TriggerHotReload(IEnumerable<string> files)
        {
            if (!HotReloadSettings.Instance.Enabled)
            {
                Debug.LogWarning("[Hot Reload] Hot reload is disabled in settings");
                return;
            }

            var fileSet = new HashSet<string>(files);
            EditorApplication.delayCall += () => ProcessChangedFiles(fileSet);
        }

        public void Cleanup()
        {
            StopWatching();

            if (patcher != null)
            {
                patcher.UnpatchAll();
            }

            HotReloadSettings.OnSettingsChanged -= OnSettingsChanged;
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace UnityHotReload.Editor
{
    /// <summary>
    /// Watches C# files for changes and triggers hot reload compilation.
    /// </summary>
    public class CodeFileWatcher : IDisposable
    {
        private readonly List<FileSystemWatcher> watchers = new List<FileSystemWatcher>();
        private readonly HashSet<string> changedFiles = new HashSet<string>();
        private readonly object lockObject = new object();
        private double lastChangeTime;
        private bool isDisposed;

        public event Action<HashSet<string>> OnFilesChanged;

        public CodeFileWatcher()
        {
            Initialize();
            EditorApplication.update += Update;
        }

        private void Initialize()
        {
            var projectPath = Path.GetFullPath(Application.dataPath);

            // Watch Assets folder
            var assetsWatcher = CreateWatcher(projectPath, "*.cs");
            if (assetsWatcher != null)
            {
                watchers.Add(assetsWatcher);
            }

            // Watch Packages folder if it exists
            var packagesPath = Path.Combine(Directory.GetParent(projectPath).FullName, "Packages");
            if (Directory.Exists(packagesPath))
            {
                var packagesWatcher = CreateWatcher(packagesPath, "*.cs");
                if (packagesWatcher != null)
                {
                    watchers.Add(packagesWatcher);
                }
            }
        }

        private FileSystemWatcher CreateWatcher(string path, string filter)
        {
            try
            {
                var watcher = new FileSystemWatcher
                {
                    Path = path,
                    Filter = filter,
                    IncludeSubdirectories = true,
                    NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName
                };

                watcher.Changed += OnFileChanged;
                watcher.Created += OnFileChanged;
                watcher.Renamed += OnFileRenamed;

                watcher.EnableRaisingEvents = true;

                if (HotReloadSettings.Instance.VerboseLogging)
                {
                    Debug.Log($"[Hot Reload] Watching: {path}");
                }

                return watcher;
            }
            catch (Exception e)
            {
                Debug.LogError($"[Hot Reload] Failed to create file watcher for {path}: {e.Message}");
                return null;
            }
        }

        private void OnFileChanged(object sender, FileSystemEventArgs e)
        {
            // Ignore meta files and temporary files
            if (e.FullPath.EndsWith(".meta") ||
                e.FullPath.Contains("~") ||
                e.FullPath.Contains(".tmp"))
            {
                return;
            }

            // Ignore files outside Assets or Packages
            var relativePath = GetRelativePath(e.FullPath);
            if (string.IsNullOrEmpty(relativePath))
            {
                return;
            }

            lock (lockObject)
            {
                changedFiles.Add(e.FullPath);
                lastChangeTime = EditorApplication.timeSinceStartup;
            }

            if (HotReloadSettings.Instance.VerboseLogging)
            {
                Debug.Log($"[Hot Reload] File changed: {relativePath}");
            }
        }

        private void OnFileRenamed(object sender, RenamedEventArgs e)
        {
            OnFileChanged(sender, e);
        }

        private void Update()
        {
            if (isDisposed || !HotReloadSettings.Instance.Enabled)
            {
                return;
            }

            HashSet<string> filesToProcess = null;

            lock (lockObject)
            {
                if (changedFiles.Count > 0)
                {
                    // Check if enough time has passed (debounce)
                    var timeSinceLastChange = EditorApplication.timeSinceStartup - lastChangeTime;
                    if (timeSinceLastChange >= HotReloadSettings.Instance.DebounceTime)
                    {
                        filesToProcess = new HashSet<string>(changedFiles);
                        changedFiles.Clear();
                    }
                }
            }

            if (filesToProcess != null && filesToProcess.Count > 0)
            {
                // Filter out files that don't exist or can't be read
                var validFiles = filesToProcess.Where(File.Exists).ToHashSet();

                if (validFiles.Count > 0)
                {
                    OnFilesChanged?.Invoke(validFiles);
                }
            }
        }

        private string GetRelativePath(string fullPath)
        {
            try
            {
                var projectPath = Directory.GetParent(Application.dataPath).FullName;
                var uri = new Uri(projectPath + Path.DirectorySeparatorChar);
                var relativeUri = uri.MakeRelativeUri(new Uri(fullPath));
                return Uri.UnmakeEscapedDataString(relativeUri.ToString()).Replace('/', Path.DirectorySeparatorChar);
            }
            catch
            {
                return null;
            }
        }

        public void Dispose()
        {
            if (isDisposed)
            {
                return;
            }

            isDisposed = true;
            EditorApplication.update -= Update;

            foreach (var watcher in watchers)
            {
                if (watcher != null)
                {
                    watcher.EnableRaisingEvents = false;
                    watcher.Changed -= OnFileChanged;
                    watcher.Created -= OnFileChanged;
                    watcher.Renamed -= OnFileRenamed;
                    watcher.Dispose();
                }
            }

            watchers.Clear();
            changedFiles.Clear();
        }
    }
}

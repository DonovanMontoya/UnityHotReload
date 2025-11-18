using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace UnityHotReload.Editor
{
    /// <summary>
    /// Additional menu items and context menu actions for hot reload.
    /// </summary>
    public static class HotReloadMenuItems
    {
        [MenuItem("Assets/Hot Reload/Reload Selected Files", false, 2000)]
        public static void ReloadSelectedFiles()
        {
            if (!HotReloadSettings.Instance.Enabled)
            {
                EditorUtility.DisplayDialog(
                    "Hot Reload Disabled",
                    "Please enable Hot Reload in Tools > Hot Reload > Control Panel",
                    "OK"
                );
                return;
            }

            if (!EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog(
                    "Not in Play Mode",
                    "Hot reload only works in Play Mode. Please enter Play Mode first.",
                    "OK"
                );
                return;
            }

            var selectedFiles = Selection.objects
                .Select(AssetDatabase.GetAssetPath)
                .Where(path => path.EndsWith(".cs"))
                .Select(Path.GetFullPath)
                .ToList();

            if (selectedFiles.Count == 0)
            {
                EditorUtility.DisplayDialog(
                    "No C# Files Selected",
                    "Please select one or more C# files to reload.",
                    "OK"
                );
                return;
            }

            Debug.Log($"[Hot Reload] Manually reloading {selectedFiles.Count} file(s)");
            HotReloadEngine.Instance.TriggerHotReload(selectedFiles);
        }

        [MenuItem("Assets/Hot Reload/Reload Selected Files", true)]
        public static bool ValidateReloadSelectedFiles()
        {
            return Selection.objects.Any(obj =>
            {
                var path = AssetDatabase.GetAssetPath(obj);
                return !string.IsNullOrEmpty(path) && path.EndsWith(".cs");
            });
        }

        [MenuItem("Tools/Hot Reload/Documentation", false, 100)]
        public static void OpenDocumentation()
        {
            Application.OpenURL("https://github.com/DonovanMontoya/UnityHotReload");
        }

        [MenuItem("Tools/Hot Reload/Report Issue", false, 101)]
        public static void ReportIssue()
        {
            Application.OpenURL("https://github.com/DonovanMontoya/UnityHotReload/issues");
        }
    }
}

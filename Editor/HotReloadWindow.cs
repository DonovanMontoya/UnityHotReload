using UnityEditor;
using UnityEngine;

namespace UnityHotReload.Editor
{
    /// <summary>
    /// Editor window for controlling and monitoring hot reload.
    /// </summary>
    public class HotReloadWindow : EditorWindow
    {
        private Vector2 scrollPosition;
        private GUIStyle headerStyle;
        private GUIStyle boxStyle;
        private bool stylesInitialized;

        [MenuItem("Tools/Hot Reload/Control Panel")]
        public static void ShowWindow()
        {
            var window = GetWindow<HotReloadWindow>("Hot Reload");
            window.minSize = new Vector2(400, 300);
            window.Show();
        }

        [MenuItem("Tools/Hot Reload/Enable")]
        public static void EnableHotReload()
        {
            HotReloadSettings.Instance.Enabled = true;
            Debug.Log("[Hot Reload] Enabled");
        }

        [MenuItem("Tools/Hot Reload/Disable")]
        public static void DisableHotReload()
        {
            HotReloadSettings.Instance.Enabled = false;
            Debug.Log("[Hot Reload] Disabled");
        }

        [MenuItem("Tools/Hot Reload/Enable", true)]
        public static bool ValidateEnableHotReload()
        {
            return !HotReloadSettings.Instance.Enabled;
        }

        [MenuItem("Tools/Hot Reload/Disable", true)]
        public static bool ValidateDisableHotReload()
        {
            return HotReloadSettings.Instance.Enabled;
        }

        private void InitializeStyles()
        {
            if (stylesInitialized) return;

            headerStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 14,
                margin = new RectOffset(0, 0, 10, 10)
            };

            boxStyle = new GUIStyle(GUI.skin.box)
            {
                padding = new RectOffset(10, 10, 10, 10),
                margin = new RectOffset(0, 0, 5, 5)
            };

            stylesInitialized = true;
        }

        private void OnGUI()
        {
            InitializeStyles();

            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

            DrawHeader();
            DrawStatus();
            DrawSettings();
            DrawActions();

            EditorGUILayout.EndScrollView();
        }

        private void DrawHeader()
        {
            EditorGUILayout.BeginVertical(boxStyle);

            EditorGUILayout.LabelField("Unity Hot Reload", headerStyle);
            EditorGUILayout.LabelField(
                "Edit code without stopping the game - changes are applied instantly!",
                EditorStyles.wordWrappedLabel
            );

            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(10);
        }

        private void DrawStatus()
        {
            EditorGUILayout.BeginVertical(boxStyle);
            EditorGUILayout.LabelField("Status", headerStyle);

            var settings = HotReloadSettings.Instance;
            var engine = HotReloadEngine.Instance;

            // Status indicators
            DrawStatusRow("Hot Reload", settings.Enabled ? "Enabled" : "Disabled",
                settings.Enabled ? Color.green : Color.gray);

            DrawStatusRow("Play Mode", EditorApplication.isPlaying ? "Running" : "Stopped",
                EditorApplication.isPlaying ? Color.green : Color.yellow);

            DrawStatusRow("Processing", engine.IsProcessing ? "Active" : "Idle",
                engine.IsProcessing ? Color.yellow : Color.green);

            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(10);
        }

        private void DrawStatusRow(string label, string value, Color color)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(label, GUILayout.Width(120));

            var originalColor = GUI.contentColor;
            GUI.contentColor = color;
            EditorGUILayout.LabelField(value, EditorStyles.boldLabel);
            GUI.contentColor = originalColor;

            EditorGUILayout.EndHorizontal();
        }

        private void DrawSettings()
        {
            EditorGUILayout.BeginVertical(boxStyle);
            EditorGUILayout.LabelField("Settings", headerStyle);

            var settings = HotReloadSettings.Instance;

            EditorGUI.BeginChangeCheck();

            settings.Enabled = EditorGUILayout.Toggle(
                new GUIContent("Enable Hot Reload", "Master switch for hot reload functionality"),
                settings.Enabled
            );

            EditorGUI.BeginDisabledGroup(!settings.Enabled);

            settings.AutoReloadOnSave = EditorGUILayout.Toggle(
                new GUIContent("Auto Reload on Save", "Automatically reload when files are saved"),
                settings.AutoReloadOnSave
            );

            settings.ShowNotifications = EditorGUILayout.Toggle(
                new GUIContent("Show Notifications", "Display notifications when hot reload completes"),
                settings.ShowNotifications
            );

            settings.PreserveState = EditorGUILayout.Toggle(
                new GUIContent("Preserve State", "Call OnBeforeHotReload/OnAfterHotReload callbacks"),
                settings.PreserveState
            );

            settings.VerboseLogging = EditorGUILayout.Toggle(
                new GUIContent("Verbose Logging", "Enable detailed logging for debugging"),
                settings.VerboseLogging
            );

            EditorGUILayout.Space(5);

            settings.DebounceTime = EditorGUILayout.Slider(
                new GUIContent("Debounce Time (seconds)", "Wait time after file changes before reloading"),
                settings.DebounceTime,
                0.1f,
                5.0f
            );

            EditorGUI.EndDisabledGroup();

            if (EditorGUI.EndChangeCheck())
            {
                EditorUtility.SetDirty(settings);
            }

            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(10);
        }

        private void DrawActions()
        {
            EditorGUILayout.BeginVertical(boxStyle);
            EditorGUILayout.LabelField("Actions", headerStyle);

            EditorGUI.BeginDisabledGroup(!HotReloadSettings.Instance.Enabled || !EditorApplication.isPlaying);

            if (GUILayout.Button("Trigger Manual Reload", GUILayout.Height(30)))
            {
                // This would require selecting files - for now just show a message
                EditorUtility.DisplayDialog(
                    "Manual Reload",
                    "Select the C# files you want to reload in the Project window, " +
                    "then use the context menu 'Hot Reload/Reload Selected Files'.",
                    "OK"
                );
            }

            EditorGUI.EndDisabledGroup();

            EditorGUILayout.Space(10);

            EditorGUILayout.HelpBox(
                "Hot Reload is active when:\n" +
                "• Hot Reload is enabled\n" +
                "• Unity is in Play Mode\n" +
                "• You save a C# file\n\n" +
                "Tip: Use [HotReload] attribute on classes for explicit opt-in, " +
                "or implement IHotReloadable for state preservation.",
                MessageType.Info
            );

            EditorGUILayout.EndVertical();
        }

        private void OnInspectorUpdate()
        {
            // Refresh the window periodically
            Repaint();
        }
    }
}

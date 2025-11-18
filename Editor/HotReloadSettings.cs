using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace UnityHotReload.Editor
{
    /// <summary>
    /// Settings for the Unity Hot Reload system.
    /// </summary>
    [Serializable]
    public class HotReloadSettings : ScriptableObject
    {
        private static HotReloadSettings instance;

        [SerializeField]
        private bool enabled = true;

        [SerializeField]
        private bool autoReloadOnSave = true;

        [SerializeField]
        private bool showNotifications = true;

        [SerializeField]
        private bool verboseLogging = false;

        [SerializeField]
        private bool preserveState = true;

        [SerializeField]
        private float debounceTime = 0.5f;

        public bool Enabled
        {
            get => enabled;
            set
            {
                if (enabled != value)
                {
                    enabled = value;
                    Save();
                    OnSettingsChanged?.Invoke();
                }
            }
        }

        public bool AutoReloadOnSave
        {
            get => autoReloadOnSave;
            set
            {
                if (autoReloadOnSave != value)
                {
                    autoReloadOnSave = value;
                    Save();
                }
            }
        }

        public bool ShowNotifications
        {
            get => showNotifications;
            set
            {
                if (showNotifications != value)
                {
                    showNotifications = value;
                    Save();
                }
            }
        }

        public bool VerboseLogging
        {
            get => verboseLogging;
            set
            {
                if (verboseLogging != value)
                {
                    verboseLogging = value;
                    Save();
                }
            }
        }

        public bool PreserveState
        {
            get => preserveState;
            set
            {
                if (preserveState != value)
                {
                    preserveState = value;
                    Save();
                }
            }
        }

        public float DebounceTime
        {
            get => debounceTime;
            set
            {
                if (Math.Abs(debounceTime - value) > 0.001f)
                {
                    debounceTime = Mathf.Max(0.1f, value);
                    Save();
                }
            }
        }

        public static event Action OnSettingsChanged;

        public static HotReloadSettings Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = LoadOrCreate();
                }
                return instance;
            }
        }

        private static string SettingsPath => "Assets/Editor/HotReloadSettings.asset";

        private static HotReloadSettings LoadOrCreate()
        {
            var settings = AssetDatabase.LoadAssetAtPath<HotReloadSettings>(SettingsPath);

            if (settings == null)
            {
                settings = CreateInstance<HotReloadSettings>();

                // Ensure directory exists
                var directory = Path.GetDirectoryName(SettingsPath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                AssetDatabase.CreateAsset(settings, SettingsPath);
                AssetDatabase.SaveAssets();
            }

            return settings;
        }

        private void Save()
        {
            EditorUtility.SetDirty(this);
            AssetDatabase.SaveAssets();
        }
    }
}

using UnityEngine;

namespace AutoSaveRecovery
{
    /// <summary>
    /// Configuration settings for the Auto-Save & Scene Recovery system.
    /// All settings are saved in EditorPrefs for persistence across sessions.
    /// </summary>
    public static class AutoSaveSettings
    {
        private const string PREFIX = "AutoSaveRecovery_";

        public const string BACKUP_FOLDER = ".autosave-recovery";

        // Default values
        private const float DEFAULT_SAVE_INTERVAL = 5f; // minutes
        private const int DEFAULT_MAX_BACKUPS = 20;
        private const bool DEFAULT_ENABLED = true;

        // Setting keys
        private static string GetKey(string name) => PREFIX + name;

        public static float SaveInterval
        {
            get => EditorPrefs.GetFloat(GetKey("SaveInterval"), DEFAULT_SAVE_INTERVAL);
            set => EditorPrefs.SetFloat(GetKey("SaveInterval"), Mathf.Max(1f, value));
        }

        public static int MaxBackupsPerScene
        {
            get => EditorPrefs.GetInt(GetKey("MaxBackups"), DEFAULT_MAX_BACKUPS);
            set => EditorPrefs.SetInt(GetKey("MaxBackups"), Mathf.Max(1, value));
        }

        public static bool IsEnabled
        {
            get => EditorPrefs.GetBool(GetKey("Enabled"), DEFAULT_ENABLED);
            set => EditorPrefs.SetBool(GetKey("Enabled"), value);
        }

        public static void ResetToDefaults()
        {
            SaveInterval = DEFAULT_SAVE_INTERVAL;
            MaxBackupsPerScene = DEFAULT_MAX_BACKUPS;
            IsEnabled = DEFAULT_ENABLED;
        }
    }
}

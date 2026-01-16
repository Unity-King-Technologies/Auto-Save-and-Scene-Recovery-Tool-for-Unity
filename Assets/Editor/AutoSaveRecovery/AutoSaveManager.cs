using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AutoSaveRecovery
{
    /// <summary>
    /// Main auto-save manager.
    /// Runs in the background and automatically saves scenes at configured intervals.
    /// Uses EditorApplication.update to remain lightweight and non-blocking.
    /// </summary>
    [InitializeOnLoad]
    public static class AutoSaveManager
    {
        private static double lastSaveTime = 0;
        private static bool hasInitialized = false;

        static AutoSaveManager()
        {
            if (!hasInitialized)
            {
                EditorApplication.update += OnEditorUpdate;
                hasInitialized = true;
                Debug.Log("[Auto-Save] Manager initialized");
            }
        }

        private static void OnEditorUpdate()
        {
            // Skip if disabled
            if (!AutoSaveSettings.IsEnabled)
                return;

            // Skip if not enough time has passed
            double saveIntervalSeconds = AutoSaveSettings.SaveInterval * 60;
            if (EditorApplication.timeSinceStartup - lastSaveTime < saveIntervalSeconds)
                return;

            // Skip if playing or compiling
            if (EditorApplication.isPlaying || EditorApplication.isCompiling)
                return;

            // Skip if no scene is open
            if (EditorSceneManager.GetActiveScene().name == null)
                return;

            // Perform the save
            PerformAutoSave();
            lastSaveTime = EditorApplication.timeSinceStartup;
        }

        private static void PerformAutoSave()
        {
            var activeScene = EditorSceneManager.GetActiveScene();

            // Skip if the scene hasn't been saved yet (no path)
            if (string.IsNullOrEmpty(activeScene.path))
                return;

            // Also save the project to catch any asset changes
            EditorSceneManager.SaveScene(activeScene);
            AssetDatabase.SaveAssets();

            // Create a backup
            SceneBackupService.BackupScene(activeScene.path);
        }

        public static void ManualSave()
        {
            PerformAutoSave();
            Debug.Log("[Auto-Save] Manual save performed");
        }

        public static void Reset()
        {
            lastSaveTime = 0;
        }
    }
}

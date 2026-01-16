using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AutoSaveRecovery
{
    /// <summary>
    /// Recovery window for viewing and restoring scene backups.
    /// Provides a dedicated EditorWindow interface for the auto-save system.
    /// </summary>
    public class RecoveryWindow : EditorWindow
    {
        private Vector2 scrollPosition = Vector2.zero;
        private string selectedScene = null;
        private List<string> availableScenes = new List<string>();
        private List<SceneBackupService.BackupInfo> backupsForSelectedScene = new List<SceneBackupService.BackupInfo>();

        private GUIStyle headerStyle;
        private GUIStyle warningStyle;

        [MenuItem("Tools/Auto-Save & Scene Recovery")]
        public static void ShowWindow()
        {
            GetWindow<RecoveryWindow>("Scene Recovery");
        }

        private void OnEnable()
        {
            RefreshSceneList();
        }

        private void OnGUI()
        {
            InitializeStyles();

            EditorGUILayout.LabelField("Auto-Save & Scene Recovery", headerStyle);
            EditorGUILayout.Space();

            DrawSettings();
            EditorGUILayout.Space();

            DrawSceneSelector();
            EditorGUILayout.Space();

            DrawBackupList();
        }

        private void InitializeStyles()
        {
            if (headerStyle == null)
            {
                headerStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 16,
                    fontStyle = FontStyle.Bold
                };
            }

            if (warningStyle == null)
            {
                warningStyle = new GUIStyle(GUI.skin.label)
                {
                    normal = { textColor = new Color(1, 0.5f, 0) }
                };
            }
        }

        private void DrawSettings()
        {
            EditorGUILayout.LabelField("Settings", EditorStyles.boldLabel);

            bool wasEnabled = AutoSaveSettings.IsEnabled;
            bool isEnabled = EditorGUILayout.Toggle("Auto-Save Enabled", AutoSaveSettings.IsEnabled);
            if (isEnabled != wasEnabled)
                AutoSaveSettings.IsEnabled = isEnabled;

            float interval = AutoSaveSettings.SaveInterval;
            float newInterval = EditorGUILayout.FloatField("Save Interval (minutes)", interval);
            if (newInterval != interval)
                AutoSaveSettings.SaveInterval = newInterval;

            int maxBackups = AutoSaveSettings.MaxBackupsPerScene;
            int newMaxBackups = EditorGUILayout.IntField("Max Backups Per Scene", maxBackups);
            if (newMaxBackups != maxBackups)
                AutoSaveSettings.MaxBackupsPerScene = newMaxBackups;

            EditorGUILayout.Space();

            if (GUILayout.Button("Manual Save Now", GUILayout.Height(30)))
            {
                AutoSaveManager.ManualSave();
                ShowNotification(new GUIContent("Scene saved!"));
            }

            if (GUILayout.Button("Reset to Defaults", GUILayout.Height(25)))
            {
                AutoSaveSettings.ResetToDefaults();
            }
        }

        private void DrawSceneSelector()
        {
            EditorGUILayout.LabelField("Available Scenes", EditorStyles.boldLabel);

            if (GUILayout.Button("Refresh Scenes", GUILayout.Height(25)))
            {
                RefreshSceneList();
            }

            if (availableScenes.Count == 0)
            {
                EditorGUILayout.HelpBox("No scenes found in project.", MessageType.Info);
                return;
            }

            int currentIndex = availableScenes.IndexOf(selectedScene);
            if (currentIndex < 0) currentIndex = 0;

            int newIndex = EditorGUILayout.Popup("Select Scene", currentIndex, availableScenes.ToArray());
            if (newIndex != currentIndex)
            {
                selectedScene = availableScenes[newIndex];
                RefreshBackupList();
            }
        }

        private void DrawBackupList()
        {
            EditorGUILayout.LabelField("Backups", EditorStyles.boldLabel);

            if (string.IsNullOrEmpty(selectedScene))
            {
                EditorGUILayout.HelpBox("Select a scene to view backups.", MessageType.Info);
                return;
            }

            if (backupsForSelectedScene.Count == 0)
            {
                EditorGUILayout.HelpBox($"No backups found for {selectedScene}", MessageType.Info);
                return;
            }

            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

            for (int i = 0; i < backupsForSelectedScene.Count; i++)
            {
                var backup = backupsForSelectedScene[i];

                EditorGUILayout.BeginHorizontal(GUI.skin.box);

                EditorGUILayout.BeginVertical();
                EditorGUILayout.LabelField($"Backup {i + 1}", EditorStyles.boldLabel);
                EditorGUILayout.LabelField($"Time: {TimeUtils.FormatTimestamp(backup.Timestamp)}");
                EditorGUILayout.LabelField($"Size: {backup.FileSizeBytes / 1024}KB");
                EditorGUILayout.EndVertical();

                if (GUILayout.Button("Restore", GUILayout.Width(80), GUILayout.Height(60)))
                {
                    if (EditorUtility.DisplayDialog(
                        "Restore Backup?",
                        $"Restore {selectedScene} from {TimeUtils.FormatTimestamp(backup.Timestamp)}?\n\nYour current scene will be backed up first.",
                        "Restore", "Cancel"))
                    {
                        if (SceneBackupService.RestoreBackup(backup.BackupPath))
                        {
                            ShowNotification(new GUIContent("Backup restored successfully!"));
                            RefreshBackupList();
                        }
                        else
                        {
                            EditorUtility.DisplayDialog("Error", "Failed to restore backup.", "OK");
                        }
                    }
                }

                EditorGUILayout.EndHorizontal();
                EditorGUILayout.Space();
            }

            EditorGUILayout.EndScrollView();
        }

        private void RefreshSceneList()
        {
            availableScenes.Clear();
            string[] sceneGuids = AssetDatabase.FindAssets("t:Scene");

            foreach (string guid in sceneGuids)
            {
                string scenePath = AssetDatabase.GUIDToAssetPath(guid);
                string sceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);
                availableScenes.Add(sceneName);
            }

            availableScenes.Sort();

            if (availableScenes.Count > 0 && string.IsNullOrEmpty(selectedScene))
                selectedScene = availableScenes[0];

            RefreshBackupList();
        }

        private void RefreshBackupList()
        {
            if (string.IsNullOrEmpty(selectedScene))
            {
                backupsForSelectedScene.Clear();
                return;
            }

            backupsForSelectedScene = SceneBackupService.GetBackupsForScene(selectedScene);
        }
    }
}

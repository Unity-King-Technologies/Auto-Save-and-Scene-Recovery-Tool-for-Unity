using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEditor;

namespace AutoSaveRecovery
{
    /// <summary>
    /// Handles all scene backup operations.
    /// Saves copies of scenes with timestamps and manages backup metadata.
    /// </summary>
    public static class SceneBackupService
    {
        public class BackupInfo
        {
            public string BackupPath { get; set; }
            public DateTime Timestamp { get; set; }
            public string SceneName { get; set; }
            public long FileSizeBytes { get; set; }

            public override string ToString()
            {
                return $"{TimeUtils.FormatTimestamp(Timestamp)} ({FileSizeBytes / 1024}KB)";
            }
        }

        public static void BackupScene(string scenePath)
        {
            if (string.IsNullOrEmpty(scenePath))
                return;

            string sceneName = Path.GetFileNameWithoutExtension(scenePath);
            string backupDir = GetSceneBackupDirectory(sceneName);

            // Create backup directory if it doesn't exist
            if (!Directory.Exists(backupDir))
                Directory.CreateDirectory(backupDir);

            try
            {
                // Generate timestamped backup filename
                string timestamp = System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss-fff");
                string backupFileName = $"{sceneName}_{timestamp}.unity";
                string backupPath = Path.Combine(backupDir, backupFileName);

                // Copy the scene file
                File.Copy(scenePath, backupPath, true);

                // Save metadata
                SaveBackupMetadata(backupPath, sceneName);

                Debug.Log($"[Auto-Save] Scene backed up: {sceneName}");

                // Cleanup old backups
                BackupCleaner.CleanupOldBackups(sceneName);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Auto-Save] Failed to backup scene {sceneName}: {ex.Message}");
            }
        }

        public static List<BackupInfo> GetBackupsForScene(string sceneName)
        {
            string backupDir = GetSceneBackupDirectory(sceneName);
            var backups = new List<BackupInfo>();

            if (!Directory.Exists(backupDir))
                return backups;

            var backupFiles = Directory.GetFiles(backupDir, "*.unity")
                .OrderByDescending(File.GetLastWriteTime);

            foreach (var file in backupFiles)
            {
                try
                {
                    var info = new FileInfo(file);
                    backups.Add(new BackupInfo
                    {
                        BackupPath = file,
                        Timestamp = info.LastWriteTime,
                        SceneName = sceneName,
                        FileSizeBytes = info.Length
                    });
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"Failed to read backup info: {ex.Message}");
                }
            }

            return backups;
        }

        public static bool RestoreBackup(string backupPath)
        {
            if (!File.Exists(backupPath))
            {
                Debug.LogError($"Backup file not found: {backupPath}");
                return false;
            }

            try
            {
                // Find the original scene path
                string sceneName = Path.GetFileNameWithoutExtension(backupPath).Split('_')[0];
                string[] sceneGuids = AssetDatabase.FindAssets($"t:Scene {sceneName}", null);

                if (sceneGuids.Length == 0)
                {
                    Debug.LogError($"Original scene not found: {sceneName}");
                    return false;
                }

                string originalScenePath = AssetDatabase.GUIDToAssetPath(sceneGuids[0]);

                // Create a temporary backup of the current version
                string timestamp = System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss-fff");
                string backupDir = GetSceneBackupDirectory(sceneName);
                string beforeRestorePath = Path.Combine(backupDir, $"{sceneName}_before-restore_{timestamp}.unity");

                if (File.Exists(originalScenePath))
                {
                    File.Copy(originalScenePath, beforeRestorePath, true);
                }

                // Restore the backup
                File.Copy(backupPath, originalScenePath, true);

                // Reload the scene
                EditorSceneManager.OpenScene(originalScenePath, OpenSceneMode.Single);

                Debug.Log($"[Auto-Save] Scene restored from backup: {sceneName}");
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to restore backup: {ex.Message}");
                return false;
            }
        }

        private static void SaveBackupMetadata(string backupPath, string sceneName)
        {
            try
            {
                string metaPath = backupPath + ".meta.txt";
                string metadata = $"Timestamp: {TimeUtils.FormatTimestamp(System.DateTime.Now)}\n" +
                                  $"SceneName: {sceneName}\n" +
                                  $"FileSize: {new FileInfo(backupPath).Length} bytes";
                File.WriteAllText(metaPath, metadata);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"Failed to save metadata: {ex.Message}");
            }
        }

        private static string GetSceneBackupDirectory(string sceneName)
        {
            string projectRoot = Path.GetDirectoryName(Application.dataPath);
            string backupRoot = Path.Combine(projectRoot, AutoSaveSettings.BACKUP_FOLDER);
            return Path.Combine(backupRoot, sceneName);
        }
    }
}

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AutoSaveRecovery
{
    /// <summary>
    /// Handles automatic cleanup of old backup files.
    /// Maintains the maximum number of backups per scene.
    /// </summary>
    public static class BackupCleaner
    {
        public static void CleanupOldBackups(string sceneName)
        {
            string backupDir = GetSceneBackupDirectory(sceneName);

            if (!Directory.Exists(backupDir))
                return;

            var backupFiles = Directory.GetFiles(backupDir, "*.unity")
                .OrderByDescending(File.GetLastWriteTime)
                .ToList();

            int maxBackups = AutoSaveSettings.MaxBackupsPerScene;

            // Delete backups beyond the max count
            for (int i = maxBackups; i < backupFiles.Count; i++)
            {
                try
                {
                    File.Delete(backupFiles[i]);
                    string metaFile = backupFiles[i] + ".meta.txt";
                    if (File.Exists(metaFile))
                        File.Delete(metaFile);
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"Failed to delete old backup: {ex.Message}");
                }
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

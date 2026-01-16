using UnityEngine;

namespace AutoSaveRecovery
{
    /// <summary>
    /// Utility functions for time-based operations.
    /// </summary>
    public static class TimeUtils
    {
        public static string FormatTimestamp(System.DateTime dateTime)
        {
            return dateTime.ToString("yyyy-MM-dd HH:mm:ss");
        }

        public static System.DateTime ParseTimestamp(string timestamp)
        {
            if (System.DateTime.TryParse(timestamp, out var result))
            {
                return result;
            }
            return System.DateTime.Now;
        }

        public static string GetRelativeTime(System.DateTime dateTime)
        {
            var elapsed = System.DateTime.Now - dateTime;

            if (elapsed.TotalSeconds < 60)
                return "Just now";
            if (elapsed.TotalMinutes < 60)
                return $"{(int)elapsed.TotalMinutes}m ago";
            if (elapsed.TotalHours < 24)
                return $"{(int)elapsed.TotalHours}h ago";

            return $"{(int)elapsed.TotalDays}d ago";
        }
    }
}

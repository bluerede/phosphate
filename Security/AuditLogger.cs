using System;
using System.IO;
using ProjectSecurity.Engine;

namespace ProjectSecurity.Security
{
    public static class AuditLogger
    {
        public static void WriteLog(string level, string message)
        {
            try
            {
                if (!Directory.Exists(EnvironmentManager.LogsPath))
                {
                    Directory.CreateDirectory(EnvironmentManager.LogsPath);
                }

                string fileName = $"audit_{DateTime.Now:yyyy-MM-dd}.log";
                string fullPath = Path.Combine(EnvironmentManager.LogsPath, fileName);
                string logLine = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}{Environment.NewLine}";

                File.AppendAllText(fullPath, logLine);
            }
            catch
            {
                
            }
        }
    }
}

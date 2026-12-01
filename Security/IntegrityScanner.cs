using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace ProjectSecurity.Security
{
    public class ScanResult
    {
        public bool IsSafe { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<string> DetectedThreats { get; set; } = new List<string>();
    }

    public static class IntegrityScanner
    {
        private static readonly string[] DangerousKeywords =
        {
            "os.execute",
            "io.popen",
            "io.open",
            "loadstring",
            "getfenv",
            "setfenv",
            "dofile",
            "loadfile",
            "HttpGet",
            "HttpPost",
            "ShellExecute",
            "require("
        };

        public static string CalculateSHA256(string filePath)
        {
            if (!File.Exists(filePath)) return string.Empty;

            using var sha256 = SHA256.Create();
            using var stream = File.OpenRead(filePath);
            byte[] hashBytes = sha256.ComputeHash(stream);
            return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
        }

        
        public static ScanResult ScanMapFile(string mapFilePath)
        {
            var result = new ScanResult { IsSafe = true };

            if (!File.Exists(mapFilePath))
            {
                result.IsSafe = false;
                result.Message = "Map file not found.";
                return result;
            }

            try
            {
                byte[] rawBytes = File.ReadAllBytes(mapFilePath);
                
               
                string utf8Content = Encoding.UTF8.GetString(rawBytes);
                string asciiContent = Encoding.ASCII.GetString(rawBytes);

                foreach (var keyword in DangerousKeywords)
                {
                    bool foundInUtf8 = utf8Content.Contains(keyword, StringComparison.OrdinalIgnoreCase);
                    bool foundInAscii = asciiContent.Contains(keyword, StringComparison.OrdinalIgnoreCase);

                    if (foundInUtf8 || foundInAscii)
                    {
                        result.IsSafe = false;
                        if (!result.DetectedThreats.Contains(keyword))
                        {
                            result.DetectedThreats.Add(keyword);
                        }
                    }
                }

                
                bool isBinary = rawBytes.Length >= 8 && Encoding.ASCII.GetString(rawBytes, 0, 8) == "<roblox!";
                string formatTag = isBinary ? "Binary" : "XML";

                result.Message = result.IsSafe
                    ? $"Map clean ({formatTag} format, {rawBytes.Length / 1024} KB). No malicious patterns detected."
                    : $"SECURITY ALERT ({formatTag}): Blocked dangerous calls -> {string.Join(", ", result.DetectedThreats)}";
            }
            catch (Exception ex)
            {
                result.IsSafe = false;
                result.Message = $"Scan error: {ex.Message}";
            }

            return result;
        }
    }
}

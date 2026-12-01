using System.IO;
using System.Text.Json;
using ProjectSecurity.Models;

namespace ProjectSecurity.Engine
{
    public static class ConfigManager
    {
        private static readonly string SettingsFilePath = Path.Combine(EnvironmentManager.ConfigPath, "settings.json");

        public static UserSettings LoadSettings()
        {
            if (!File.Exists(SettingsFilePath))
            {
                var defaultSettings = new UserSettings();
                SaveSettings(defaultSettings);
                return defaultSettings;
            }

            try
            {
                string json = File.ReadAllText(SettingsFilePath);
                return JsonSerializer.Deserialize<UserSettings>(json) ?? new UserSettings();
            }
            catch
            {
                return new UserSettings();
            }
        }

        public static void SaveSettings(UserSettings settings)
        {
            try
            {
                string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(SettingsFilePath, json);
            }
            catch { }
        }
    }
}

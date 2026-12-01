using System;
using System.IO;

namespace ProjectSecurity.Engine
{
    public static class EnvironmentManager
    {
        public static readonly string BasePath = AppDomain.CurrentDomain.BaseDirectory;
        public static readonly string ClientsPath = Path.Combine(BasePath, "Clients");
        public static readonly string MapsPath = Path.Combine(BasePath, "Maps");
        public static readonly string ScriptsPath = Path.Combine(BasePath, "Scripts");
        public static readonly string LogsPath = Path.Combine(BasePath, "Logs");
        public static readonly string ConfigPath = Path.Combine(BasePath, "Config");
        
        // Yerel Katalog Dizinleri
        public static readonly string AssetsPath = Path.Combine(BasePath, "Assets");
        public static readonly string HatsPath = Path.Combine(AssetsPath, "Hats");
        public static readonly string TShirtsPath = Path.Combine(AssetsPath, "TShirts");
        public static readonly string FacesPath = Path.Combine(AssetsPath, "Faces");

        public static void InitializeEnvironment()
        {
            string[] directories = 
            { 
                ClientsPath, MapsPath, ScriptsPath, LogsPath, ConfigPath,
                AssetsPath, HatsPath, TShirtsPath, FacesPath
            };

            foreach (var dir in directories)
            {
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
            }

            string readmePath = Path.Combine(ClientsPath, "README.txt");
            if (!File.Exists(readmePath))
            {
                File.WriteAllText(readmePath, 
                    "Phosphate Directory\n" +
                    "Place your client builds in separate subdirectories here.\n" +
                    "Example: Clients/2010L/RobloxApp_client.exe");
            }

            string assetsReadme = Path.Combine(AssetsPath, "README.txt");
            if (!File.Exists(assetsReadme))
            {
                File.WriteAllText(assetsReadme,
                    "Phosphate Local Catalog Directory\n" +
                    "- Place .rbxm hat models in Assets/Hats/\n" +
                    "- Place .png images in Assets/TShirts/ or Assets/Faces/");
            }
        }

        public static void CleanTemporaryScripts()
        {
            if (!Directory.Exists(ScriptsPath)) return;

            foreach (var file in Directory.GetFiles(ScriptsPath))
            {
                try
                {
                    File.SetAttributes(file, FileAttributes.Normal);
                    File.Delete(file);
                }
                catch { }
            }
        }
    }
}

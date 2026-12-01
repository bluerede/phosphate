using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ProjectSecurity.Models;
using ProjectSecurity.Security;

namespace ProjectSecurity.Engine
{
    public enum LaunchMode
    {
        Client,
        Server,
        Solo,
        Studio
    }

    public static class LaunchController
    {
        public static List<ClientManifest> DiscoverClients()
        {
            var clients = new List<ClientManifest>();
            if (!Directory.Exists(EnvironmentManager.ClientsPath)) return clients;

            foreach (var dir in Directory.GetDirectories(EnvironmentManager.ClientsPath))
            {
                string folderName = Path.GetFileName(dir);
                string manifestPath = Path.Combine(dir, "clientinfo.json");
                ClientManifest manifest;

                if (File.Exists(manifestPath))
                {
                    string json = File.ReadAllText(manifestPath);
                    manifest = JsonSerializer.Deserialize<ClientManifest>(json) ?? new ClientManifest();
                }
                else
                {
                    manifest = new ClientManifest
                    {
                        Name = folderName,
                        ClientExecutable = "RobloxApp_client.exe",
                        ServerExecutable = "RobloxApp_server.exe",
                        SoloExecutable = "RobloxApp_solo.exe",
                        StudioExecutable = "RobloxApp_studio.exe",
                        LaunchArguments = "-script \"{inline_script}\"",
                        EnableLuaSandbox = true
                    };
                    string defaultJson = JsonSerializer.Serialize(manifest, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(manifestPath, defaultJson);
                }

                manifest.FolderPath = dir;
                string exePath = Path.Combine(dir, manifest.ClientExecutable);

                if (File.Exists(exePath))
                {
                    string actualHash = IntegrityScanner.CalculateSHA256(exePath);
                    manifest.IsVerified = !string.IsNullOrEmpty(manifest.ExpectedClientSha256) &&
                                          actualHash.Equals(manifest.ExpectedClientSha256, StringComparison.OrdinalIgnoreCase);
                    clients.Add(manifest);
                }
            }

            return clients;
        }

        private static List<string> GetSandboxCommands()
        {
            return new List<string>
            {
                "os = nil",
                "io = nil",
                "loadstring = nil",
                "loadfile = nil",
                "getfenv = nil",
                "setfenv = nil",
                "debug = nil",
                "print('[Phosphate] Lua Sandbox Protection Active.')"
            };
        }

        private static string BuildCharacterAppearanceScript(UserSettings userSettings)
        {
            int assetPort = LocalAssetServer.Port;
            var charSetup = new StringBuilder();
            charSetup.Append("plr.CharacterAdded:connect(function(char) ");
            charSetup.Append("wait(0.3); ");
            charSetup.Append("local bc = char:FindFirstChild('Body Colors') or Instance.new('BodyColors', char); ");
            charSetup.Append($"bc.HeadColor = BrickColor.new({userSettings.HeadColorId}); ");
            charSetup.Append($"bc.TorsoColor = BrickColor.new({userSettings.TorsoColorId}); ");
            charSetup.Append($"bc.LeftArmColor = BrickColor.new({userSettings.LeftArmColorId}); ");
            charSetup.Append($"bc.RightArmColor = BrickColor.new({userSettings.RightArmColorId}); ");
            charSetup.Append($"bc.LeftLegColor = BrickColor.new({userSettings.LeftLegColorId}); ");
            charSetup.Append($"bc.RightLegColor = BrickColor.new({userSettings.RightLegColorId}); ");

            if (!string.IsNullOrEmpty(userSettings.SelectedHat) && userSettings.SelectedHat != "None")
            {
                string safeHat = Uri.EscapeDataString(userSettings.SelectedHat);
                charSetup.Append($"pcall(function() local o = game:GetObjects('http://127.0.0.1:{assetPort}/asset?type=Hats&file={safeHat}'); if o and o then o.Parent = char end end); ");
            }

            if (!string.IsNullOrEmpty(userSettings.SelectedTShirt) && userSettings.SelectedTShirt != "None")
            {
                string safeShirt = Uri.EscapeDataString(userSettings.SelectedTShirt);
                charSetup.Append($"pcall(function() local sg = char:FindFirstChild('Shirt Graphic') or Instance.new('ShirtGraphic', char); sg.Graphic = 'http://127.0.0.1:{assetPort}/asset?type=TShirts&file={safeShirt}' end); ");
            }

            if (!string.IsNullOrEmpty(userSettings.SelectedFace) && userSettings.SelectedFace != "Default")
            {
                string safeFace = Uri.EscapeDataString(userSettings.SelectedFace);
                charSetup.Append($"pcall(function() local h = char:FindFirstChild('Head'); if h and h:FindFirstChild('face') then h.face.Texture = 'http://127.0.0.1:{assetPort}/asset?type=Faces&file={safeFace}' end end); ");
            }

            charSetup.Append("end)");
            return charSetup.ToString();
        }

        public static async Task<(bool Success, string LogMessage)> LaunchAsync(
            ClientManifest client,
            UserSettings userSettings,
            string ip,
            int port,
            LaunchMode mode,
            string? mapPath = null)
        {
            string targetExe = mode switch
            {
                LaunchMode.Server => client.ServerExecutable,
                LaunchMode.Solo => client.SoloExecutable,
                LaunchMode.Studio => client.StudioExecutable,
                _ => client.ClientExecutable
            };

            string exePath = Path.Combine(client.FolderPath, targetExe);
            if (!File.Exists(exePath))
                return (false, $"ERROR: {targetExe} not found in client directory.");

            if (mode == LaunchMode.Server || mode == LaunchMode.Solo)
            {
                if (string.IsNullOrEmpty(mapPath) || !File.Exists(mapPath))
                    return (false, $"ERROR: Select a valid .rbxl map before starting {mode} mode.");

                var scanResult = IntegrityScanner.ScanMapFile(mapPath);
                if (!scanResult.IsSafe)
                    return (false, $"SECURITY BLOCK: {scanResult.Message}");
            }
            else if (mode == LaunchMode.Studio && !string.IsNullOrEmpty(mapPath) && File.Exists(mapPath))
            {
                var scanResult = IntegrityScanner.ScanMapFile(mapPath);
                if (!scanResult.IsSafe)
                    return (false, $"SECURITY BLOCK (Studio): {scanResult.Message}");
            }

            if (mode == LaunchMode.Studio)
            {
                string studioArgs = (!string.IsNullOrEmpty(mapPath) && File.Exists(mapPath))
                    ? $"\"{mapPath}\""
                    : "";

                var studioStart = new ProcessStartInfo
                {
                    FileName = exePath,
                    Arguments = studioArgs,
                    WorkingDirectory = client.FolderPath,
                    UseShellExecute = false
                };

                try
                {
                    Process.Start(studioStart);
                    return (true, $"SUCCESS: {client.Name} Studio ({targetExe}) launched.");
                }
                catch (Exception ex)
                {
                    return (false, $"STUDIO LAUNCH ERROR: {ex.Message}");
                }
            }

            var luaCommands = new List<string>();
            if (client.EnableLuaSandbox)
            {
                luaCommands.AddRange(GetSandboxCommands());
            }

            string safeName = userSettings.PlayerName.Replace("'", "").Replace("\"", "");

            if (mode == LaunchMode.Server)
            {
                string safeMapPath = mapPath!.Replace("\\", "/");
                luaCommands.Add($"game:Load('{safeMapPath}')");
                luaCommands.Add("local ns = game:GetService('NetworkServer')");
                luaCommands.Add($"ns:Start({port})");
                luaCommands.Add("game.Players.PlayerAdded:connect(function(p) p:LoadCharacter() p.CharacterAdded:connect(function(c) local h = c:WaitForChild('Humanoid') if h then h.Died:connect(function() wait(4) p:LoadCharacter() end) end end) end)");
                luaCommands.Add($"print('[Phosphate] Secure Server Started on Port: {port}')");
                luaCommands.Add("dofile = nil");
            }
            else if (mode == LaunchMode.Solo)
            {
                string safeMapPath = mapPath!.Replace("\\", "/");
                luaCommands.Add($"game:Load('{safeMapPath}')");
                luaCommands.Add("local plr = game.Players:CreateLocalPlayer(0)");
                luaCommands.Add($"plr.Name = '{safeName}'");
                luaCommands.Add(BuildCharacterAppearanceScript(userSettings));
                luaCommands.Add("plr:LoadCharacter()");
                luaCommands.Add("plr.CharacterAdded:connect(function(c) local h = c:WaitForChild('Humanoid') if h then h.Died:connect(function() wait(4) plr:LoadCharacter() end) end end)");
                luaCommands.Add("game:GetService('RunService'):Run()");
                luaCommands.Add("print('[Phosphate] Play Solo Started.')");
                luaCommands.Add("dofile = nil");
            }
            else
            {
                luaCommands.Add("local nc = game:GetService('NetworkClient')");
                luaCommands.Add("local plr = game.Players:CreateLocalPlayer(0)");
                luaCommands.Add($"plr.Name = '{safeName}'");

luaCommands.Add($"nc:Connect('{ip}', {port}, 0)");
luaCommands.Add(BuildCharacterAppearanceScript(userSettings));
luaCommands.Add("dofile = nil");
}
string scriptFileName = $"PS_{mode.ToString().ToLowerInvariant()}.lua";
string scriptFullPath = Path.Combine(EnvironmentManager.ScriptsPath, scriptFileName);
if (File.Exists(scriptFullPath))
{
File.SetAttributes(scriptFullPath, FileAttributes.Normal);
}
File.WriteAllText(scriptFullPath, string.Join(Environment.NewLine, luaCommands), Encoding.UTF8);
File.SetAttributes(scriptFullPath, FileAttributes.ReadOnly);
string joined = string.Join("; ", luaCommands);
string inlineScript = joined.Replace((char)34, (char)39);
string args = "-script " + (char)34 + inlineScript + (char)34;

var startInfo = new ProcessStartInfo
{
FileName = exePath,
Arguments = args,
WorkingDirectory = client.FolderPath,
UseShellExecute = false,
Verb = ""
};
try
{
using var process = Process.Start(startInfo);
if (process == null)
return (false, "ERROR: Failed to spawn client process.");
_ = Task.Run(async () =>
{
await process.WaitForExitAsync();
EnvironmentManager.CleanTemporaryScripts();
});
return (true, $"SUCCESS: {client.Name} ({targetExe}) launched in {mode} sandboxed mode.");
}
catch (Exception ex)
{
return (false, $"LAUNCH ERROR: {ex.Message}");
}
}
}
}
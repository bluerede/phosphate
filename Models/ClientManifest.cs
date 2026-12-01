namespace ProjectSecurity.Models
{
    public class ClientManifest
    {
        public string Name { get; set; } = "Unknown Build";
        public string ClientExecutable { get; set; } = "RobloxApp_client.exe";
        public string ServerExecutable { get; set; } = "RobloxApp_server.exe";
        public string SoloExecutable { get; set; } = "RobloxApp_solo.exe";
        public string StudioExecutable { get; set; } = "RobloxApp_studio.exe";
        public string LaunchArguments { get; set; } = "-script \"{inline_script}\"";
        public string ExpectedClientSha256 { get; set; } = string.Empty;
        public string ExpectedServerSha256 { get; set; } = string.Empty;
        public bool EnableLuaSandbox { get; set; } = true;
        
        public string FolderPath { get; set; } = string.Empty;
        public bool IsVerified { get; set; } = false;
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ProjectSecurity.Engine;
using ProjectSecurity.Models;
using ProjectSecurity.Security;

namespace ProjectSecurity
{
    public partial class Form1 : Form
    {
        private List<ClientManifest> _clients = new List<ClientManifest>();
        private UserSettings _currentSettings = new UserSettings();

        private ComboBox cmbClients = null!;
        private Label lblHashStatus = null!;
        private TextBox txtPlayerName = null!;
        private TextBox txtIp = null!;
        private TextBox txtPort = null!;
        private ComboBox cmbSafeIps = null!;
        private ComboBox cmbMaps = null!;
        private RichTextBox rtbSecurityLog = null!;

        private ComboBox cmbHeadColor = null!;
        private ComboBox cmbTorsoColor = null!;
        private ComboBox cmbArmsColor = null!;
        private ComboBox cmbLegsColor = null!;

        private ComboBox cmbHats = null!;
        private ComboBox cmbTShirts = null!;
        private ComboBox cmbFaces = null!;

        private readonly Dictionary<string, (int Id, Color UiColor)> _brickColors = new()
        {
            { "Bright Yellow (24)", (24, Color.FromArgb(245, 205, 48)) },
            { "Bright Blue (23)", (23, Color.FromArgb(13, 105, 172)) },
            { "Bright Red (21)", (21, Color.FromArgb(196, 40, 28)) },
            { "Br. Yellowish Green (119)", (119, Color.FromArgb(164, 189, 71)) },
            { "Dark Green (28)", (28, Color.FromArgb(40, 127, 71)) },
            { "White (1)", (1, Color.FromArgb(242, 243, 243)) },
            { "Medium Stone Grey (194)", (194, Color.FromArgb(163, 162, 165)) },
            { "Dark Stone Grey (199)", (199, Color.FromArgb(99, 95, 98)) },
            { "Black (26)", (26, Color.FromArgb(27, 42, 53)) },
            { "Light Orange (125)", (125, Color.FromArgb(234, 184, 146)) }
        };

        public Form1()
        {
            EnvironmentManager.InitializeEnvironment();
            LocalAssetServer.Start();
            InitializeComponent();
            BuildModernSecurityUI();
            LoadInitialData();
            this.FormClosing += (s, e) => LocalAssetServer.Stop();
        }

        private void BuildModernSecurityUI()
        {
            this.Text = "Phosphate";
            this.Size = new Size(760, 700);
            this.BackColor = Color.FromArgb(24, 26, 31);
            this.ForeColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            Font titleFont = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            Font normalFont = new Font("Segoe UI", 9.5f);

            Label lblHeader = new Label
            {
                Text = "Phosphate",
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(88, 166, 255),
                Location = new Point(20, 15),
                AutoSize = true
            };
            this.Controls.Add(lblHeader);

            Label lblClient = new Label { Text = "Client Build:", Location = new Point(20, 55), AutoSize = true, Font = normalFont };
            cmbClients = new ComboBox
            {
                Location = new Point(20, 77),
                Width = 330,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(36, 40, 48),
                ForeColor = Color.White,
                Font = normalFont
            };
            cmbClients.SelectedIndexChanged += (s, e) => UpdateClientSecurityStatus();

            lblHashStatus = new Label
            {
                Text = "Status: Waiting for client...",
                Location = new Point(20, 107),
                Width = 330,
                Height = 32,
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 8.5f)
            };

            Label lblMap = new Label { Text = "Select Map (Host / Solo / Studio):", Location = new Point(20, 145), AutoSize = true, Font = normalFont };
            cmbMaps = new ComboBox
            {
                Location = new Point(20, 167),
                Width = 240,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(36, 40, 48),
                ForeColor = Color.White,
                Font = normalFont
            };

            Button btnScanMap = new Button
            {
                Text = "Scan Map",
                Location = new Point(268, 166),
                Width = 82,
                Height = 26,
                BackColor = Color.FromArgb(45, 52, 64),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnScanMap.Click += (s, e) => ScanSelectedMap();

            Label lblName = new Label { Text = "Player Name:", Location = new Point(390, 55), AutoSize = true, Font = normalFont };
            txtPlayerName = new TextBox
            {
                Text = "Player",
                Location = new Point(390, 77),
                Width = 330,
                BackColor = Color.FromArgb(36, 40, 48),
                ForeColor = Color.White,
                Font = normalFont
            };

            Label lblSafeIps = new Label { Text = "Detected Safe Networks (VPN / LAN):", Location = new Point(390, 110), AutoSize = true, Font = normalFont };
            cmbSafeIps = new ComboBox
            {
                Location = new Point(390, 132),
                Width = 330,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(36, 40, 48),
                ForeColor = Color.LightGreen,
                Font = normalFont
            };
            cmbSafeIps.SelectedIndexChanged += (s, e) =>
            {
                if (cmbSafeIps.SelectedItem != null)
                {
                    string selected = cmbSafeIps.SelectedItem.ToString()!;
                    int spaceIndex = selected.IndexOf(' ');
                    txtIp.Text = spaceIndex > 0 ? selected.Substring(0, spaceIndex) : selected;
                }
            };

            Label lblIp = new Label { Text = "Target IP Address:", Location = new Point(390, 165), AutoSize = true, Font = normalFont };
            txtIp = new TextBox
            {
                Text = "127.0.0.1",
                Location = new Point(390, 187),
                Width = 220,
                BackColor = Color.FromArgb(36, 40, 48),
                ForeColor = Color.White,
                Font = normalFont
            };

            Label lblPort = new Label { Text = "Port:", Location = new Point(620, 165), AutoSize = true, Font = normalFont };
            txtPort = new TextBox
            {
                Text = "53640",
                Location = new Point(620, 187),
                Width = 100,
                BackColor = Color.FromArgb(36, 40, 48),
                ForeColor = Color.White,
                Font = normalFont
            };

            Label lblAvatarTitle = new Label
            {
                Text = "Avatar Customization (Classic BrickColor):",
                Location = new Point(20, 215),
                AutoSize = true,
                Font = titleFont,
                ForeColor = Color.FromArgb(165, 214, 255)
            };

            cmbHeadColor = CreateComboBoxWithLabel(20, 240, 166, "Head", _brickColors.Keys);
            cmbTorsoColor = CreateComboBoxWithLabel(198, 240, 166, "Torso", _brickColors.Keys);
            cmbArmsColor = CreateComboBoxWithLabel(376, 240, 166, "Arms", _brickColors.Keys);
            cmbLegsColor = CreateComboBoxWithLabel(554, 240, 166, "Legs", _brickColors.Keys);

            Label lblCatalogTitle = new Label
            {
                Text = "Local Catalog (Assets/ Directory):",
                Location = new Point(20, 290),
                AutoSize = true,
                Font = titleFont,
                ForeColor = Color.FromArgb(165, 214, 255)
            };

            cmbHats = CreateComboBoxWithLabel(20, 315, 224, "Hat (.rbxm)", Array.Empty<string>());
            cmbTShirts = CreateComboBoxWithLabel(258, 315, 224, "T-Shirt (.png)", Array.Empty<string>());
            cmbFaces = CreateComboBoxWithLabel(496, 315, 224, "Face (.png)", Array.Empty<string>());

            Button btnRefresh = new Button
            {
                Text = "Refresh",
                Location = new Point(20, 370),
                Width = 105,
                Height = 38,
                BackColor = Color.FromArgb(48, 54, 61),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = normalFont
            };
            btnRefresh.Click += (s, e) => LoadInitialData();

            Button btnStudio = new Button
            {
                Text = "Open Studio",
                Location = new Point(135, 370),
                Width = 125,
                Height = 38,
                BackColor = Color.FromArgb(110, 64, 201),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = titleFont
            };
            btnStudio.Click += async (s, e) => await StartGameAsync(LaunchMode.Studio);

            Button btnSolo = new Button
            {
                Text = "Play Solo",
                Location = new Point(270, 370),
                Width = 135,
                Height = 38,
                BackColor = Color.FromArgb(180, 115, 25),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = titleFont
            };
            btnSolo.Click += async (s, e) => await StartGameAsync(LaunchMode.Solo);

            Button btnJoin = new Button
            {

Text = "Join Game",
Location = new Point(415, 370),
Width = 148,
Height = 38,
BackColor = Color.FromArgb(35, 134, 54),
ForeColor = Color.White,
FlatStyle = FlatStyle.Flat,
Font = titleFont
};
btnJoin.Click += async (s, e) => await StartGameAsync(LaunchMode.Client);
Button btnHost = new Button
{
Text = "Host Server",
Location = new Point(572, 370),
Width = 148,
Height = 38,
BackColor = Color.FromArgb(31, 111, 235),
ForeColor = Color.White,
FlatStyle = FlatStyle.Flat,
Font = titleFont
};
btnHost.Click += async (s, e) => await StartGameAsync(LaunchMode.Server);
Label lblConsole = new Label { Text = "Security & Audit Log:", Location = new Point(20, 422), AutoSize = true, Font = titleFont };
rtbSecurityLog = new RichTextBox
{
Location = new Point(20, 445),
Width = 700,
Height = 195,
BackColor = Color.FromArgb(13, 17, 23),
ForeColor = Color.FromArgb(126, 231, 135),
Font = new Font("Consolas", 9.5f),
ReadOnly = true,
BorderStyle = BorderStyle.FixedSingle
};
this.Controls.AddRange(new Control[]
{
lblClient, cmbClients, lblHashStatus, lblMap, cmbMaps, btnScanMap,
lblName, txtPlayerName, lblSafeIps, cmbSafeIps, lblIp, txtIp, lblPort, txtPort,
lblAvatarTitle, cmbHeadColor, cmbTorsoColor, cmbArmsColor, cmbLegsColor,
lblCatalogTitle, cmbHats, cmbTShirts, cmbFaces,
btnRefresh, btnStudio, btnSolo, btnJoin, btnHost, lblConsole, rtbSecurityLog
});
}
private ComboBox CreateComboBoxWithLabel(int x, int y, int width, string labelText, IEnumerable items)
{
Label lbl = new Label
{
Text = labelText + ":",
Location = new Point(x, y),
AutoSize = true,
Font = new Font("Segoe UI", 8.5f),
ForeColor = Color.LightGray
};
this.Controls.Add(lbl);
var cmb = new ComboBox
{
Location = new Point(x, y + 18),
Width = width,
DropDownStyle = ComboBoxStyle.DropDownList,
BackColor = Color.FromArgb(36, 40, 48),
ForeColor = Color.White,
Font = new Font("Segoe UI", 8.5f)
};
foreach (var item in items)
{
cmb.Items.Add(item);
}
return cmb;
}
private void PopulateAssetComboBox(ComboBox cmb, string folderPath, string extension, string defaultOption, string savedSelection)
{
cmb.Items.Clear();
cmb.Items.Add(defaultOption);
if (Directory.Exists(folderPath))
{
foreach (var file in Directory.GetFiles(folderPath, $"*{extension}"))
{
cmb.Items.Add(Path.GetFileName(file));
}
}
int idx = cmb.Items.IndexOf(savedSelection);
cmb.SelectedIndex = idx >= 0 ? idx : 0;
}
private void SelectComboByColorId(ComboBox cmb, int colorId)
{
int idx = 0;
foreach (var kvp in _brickColors)
{
if (kvp.Value.Id == colorId)
{
cmb.SelectedIndex = idx;
return;
}
idx++;
}
if (cmb.Items.Count > 0) cmb.SelectedIndex = 0;
}
private int GetSelectedColorId(ComboBox cmb)
{
if (cmb.SelectedItem != null && _brickColors.TryGetValue(cmb.SelectedItem.ToString()!, out var val))
{
return val.Id;
}
return 24;
}
private void LogSecurity(string level, string message, Color? color = null)
{
AuditLogger.WriteLog(level, message);
rtbSecurityLog.SelectionStart = rtbSecurityLog.TextLength;
rtbSecurityLog.SelectionLength = 0;
rtbSecurityLog.SelectionColor = color ?? Color.FromArgb(126, 231, 135);
rtbSecurityLog.AppendText($"[{DateTime.Now:HH:mm:ss}] [{level}] {message}\n");
rtbSecurityLog.ScrollToCaret();
}
private void LoadInitialData()
{
rtbSecurityLog.Clear();
_currentSettings = ConfigManager.LoadSettings();
txtPlayerName.Text = _currentSettings.PlayerName;
txtIp.Text = _currentSettings.LastIp;
txtPort.Text = _currentSettings.LastPort;
SelectComboByColorId(cmbHeadColor, _currentSettings.HeadColorId);
SelectComboByColorId(cmbTorsoColor, _currentSettings.TorsoColorId);
SelectComboByColorId(cmbArmsColor, _currentSettings.LeftArmColorId);
SelectComboByColorId(cmbLegsColor, _currentSettings.LeftLegColorId);
PopulateAssetComboBox(cmbHats, EnvironmentManager.HatsPath, ".rbxm", "None", _currentSettings.SelectedHat);
PopulateAssetComboBox(cmbTShirts, EnvironmentManager.TShirtsPath, ".png", "None", _currentSettings.SelectedTShirt);
PopulateAssetComboBox(cmbFaces, EnvironmentManager.FacesPath, ".png", "Default", _currentSettings.SelectedFace);
LogSecurity("INIT", "Phosphate initialized. Environment directories verified.");
if (LocalAssetServer.IsRunning)
{
LogSecurity("NET", $"Local Asset Bridge active on http://127.0.0.1:{LocalAssetServer.Port}/", Color.Cyan);
}
_clients = LaunchController.DiscoverClients();
cmbClients.Items.Clear();
foreach (var c in _clients)
{
cmbClients.Items.Add(c.Name);
}
if (cmbClients.Items.Count > 0)
{
cmbClients.SelectedIndex = 0;
LogSecurity("INFO", $"{_clients.Count}  client(s) detected.");
}
else
{
lblHashStatus.Text = "[WARN] No clients found in Clients/ directory.";
lblHashStatus.ForeColor = Color.Orange;
LogSecurity("WARN", "Clients/ folder is empty. Add your build (e.g., Clients/2010L/RobloxApp_client.exe).", Color.Orange);
}
cmbMaps.Items.Clear();
if (Directory.Exists(EnvironmentManager.MapsPath))
{
var maps = Directory.GetFiles(EnvironmentManager.MapsPath, "*.rbxl");
foreach (var m in maps)
{
cmbMaps.Items.Add(Path.GetFileName(m));
}
if (cmbMaps.Items.Count > 0) cmbMaps.SelectedIndex = 0;
}
cmbSafeIps.Items.Clear();
foreach (var ip in NetworkGuard.GetSafeLocalAndVlanIps())
{
cmbSafeIps.Items.Add(ip);
}
if (cmbSafeIps.Items.Count > 0) cmbSafeIps.SelectedIndex = 0;
}
private void UpdateClientSecurityStatus()
{
if (cmbClients.SelectedIndex < 0 || cmbClients.SelectedIndex >= _clients.Count) return;
var client = _clients[cmbClients.SelectedIndex];
string exePath = Path.Combine(client.FolderPath, client.ClientExecutable);
string hash = IntegrityScanner.CalculateSHA256(exePath);
if (client.IsVerified)
{
lblHashStatus.Text = "[VERIFIED] SHA-256 signature matched.";
lblHashStatus.ForeColor = Color.LightGreen;
LogSecurity("PASS", $"Client '{client.Name}' passed SHA-256 verification.", Color.LightGreen);
}
else
{
lblHashStatus.Text = "[UNVERIFIED] Hash in clientinfo.json is empty or mismatched.";
lblHashStatus.ForeColor = Color.Gold;
LogSecurity("HASH", $"'{client.Name}' SHA-256: {hash}", Color.Gold);
}
}
private void ScanSelectedMap()
{
if (cmbMaps.SelectedItem == null)
{
LogSecurity("WARN", "No map selected. Add .rbxl files to the Maps/ directory.", Color.Orange);
return;
}
string mapPath = Path.Combine(EnvironmentManager.MapsPath, cmbMaps.SelectedItem.ToString()!);
LogSecurity("SCAN", $"Deep scanning map (XML/Binary): {cmbMaps.SelectedItem}...", Color.Cyan);
var result = IntegrityScanner.ScanMapFile(mapPath);
LogSecurity(result.IsSafe ? "PASS" : "BLOCK", result.Message, result.IsSafe ? Color.LightGreen : Color.Red);
}
private async System.Threading.Tasks.Task StartGameAsync(LaunchMode mode)
{
if (cmbClients.SelectedIndex < 0)
{
LogSecurity("ERR", "No client selected to launch.", Color.Red);
return;
}
if (!int.TryParse(txtPort.Text, out int port))
{
LogSecurity("ERR", "Invalid port number.", Color.Red);
return;
}
if (mode == LaunchMode.Client && !NetworkGuard.IsPrivateOrVlanIp(txtIp.Text))
{
string warningMsg = "The entered IP is not a local network (LAN) or known VPN address.\n" +
"Connecting to a public WAN IP will expose your real IP address.\n\n" +
"Do you still want to proceed?";
var confirm = MessageBox.Show(
warningMsg,
"Network Privacy Warning",
MessageBoxButtons.YesNo,
MessageBoxIcon.Warning);
if (confirm == DialogResult.No)
{
LogSecurity("ABORT", "Connection aborted by user for privacy protection.", Color.Orange);
return;
}
}
var selectedClient = _clients[cmbClients.SelectedIndex];
string? mapPath = cmbMaps.SelectedItem != null
? Path.Combine(EnvironmentManager.MapsPath, cmbMaps.SelectedItem.ToString()!)
: null;
int armsColor = GetSelectedColorId(cmbArmsColor);
int legsColor = GetSelectedColorId(cmbLegsColor);
_currentSettings = new UserSettings
{
PlayerName = txtPlayerName.Text,
LastIp = txtIp.Text,
LastPort = txtPort.Text,
LastClient = selectedClient.Name,
HeadColorId = GetSelectedColorId(cmbHeadColor),
TorsoColorId = GetSelectedColorId(cmbTorsoColor),
LeftArmColorId = armsColor,
RightArmColorId = armsColor,
LeftLegColorId = legsColor,
RightLegColorId = legsColor,
SelectedHat = cmbHats.SelectedItem?.ToString() ?? "None",
SelectedTShirt = cmbTShirts.SelectedItem?.ToString() ?? "None",
SelectedFace = cmbFaces.SelectedItem?.ToString() ?? "Default"
};
ConfigManager.SaveSettings(_currentSettings);
LogSecurity("EXEC", $"Initiating secure launch sequence ({mode})...");
var launchResult = await LaunchController.LaunchAsync(
selectedClient, _currentSettings, txtIp.Text, port, mode, mapPath);
Color logColor = launchResult.Success ? Color.LightGreen : Color.Red;
LogSecurity(launchResult.Success ? "OK" : "ERR", launchResult.LogMessage, logColor);
}
}
}
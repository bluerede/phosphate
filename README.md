1. Overview
Phosphate is an open, security-hardened launcher designed to run
legacy block-building clients safely without modifying binaries
or distributing proprietary assets.

2. Quick Start Guide
Step 1: Add a Client 
  - Run Phosphate.exe once to automatically generate the required folders.
  - Create a subfolder inside the 'Clients/' directory (e.g., Clients/2010L/).
  - Place your client executable(s) inside that subfolder.
  - Click 'Refresh' in Phosphate. A 'clientinfo.json' manifest will be created.

Step 2: Configure Single-Executable Builds (Optional)
  - By default, Phosphate expects separate executables:
    RobloxApp_client.exe, RobloxApp_server.exe, RobloxApp_solo.exe, RobloxApp_studio.exe
  - If your build uses a single executable (e.g., RobloxApp.exe), open
    'clientinfo.json' and set all four executable fields to "RobloxApp.exe".

Step 3: Verify Client Integrity (SHA-256 Pinning)
  - When a client is detected, its SHA-256 hash is printed in the Security Log
    and saved under 'Logs/audit_YYYY-MM-DD.log'.
  - Paste that hash into "ExpectedClientSha256" inside 'clientinfo.json' to lock
    the verification status to [VERIFIED].

Step 4: Add Maps & Local Catalog Items
  - Maps: Place .rbxl files into the 'Maps/' directory. Always use 'Scan Map'
    or host directly to scan for malicious Lua payloads (XML & Binary).
  - Catalog: Place .rbxm hats in 'Assets/Hats/', .png shirts in 'Assets/TShirts/',
    and .png faces in 'Assets/Faces/'.

3. Launch Modes
  - Open Studio : Opens the selected map in Studio for editing.
  - Play Solo   : Launches a local single-player session with your avatar settings.
  - Join Game   : Connects to a target IP and Port as a client.
  - Host Server : Scans the selected map and starts a sandboxed multiplayer server.


4. System Requirements
  - Windows 10 / 11 (x64)
  - .NET Desktop Runtime 11.0 (if running the framework-dependent build)

5. Disclaimer
Phosphate does not include or distribute any copyrighted game binaries,
maps, or assets. Users are responsible for providing their own legally
obtained client files.
====================================================================

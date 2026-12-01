using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace ProjectSecurity.Security
{
    public static class NetworkGuard
    {
        
        public static List<string> GetSafeLocalAndVlanIps()
        {
            var safeIps = new List<string> { "127.0.0.1 (Localhost)" };

            foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (ni.OperationalStatus != OperationalStatus.Up) continue;
                if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;

                var ipProps = ni.GetIPProperties();
                foreach (var ip in ipProps.UnicastAddresses)
                {
                    if (ip.Address.AddressFamily == AddressFamily.InterNetwork)
                    {
                        string ipStr = ip.Address.ToString();
                        string adapterName = ni.Name;
                        safeIps.Add($"{ipStr} ({adapterName})");
                    }
                }
            }

            return safeIps;
        }

        public static bool IsPrivateOrVlanIp(string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(ipAddress)) return false;
            if (ipAddress.Equals("localhost", StringComparison.OrdinalIgnoreCase)) return true;

            if (!IPAddress.TryParse(ipAddress, out var ip)) return false;

            byte[] bytes = ip.GetAddressBytes();
            if (bytes.Length != 4) return false;

            // 127.x.x.x (Loopback)
            if (bytes[0] == 127) return true;
            // 10.x.x.x (Private / ZeroTier)
            if (bytes[0] == 10) return true;
            // 172.16.x.x - 172.31.x.x (Private / ZeroTier)
            if (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31) return true;
            // 192.168.x.x (LAN / ZeroTier)
            if (bytes[0] == 192 && bytes[1] == 168) return true;
            // 26.x.x.x (Radmin VPN) & 25.x.x.x (Hamachi)
            if (bytes[0] == 26 || bytes[0] == 25) return true;

            return false; // Genel internet (WAN) IP'si!
        }
    }
}

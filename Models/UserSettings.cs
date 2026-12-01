namespace ProjectSecurity.Models
{
    public class UserSettings
    {
        public string PlayerName { get; set; } = "Player";
        public string LastIp { get; set; } = "127.0.0.1";
        public string LastPort { get; set; } = "53640";
        public string LastClient { get; set; } = string.Empty;

        // Klasik Roblox BrickColor ID'leri (Varsayilan: Noob renkleri)
        public int HeadColorId { get; set; } = 24;      // Bright yellow
        public int TorsoColorId { get; set; } = 23;     // Bright blue
        public int LeftArmColorId { get; set; } = 24;   // Bright yellow
        public int RightArmColorId { get; set; } = 24;  // Bright yellow
        public int LeftLegColorId { get; set; } = 119;  // Br. yellowish green
        public int RightLegColorId { get; set; } = 119; // Br. yellowish green
         
        public string SelectedHat { get; set; } = "None";
        public string SelectedTShirt { get; set; } = "None";
        public string SelectedFace { get; set; } = "Default";
  }
}


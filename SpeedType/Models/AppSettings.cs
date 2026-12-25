using System.Drawing;

namespace SpeedType.Models
{
    public class AppSettings
    {
        public Color BackgroundColor { get; set; }
        public string FontName { get; set; }
        public float FontSize { get; set; }
        public bool EnableNotifications { get; set; }
        public bool EnableSoundBeep { get; set; }
        public string RememberedUsername { get; set; }
        public string DefaultCategory { get; set; }

        public AppSettings()
        {
            BackgroundColor = Color.FromArgb(244, 247, 252);
            FontName = "Segoe UI";
            FontSize = 26f;
            EnableNotifications = true;
            EnableSoundBeep = true;
            RememberedUsername = string.Empty;
            DefaultCategory = "Karışık";
        }

        public Font GetWordFont(float? overrideSize = null)
        {
            float size = overrideSize ?? FontSize;
            try
            {
                return new Font(FontName, size, FontStyle.Bold);
            }
            catch
            {
                return new Font("Segoe UI", size, FontStyle.Bold);
            }
        }
    }
}

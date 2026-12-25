using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace SpeedType.Data
{
    public static class AvatarHelper
    {
        public static Color GetColorFromName(string colorName)
        {
            switch (colorName)
            {
                case "Yeşil":
                    return Color.FromArgb(46, 160, 67);
                case "Mor":
                    return Color.FromArgb(130, 80, 223);
                case "Turuncu":
                    return Color.FromArgb(230, 126, 34);
                case "Kırmızı":
                    return Color.FromArgb(214, 48, 49);
                default:
                    return Color.FromArgb(37, 99, 235);
            }
        }

        public static Bitmap CreateAvatarBitmap(string displayName, string colorName, int size = 96)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                Color baseColor = GetColorFromName(colorName);
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    new Rectangle(0, 0, size, size),
                    baseColor,
                    ControlPaintLight(baseColor, 0.25f),
                    LinearGradientMode.ForwardDiagonal))
                {
                    g.FillEllipse(brush, 2, 2, size - 4, size - 4);
                }

                string initials = GetInitials(displayName);
                float fontSize = Math.Max(14f, size * 0.34f);
                using (Font font = new Font("Segoe UI", fontSize, FontStyle.Bold))
                using (StringFormat sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                })
                {
                    g.DrawString(initials, font, Brushes.White, new RectangleF(0, 0, size, size), sf);
                }
            }
            return bmp;
        }

        public static Bitmap CreateLogoBitmap(int width = 84, int height = 84)
        {
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                Rectangle rect = new Rectangle(4, 4, width - 8, height - 8);
                using (GraphicsPath path = CreateRoundedRect(rect, 18))
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    rect,
                    Color.FromArgb(37, 99, 235),
                    Color.FromArgb(14, 165, 233),
                    LinearGradientMode.ForwardDiagonal))
                {
                    g.FillPath(brush, path);
                }

                using (Font font = new Font("Segoe UI", width * 0.30f, FontStyle.Bold))
                using (StringFormat sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                })
                {
                    g.DrawString("ST", font, Brushes.White, new RectangleF(0, 2, width, height - 4), sf);
                }
            }
            return bmp;
        }

        public static Bitmap CreateStatusBitmap(string status, int size = 56)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                Color bg;
                string symbol;
                switch (status)
                {
                    case "correct":
                        bg = Color.FromArgb(34, 197, 94);
                        symbol = "✓";
                        break;
                    case "wrong":
                        bg = Color.FromArgb(239, 68, 68);
                        symbol = "✕";
                        break;
                    case "win":
                        bg = Color.FromArgb(234, 179, 8);
                        symbol = "★";
                        break;
                    default:
                        bg = Color.FromArgb(100, 116, 139);
                        symbol = "⌨";
                        break;
                }

                using (SolidBrush brush = new SolidBrush(bg))
                {
                    g.FillEllipse(brush, 2, 2, size - 4, size - 4);
                }

                using (Font font = new Font("Segoe UI Symbol", size * 0.40f, FontStyle.Bold))
                using (StringFormat sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                })
                {
                    g.DrawString(symbol, font, Brushes.White, new RectangleF(0, 0, size, size), sf);
                }
            }
            return bmp;
        }

        private static string GetInitials(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "ST";
            }

            string[] parts = name.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1)
            {
                return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpper(new System.Globalization.CultureInfo("tr-TR"));
            }

            string first = parts[0].Substring(0, 1);
            string last = parts[parts.Length - 1].Substring(0, 1);
            return (first + last).ToUpper(new System.Globalization.CultureInfo("tr-TR"));
        }

        private static Color ControlPaintLight(Color c, float amount)
        {
            int r = Math.Min(255, (int)(c.R + (255 - c.R) * amount));
            int g = Math.Min(255, (int)(c.G + (255 - c.G) * amount));
            int b = Math.Min(255, (int)(c.B + (255 - c.B) * amount));
            return Color.FromArgb(r, g, b);
        }

        private static GraphicsPath CreateRoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using SpeedType.Models;

namespace SpeedType.Data
{
    public static class FileManager
    {
        public static string DataDirectory => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
        public static string SettingsFilePath => Path.Combine(DataDirectory, "ayarlar.txt");
        public static string LogFilePath => Path.Combine(DataDirectory, "oyun_gecmisi.log");

        public static void EnsureDataDirectory()
        {
            if (!Directory.Exists(DataDirectory))
            {
                Directory.CreateDirectory(DataDirectory);
            }
        }

        public static void SaveSettings(AppSettings settings)
        {
            EnsureDataDirectory();
            List<string> lines = new List<string>
            {
                $"BgR={settings.BackgroundColor.R}",
                $"BgG={settings.BackgroundColor.G}",
                $"BgB={settings.BackgroundColor.B}",
                $"FontName={settings.FontName}",
                $"FontSize={settings.FontSize.ToString(System.Globalization.CultureInfo.InvariantCulture)}",
                $"EnableNotifications={settings.EnableNotifications}",
                $"EnableSoundBeep={settings.EnableSoundBeep}",
                $"RememberedUsername={settings.RememberedUsername ?? string.Empty}",
                $"DefaultCategory={settings.DefaultCategory ?? "Karışık"}"
            };

            File.WriteAllLines(SettingsFilePath, lines, Encoding.UTF8);
        }

        public static AppSettings LoadSettings()
        {
            EnsureDataDirectory();
            AppSettings settings = new AppSettings();

            if (!File.Exists(SettingsFilePath))
            {
                return settings;
            }

            try
            {
                int r = settings.BackgroundColor.R;
                int g = settings.BackgroundColor.G;
                int b = settings.BackgroundColor.B;

                string[] lines = File.ReadAllLines(SettingsFilePath, Encoding.UTF8);
                foreach (string rawLine in lines)
                {
                    if (string.IsNullOrWhiteSpace(rawLine))
                    {
                        continue;
                    }

                    int eqIndex = rawLine.IndexOf('=');
                    if (eqIndex <= 0)
                    {
                        continue;
                    }

                    string key = rawLine.Substring(0, eqIndex).Trim();
                    string value = rawLine.Substring(eqIndex + 1).Trim();

                    switch (key)
                    {
                        case "BgR":
                            int.TryParse(value, out r);
                            break;
                        case "BgG":
                            int.TryParse(value, out g);
                            break;
                        case "BgB":
                            int.TryParse(value, out b);
                            break;
                        case "FontName":
                            if (!string.IsNullOrWhiteSpace(value))
                            {
                                settings.FontName = value;
                            }
                            break;
                        case "FontSize":
                            if (float.TryParse(value, System.Globalization.NumberStyles.Float,
                                System.Globalization.CultureInfo.InvariantCulture, out float parsedSize))
                            {
                                settings.FontSize = Math.Max(14f, Math.Min(48f, parsedSize));
                            }
                            break;
                        case "EnableNotifications":
                            bool.TryParse(value, out bool notify);
                            settings.EnableNotifications = notify;
                            break;
                        case "EnableSoundBeep":
                            bool.TryParse(value, out bool beep);
                            settings.EnableSoundBeep = beep;
                            break;
                        case "RememberedUsername":
                            settings.RememberedUsername = value;
                            break;
                        case "DefaultCategory":
                            if (!string.IsNullOrWhiteSpace(value))
                            {
                                settings.DefaultCategory = value;
                            }
                            break;
                    }
                }

                r = Math.Max(0, Math.Min(255, r));
                g = Math.Max(0, Math.Min(255, g));
                b = Math.Max(0, Math.Min(255, b));
                settings.BackgroundColor = Color.FromArgb(r, g, b);
            }
            catch
            {
                // Bozuk ayar dosyasında varsayılan ayarlarla devam et
            }

            return settings;
        }

        public static void AppendLog(string message)
        {
            EnsureDataDirectory();
            string line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
            using (StreamWriter writer = new StreamWriter(LogFilePath, append: true, Encoding.UTF8))
            {
                writer.WriteLine(line);
            }
        }

        public static void ExportScoresToCsv(string filePath, List<GameScore> scores)
        {
            using (StreamWriter writer = new StreamWriter(filePath, append: false, Encoding.UTF8))
            {
                writer.WriteLine("ID;Kullanıcı;Seviye;Kategori;Doğru;Yanlış;Doğruluk(%);WPM;Puan;Süre(sn);SeviyeGeçildi;Tarih");
                foreach (GameScore s in scores)
                {
                    string passed = s.PassedLevel ? "Evet" : "Hayır";
                    writer.WriteLine(
                        $"{s.Id};{EscapeCsv(s.Username)};{s.Level};{EscapeCsv(s.Category)};" +
                        $"{s.CorrectWords};{s.WrongWords};{s.Accuracy:F1};{s.Wpm:F1};" +
                        $"{s.Score};{s.DurationSeconds};{passed};{s.PlayedAt:yyyy-MM-dd HH:mm:ss}");
                }
            }
        }

        public static void ExportWordsToTxt(string filePath, List<WordItem> words)
        {
            using (StreamWriter writer = new StreamWriter(filePath, append: false, Encoding.UTF8))
            {
                foreach (WordItem item in words)
                {
                    writer.WriteLine($"{item.Text};{item.Level};{item.Category}");
                }
            }
        }

        public static List<WordItem> ImportWordsFromTxt(string filePath, int defaultLevel, string defaultCategory)
        {
            List<WordItem> result = new List<WordItem>();
            using (StreamReader reader = new StreamReader(filePath, Encoding.UTF8))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string trimmed = line.Trim();
                    if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith("#"))
                    {
                        continue;
                    }

                    string[] parts = trimmed.Split(';');
                    string word = parts[0].Trim();
                    if (string.IsNullOrWhiteSpace(word))
                    {
                        continue;
                    }

                    int level = defaultLevel;
                    if (parts.Length >= 2 && int.TryParse(parts[1].Trim(), out int parsedLevel))
                    {
                        level = Math.Max(1, Math.Min(3, parsedLevel));
                    }

                    string category = defaultCategory;
                    if (parts.Length >= 3 && !string.IsNullOrWhiteSpace(parts[2]))
                    {
                        category = parts[2].Trim();
                    }

                    result.Add(new WordItem
                    {
                        Text = word,
                        Level = level,
                        Category = category
                    });
                }
            }

            return result;
        }

        private static string EscapeCsv(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }
            return input.Replace(";", ",").Replace("\r", " ").Replace("\n", " ");
        }
    }
}

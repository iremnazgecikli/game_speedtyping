using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using SpeedType.Data;
using SpeedType.Models;

namespace SpeedType.Forms
{
    public partial class MainMenuForm : Form
    {
        private User _currentUser;
        private AppSettings _settings;
        private bool _isLoading;

        public MainMenuForm(User user, AppSettings settings)
        {
            InitializeComponent();
            _currentUser = user;
            _settings = settings ?? new AppSettings();
        }

        private void MainMenuForm_Load(object sender, EventArgs e)
        {
            _isLoading = true;
            ApplySettingsToUi();
            RefreshUserData();
            BuildLevelTree();
            _isLoading = false;

            if (_settings.EnableNotifications)
            {
                notifyIcon.ShowBalloonTip(
                    2500,
                    "SpeedType'a Hoş Geldin!",
                    $"Merhaba {_currentUser.FullName}, açık seviye: {_currentUser.MaxUnlockedLevel}.",
                    ToolTipIcon.Info);
            }
        }

        private void ApplySettingsToUi()
        {
            BackColor = _settings.BackgroundColor;
            int clampedSize = Math.Max(trkFontSize.Minimum, Math.Min(trkFontSize.Maximum, (int)Math.Round(_settings.FontSize)));
            trkFontSize.Value = clampedSize;
            lblFontPreview.Text = $"Kelime Yazı Boyutu (TrackBar): {clampedSize} pt";
            UpdateSampleFont();

            chkNotify.Checked = _settings.EnableNotifications;
            chkSound.Checked = _settings.EnableSoundBeep;

            switch (_settings.DefaultCategory)
            {
                case "Günlük":
                    rbCatDaily.Checked = true;
                    break;
                case "Bilişim":
                    rbCatTech.Checked = true;
                    break;
                default:
                    rbCatMixed.Checked = true;
                    break;
            }
        }

        private void UpdateSampleFont()
        {
            lblSampleWord.Font = _settings.GetWordFont(trkFontSize.Value);
        }

        private void RefreshUserData()
        {
            User fresh = DatabaseHelper.GetUserById(_currentUser.Id);
            if (fresh != null)
            {
                _currentUser = fresh;
            }

            if (picAvatar.Image != null)
            {
                picAvatar.Image.Dispose();
            }
            picAvatar.Image = AvatarHelper.CreateAvatarBitmap(_currentUser.FullName, _currentUser.AvatarColor, 76);

            lblWelcome.Text = $"Hoş geldin, {_currentUser.FullName}!";
            lblUserInfo.Text =
                $"Kullanıcı: {_currentUser.Username}  |  Deneyim: {_currentUser.SkillLevel}  |  " +
                $"Doğum: {_currentUser.BirthDate:dd.MM.yyyy}  |  Açık Seviye: {_currentUser.MaxUnlockedLevel}/3";

            var summary = DatabaseHelper.GetUserSummary(_currentUser.Id);
            lblStatsSummary.Text =
                $"Toplam Oyun: {summary.TotalGames}\n" +
                $"En Yüksek Puan: {summary.BestScore}\n" +
                $"En Yüksek Hız: {summary.BestWpm:F1} WPM  |  Ort. Doğruluk: %{summary.AvgAccuracy:F1}";

            int previousIndex = cmbLevel.SelectedIndex;
            cmbLevel.Items.Clear();
            foreach (LevelConfig lvl in LevelConfig.GetAllLevels())
            {
                string lockTag = lvl.LevelNumber <= _currentUser.MaxUnlockedLevel ? "[AÇIK]" : "[KİLİTLİ]";
                cmbLevel.Items.Add($"{lockTag} {lvl.Title} ({lvl.DurationSeconds} sn | Hedef: {lvl.RequiredCorrectWords})");
            }

            if (previousIndex >= 0 && previousIndex < cmbLevel.Items.Count)
            {
                cmbLevel.SelectedIndex = previousIndex;
            }
            else
            {
                cmbLevel.SelectedIndex = Math.Min(_currentUser.MaxUnlockedLevel - 1, cmbLevel.Items.Count - 1);
            }
        }

        private void BuildLevelTree()
        {
            tvLevels.Nodes.Clear();

            TreeNode rootLevels = new TreeNode("Seviyeler") { Tag = "Oyunda 2 ana seviye ve 1 bonus seviye bulunur.\nBir seviyeyi geçerek sonrakinin kilidini açabilirsiniz." };
            foreach (LevelConfig lvl in LevelConfig.GetAllLevels())
            {
                string state = lvl.LevelNumber <= _currentUser.MaxUnlockedLevel ? "AÇIK" : "KİLİTLİ";
                TreeNode node = new TreeNode($"Seviye {lvl.LevelNumber} ({state})")
                {
                    Tag = $"{lvl.Title}\n" +
                          $"Süre: {lvl.DurationSeconds} saniye\n" +
                          $"Geçiş Hedefi: En az {lvl.RequiredCorrectWords} doğru kelime\n" +
                          $"Puan Çarpanı: x{lvl.ScoreMultiplier:F1}\n" +
                          $"{lvl.Description}"
                };
                rootLevels.Nodes.Add(node);
            }

            TreeNode rootRules = new TreeNode("Puanlama Kuralları")
            {
                Tag = "Puan Formülü:\n" +
                      "• Doğru Kelime × Seviye Puanı\n" +
                      "• Doğruluk Oranı Bonusu (%)\n" +
                      "• Hız (WPM) Bonusu\n" +
                      "• Hedefe ulaşılırsa +100 Seviye Geçiş Bonusu!"
            };
            rootRules.Nodes.Add(new TreeNode("Süre & Geçiş")
            {
                Tag = "Seviye 1: 20 saniyede en az 5 doğru kelime -> Seviye 2 açılır.\n" +
                      "Seviye 2: 30 saniyede en az 7 doğru kelime -> Seviye 3 (Bonus) açılır.\n" +
                      "Seviye 3: 40 saniyede en az 9 doğru kelime -> Efsanevi skor!"
            });
            rootRules.Nodes.Add(new TreeNode("Kısayollar")
            {
                Tag = "• ENTER veya BOŞLUK: Yazılan kelimeyi kontrol eder.\n" +
                      "• F5: Ana menüden oyunu başlatır.\n" +
                      "• Ctrl + I: İstatistikler ve grafikleri açar."
            });

            tvLevels.Nodes.Add(rootLevels);
            tvLevels.Nodes.Add(rootRules);
            tvLevels.ExpandAll();

            if (rootLevels.Nodes.Count > 0)
            {
                tvLevels.SelectedNode = rootLevels.Nodes[0];
            }
        }

        private void tvLevels_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node?.Tag != null)
            {
                lblLevelDetail.Text = e.Node.Tag.ToString();
            }
        }

        private string GetSelectedCategory()
        {
            if (rbCatDaily.Checked) return "Günlük";
            if (rbCatTech.Checked) return "Bilişim";
            return "Karışık";
        }

        private void CategoryChanged(object sender, EventArgs e)
        {
            if (_isLoading) return;
            _settings.DefaultCategory = GetSelectedCategory();
        }

        private void trkFontSize_Scroll(object sender, EventArgs e)
        {
            _settings.FontSize = trkFontSize.Value;
            lblFontPreview.Text = $"Kelime Yazı Boyutu (TrackBar): {trkFontSize.Value} pt";
            UpdateSampleFont();
        }

        private void PreferenceChanged(object sender, EventArgs e)
        {
            if (_isLoading) return;
            _settings.EnableNotifications = chkNotify.Checked;
            _settings.EnableSoundBeep = chkSound.Checked;
        }

        private void btnStartGame_Click(object sender, EventArgs e)
        {
            int selectedLevelNumber = cmbLevel.SelectedIndex + 1;
            if (selectedLevelNumber < 1) selectedLevelNumber = 1;

            if (selectedLevelNumber > _currentUser.MaxUnlockedLevel)
            {
                MessageBox.Show(
                    $"Seviye {selectedLevelNumber} henüz kilitli!\n" +
                    $"Önce Seviye {selectedLevelNumber - 1} hedefini tamamlayarak kilidi açmalısınız.",
                    "Seviye Kilitli",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            FileManager.SaveSettings(_settings);

            // Formlar arası veri alışverişi: User, seviye, kategori ve ayarlar GameForm'a aktarılır
            using (GameForm gameForm = new GameForm(_currentUser, selectedLevelNumber, GetSelectedCategory(), _settings))
            {
                Hide();
                gameForm.ShowDialog(this);
                Show();
            }

            RefreshUserData();
            BuildLevelTree();
        }

        private void btnStats_Click(object sender, EventArgs e)
        {
            using (StatsForm statsForm = new StatsForm(_currentUser, _settings))
            {
                statsForm.ShowDialog(this);
            }
            RefreshUserData();
        }

        private void btnWords_Click(object sender, EventArgs e)
        {
            using (WordManagerForm wordForm = new WordManagerForm(_settings))
            {
                wordForm.ShowDialog(this);
            }
        }

        private void mnuPickColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                colorDialog.Color = _settings.BackgroundColor;
                colorDialog.FullOpen = true;
                if (colorDialog.ShowDialog(this) == DialogResult.OK)
                {
                    _settings.BackgroundColor = colorDialog.Color;
                    BackColor = colorDialog.Color;
                    FileManager.SaveSettings(_settings);
                }
            }
        }

        private void mnuPickFont_Click(object sender, EventArgs e)
        {
            using (FontDialog fontDialog = new FontDialog())
            {
                fontDialog.Font = _settings.GetWordFont();
                fontDialog.MinSize = 16;
                fontDialog.MaxSize = 44;
                if (fontDialog.ShowDialog(this) == DialogResult.OK)
                {
                    _settings.FontName = fontDialog.Font.FontFamily.Name;
                    _settings.FontSize = Math.Max(16f, Math.Min(44f, fontDialog.Font.Size));
                    ApplySettingsToUi();
                    FileManager.SaveSettings(_settings);
                }
            }
        }

        private void mnuSaveSettings_Click(object sender, EventArgs e)
        {
            FileManager.SaveSettings(_settings);
            MessageBox.Show(
                $"Ayarlar dosyaya kaydedildi:\n{FileManager.SettingsFilePath}",
                "Dosya Kaydedildi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void mnuReloadSettings_Click(object sender, EventArgs e)
        {
            _isLoading = true;
            _settings = FileManager.LoadSettings();
            ApplySettingsToUi();
            _isLoading = false;
            MessageBox.Show("Ayarlar dosyadan yeniden yüklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuOpenLog_Click(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(FileManager.LogFilePath))
                {
                    FileManager.AppendLog("Log dosyası oluşturuldu.");
                }

                // Process sınıfı ile dış uygulama (Not Defteri) başlatma
                Process.Start(new ProcessStartInfo
                {
                    FileName = "notepad.exe",
                    Arguments = $"\"{FileManager.LogFilePath}\"",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Log dosyası açılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuOpenProjectSite_Click(object sender, EventArgs e)
        {
            try
            {
                // Process sınıfı ile varsayılan tarayıcıda bağlantı açma
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://learn.microsoft.com/tr-tr/dotnet/desktop/winforms/",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı açılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuRules_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "SpeedType - Hızlı Yazma Oyunu Kuralları\n\n" +
                "• Seviye 1 (Çırak): 20 sn içinde en az 5 kısa/orta kelimeyi doğru yaz -> Seviye 2 açılır!\n" +
                "• Seviye 2 (Hızlı): 30 sn içinde en az 7 uzun kelimeyi doğru yaz -> Seviye 3 açılır!\n" +
                "• Seviye 3 (Efsane): 40 sn içinde en az 9 zor/teknik kelimeyi doğru yaz!\n\n" +
                "• Kelimeyi yazdıktan sonra ENTER veya BOŞLUK tuşuna basın.\n" +
                "• Puan, doğru kelime sayısı + doğruluk oranı (%) + hız (WPM) üzerinden hesaplanır.",
                "Oyun Kuralları",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void mnuAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "SpeedType – Hızlı Yazma Oyunu v1.0\n" +
                "Görsel Programlama Dersi Dönem Projesi\n\n" +
                "Teknolojiler: C# Windows Forms (.NET 8), SQLite, WinForms Chart, System.IO",
                "Hakkında",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void mnuLogout_Click(object sender, EventArgs e)
        {
            FileManager.SaveSettings(_settings);
            notifyIcon.Visible = false;
            Close();
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            FileManager.SaveSettings(_settings);
            notifyIcon.Visible = false;
            Application.Exit();
        }

        private void trayShow_Click(object sender, EventArgs e)
        {
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
        }

        private void MainMenuForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            notifyIcon.Visible = false;
        }
    }
}

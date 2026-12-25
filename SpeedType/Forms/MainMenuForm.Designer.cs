using System;
using System.Drawing;
using System.Windows.Forms;

namespace SpeedType.Forms
{
    partial class MainMenuForm
    {
        private System.ComponentModel.IContainer components = null;
        private MenuStrip menuStrip;
        private ToolStripMenuItem mnuGame;
        private ToolStripMenuItem mnuStartGame;
        private ToolStripMenuItem mnuWordManager;
        private ToolStripSeparator mnuSep1;
        private ToolStripMenuItem mnuLogout;
        private ToolStripMenuItem mnuExit;
        private ToolStripMenuItem mnuStats;
        private ToolStripMenuItem mnuOpenStats;
        private ToolStripMenuItem mnuOpenLog;
        private ToolStripMenuItem mnuSettings;
        private ToolStripMenuItem mnuPickColor;
        private ToolStripMenuItem mnuPickFont;
        private ToolStripSeparator mnuSep2;
        private ToolStripMenuItem mnuSaveSettings;
        private ToolStripMenuItem mnuReloadSettings;
        private ToolStripMenuItem mnuHelp;
        private ToolStripMenuItem mnuRules;
        private ToolStripMenuItem mnuOpenProjectSite;
        private ToolStripMenuItem mnuAbout;

        private NotifyIcon notifyIcon;
        private ContextMenuStrip trayMenu;
        private ToolStripMenuItem trayShow;
        private ToolStripMenuItem trayExit;

        private GroupBox grpProfile;
        private PictureBox picAvatar;
        private Label lblWelcome;
        private Label lblUserInfo;
        private Label lblStatsSummary;

        private GroupBox grpLevels;
        private TreeView tvLevels;
        private Label lblLevelDetail;

        private GroupBox grpStart;
        private Label lblSelectLevel;
        private ComboBox cmbLevel;
        private Label lblCategory;
        private RadioButton rbCatMixed;
        private RadioButton rbCatDaily;
        private RadioButton rbCatTech;
        private Label lblFontPreview;
        private TrackBar trkFontSize;
        private Label lblSampleWord;
        private CheckBox chkNotify;
        private CheckBox chkSound;
        private Button btnStartGame;
        private Button btnStats;
        private Button btnWords;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menuStrip = new MenuStrip();
            mnuGame = new ToolStripMenuItem();
            mnuStartGame = new ToolStripMenuItem();
            mnuWordManager = new ToolStripMenuItem();
            mnuSep1 = new ToolStripSeparator();
            mnuLogout = new ToolStripMenuItem();
            mnuExit = new ToolStripMenuItem();
            mnuStats = new ToolStripMenuItem();
            mnuOpenStats = new ToolStripMenuItem();
            mnuOpenLog = new ToolStripMenuItem();
            mnuSettings = new ToolStripMenuItem();
            mnuPickColor = new ToolStripMenuItem();
            mnuPickFont = new ToolStripMenuItem();
            mnuSep2 = new ToolStripSeparator();
            mnuSaveSettings = new ToolStripMenuItem();
            mnuReloadSettings = new ToolStripMenuItem();
            mnuHelp = new ToolStripMenuItem();
            mnuRules = new ToolStripMenuItem();
            mnuOpenProjectSite = new ToolStripMenuItem();
            mnuAbout = new ToolStripMenuItem();

            trayMenu = new ContextMenuStrip(components);
            trayShow = new ToolStripMenuItem();
            trayExit = new ToolStripMenuItem();
            notifyIcon = new NotifyIcon(components);

            grpProfile = new GroupBox();
            picAvatar = new PictureBox();
            lblWelcome = new Label();
            lblUserInfo = new Label();
            lblStatsSummary = new Label();

            grpLevels = new GroupBox();
            tvLevels = new TreeView();
            lblLevelDetail = new Label();

            grpStart = new GroupBox();
            lblSelectLevel = new Label();
            cmbLevel = new ComboBox();
            lblCategory = new Label();
            rbCatMixed = new RadioButton();
            rbCatDaily = new RadioButton();
            rbCatTech = new RadioButton();
            lblFontPreview = new Label();
            trkFontSize = new TrackBar();
            lblSampleWord = new Label();
            chkNotify = new CheckBox();
            chkSound = new CheckBox();
            btnStartGame = new Button();
            btnStats = new Button();
            btnWords = new Button();

            menuStrip.SuspendLayout();
            trayMenu.SuspendLayout();
            grpProfile.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAvatar).BeginInit();
            grpLevels.SuspendLayout();
            grpStart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trkFontSize).BeginInit();
            SuspendLayout();

            // MenuStrip
            menuStrip.Items.AddRange(new ToolStripItem[] { mnuGame, mnuStats, mnuSettings, mnuHelp });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(920, 26);

            mnuGame.DropDownItems.AddRange(new ToolStripItem[] { mnuStartGame, mnuWordManager, mnuSep1, mnuLogout, mnuExit });
            mnuGame.Text = "Oyun";

            mnuStartGame.Text = "Oyunu Başlat";
            mnuStartGame.ShortcutKeys = Keys.F5;
            mnuStartGame.Click += btnStartGame_Click;

            mnuWordManager.Text = "Kelime Havuzu Yönetimi";
            mnuWordManager.Click += btnWords_Click;

            mnuLogout.Text = "Oturumu Kapat";
            mnuLogout.Click += mnuLogout_Click;

            mnuExit.Text = "Çıkış";
            mnuExit.Click += mnuExit_Click;

            mnuStats.DropDownItems.AddRange(new ToolStripItem[] { mnuOpenStats, mnuOpenLog });
            mnuStats.Text = "İstatistikler";

            mnuOpenStats.Text = "Skor Tablosu ve Grafikler";
            mnuOpenStats.ShortcutKeys = Keys.Control | Keys.I;
            mnuOpenStats.Click += btnStats_Click;

            mnuOpenLog.Text = "Oyun Log Dosyasını Aç (Not Defteri)";
            mnuOpenLog.Click += mnuOpenLog_Click;

            mnuSettings.DropDownItems.AddRange(new ToolStripItem[] { mnuPickColor, mnuPickFont, mnuSep2, mnuSaveSettings, mnuReloadSettings });
            mnuSettings.Text = "Ayarlar";

            mnuPickColor.Text = "Arka Plan Rengi Seç (ColorDialog)...";
            mnuPickColor.Click += mnuPickColor_Click;

            mnuPickFont.Text = "Kelime Yazı Tipi Seç (FontDialog)...";
            mnuPickFont.Click += mnuPickFont_Click;

            mnuSaveSettings.Text = "Ayarları Dosyaya Kaydet";
            mnuSaveSettings.Click += mnuSaveSettings_Click;

            mnuReloadSettings.Text = "Ayarları Dosyadan Yenile";
            mnuReloadSettings.Click += mnuReloadSettings_Click;

            mnuHelp.DropDownItems.AddRange(new ToolStripItem[] { mnuRules, mnuOpenProjectSite, mnuAbout });
            mnuHelp.Text = "Yardım";

            mnuRules.Text = "Oyun Kuralları";
            mnuRules.Click += mnuRules_Click;

            mnuOpenProjectSite.Text = "Microsoft .NET Belgelerini Aç (Process)";
            mnuOpenProjectSite.Click += mnuOpenProjectSite_Click;

            mnuAbout.Text = "Hakkında";
            mnuAbout.Click += mnuAbout_Click;

            // Tray Menu & NotifyIcon
            trayMenu.Items.AddRange(new ToolStripItem[] { trayShow, trayExit });
            trayShow.Text = "SpeedType'ı Göster";
            trayShow.Click += trayShow_Click;
            trayExit.Text = "Uygulamadan Çık";
            trayExit.Click += mnuExit_Click;

            notifyIcon.ContextMenuStrip = trayMenu;
            notifyIcon.Icon = SystemIcons.Application;
            notifyIcon.Text = "SpeedType - Hızlı Yazma Oyunu";
            notifyIcon.Visible = true;
            notifyIcon.DoubleClick += trayShow_Click;

            // grpProfile
            grpProfile.BackColor = Color.White;
            grpProfile.Controls.Add(picAvatar);
            grpProfile.Controls.Add(lblWelcome);
            grpProfile.Controls.Add(lblUserInfo);
            grpProfile.Controls.Add(lblStatsSummary);
            grpProfile.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpProfile.Location = new Point(20, 40);
            grpProfile.Size = new Size(880, 118);
            grpProfile.TabStop = false;
            grpProfile.Text = "Oyuncu Profili";

            picAvatar.Location = new Point(20, 26);
            picAvatar.Size = new Size(76, 76);
            picAvatar.SizeMode = PictureBoxSizeMode.Zoom;
            picAvatar.TabStop = false;

            lblWelcome.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(30, 58, 138);
            lblWelcome.Location = new Point(114, 24);
            lblWelcome.Size = new Size(460, 30);
            lblWelcome.Text = "Hoş geldin!";

            lblUserInfo.Font = new Font("Segoe UI", 9.5F);
            lblUserInfo.ForeColor = Color.FromArgb(71, 85, 105);
            lblUserInfo.Location = new Point(114, 58);
            lblUserInfo.Size = new Size(460, 22);
            lblUserInfo.Text = "Kullanıcı bilgileri...";

            lblStatsSummary.BackColor = Color.FromArgb(241, 245, 249);
            lblStatsSummary.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblStatsSummary.ForeColor = Color.FromArgb(15, 23, 42);
            lblStatsSummary.Location = new Point(580, 26);
            lblStatsSummary.Size = new Size(280, 74);
            lblStatsSummary.TextAlign = ContentAlignment.MiddleCenter;
            lblStatsSummary.Text = "İstatistikler yükleniyor...";

            // grpLevels
            grpLevels.BackColor = Color.White;
            grpLevels.Controls.Add(tvLevels);
            grpLevels.Controls.Add(lblLevelDetail);
            grpLevels.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpLevels.Location = new Point(20, 174);
            grpLevels.Size = new Size(370, 396);
            grpLevels.TabStop = false;
            grpLevels.Text = "Seviyeler & Kurallar (TreeView)";

            tvLevels.Font = new Font("Segoe UI", 9.5F);
            tvLevels.Location = new Point(16, 28);
            tvLevels.Size = new Size(338, 224);
            tvLevels.AfterSelect += tvLevels_AfterSelect;

            lblLevelDetail.BackColor = Color.FromArgb(248, 250, 252);
            lblLevelDetail.BorderStyle = BorderStyle.FixedSingle;
            lblLevelDetail.Font = new Font("Segoe UI", 9.25F);
            lblLevelDetail.ForeColor = Color.FromArgb(30, 41, 59);
            lblLevelDetail.Location = new Point(16, 264);
            lblLevelDetail.Padding = new Padding(8);
            lblLevelDetail.Size = new Size(338, 114);
            lblLevelDetail.Text = "Detay görmek için yukarıdaki ağaçtan bir başlık seçin.";

            // grpStart
            grpStart.BackColor = Color.White;
            grpStart.Controls.Add(lblSelectLevel);
            grpStart.Controls.Add(cmbLevel);
            grpStart.Controls.Add(lblCategory);
            grpStart.Controls.Add(rbCatMixed);
            grpStart.Controls.Add(rbCatDaily);
            grpStart.Controls.Add(rbCatTech);
            grpStart.Controls.Add(lblFontPreview);
            grpStart.Controls.Add(trkFontSize);
            grpStart.Controls.Add(lblSampleWord);
            grpStart.Controls.Add(chkNotify);
            grpStart.Controls.Add(chkSound);
            grpStart.Controls.Add(btnStartGame);
            grpStart.Controls.Add(btnStats);
            grpStart.Controls.Add(btnWords);
            grpStart.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpStart.Location = new Point(410, 174);
            grpStart.Size = new Size(490, 396);
            grpStart.TabStop = false;
            grpStart.Text = "Oyun Ayarları ve Hızlı Başlat";

            lblSelectLevel.AutoSize = true;
            lblSelectLevel.Font = new Font("Segoe UI", 9.5F);
            lblSelectLevel.Location = new Point(22, 32);
            lblSelectLevel.Text = "Oynanacak Seviye:";

            cmbLevel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLevel.Font = new Font("Segoe UI", 10F);
            cmbLevel.Location = new Point(22, 56);
            cmbLevel.Size = new Size(444, 26);

            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 9.5F);
            lblCategory.Location = new Point(22, 98);
            lblCategory.Text = "Kelime Kategorisi:";

            rbCatMixed.AutoSize = true;
            rbCatMixed.Checked = true;
            rbCatMixed.Font = new Font("Segoe UI", 9.5F);
            rbCatMixed.Location = new Point(22, 124);
            rbCatMixed.Text = "Karışık";
            rbCatMixed.CheckedChanged += CategoryChanged;

            rbCatDaily.AutoSize = true;
            rbCatDaily.Font = new Font("Segoe UI", 9.5F);
            rbCatDaily.Location = new Point(140, 124);
            rbCatDaily.Text = "Günlük";
            rbCatDaily.CheckedChanged += CategoryChanged;

            rbCatTech.AutoSize = true;
            rbCatTech.Font = new Font("Segoe UI", 9.5F);
            rbCatTech.Location = new Point(256, 124);
            rbCatTech.Text = "Bilişim";
            rbCatTech.CheckedChanged += CategoryChanged;

            lblFontPreview.AutoSize = true;
            lblFontPreview.Font = new Font("Segoe UI", 9.5F);
            lblFontPreview.Location = new Point(22, 162);
            lblFontPreview.Text = "Kelime Yazı Boyutu (TrackBar): 26 pt";

            trkFontSize.Location = new Point(22, 184);
            trkFontSize.Maximum = 44;
            trkFontSize.Minimum = 16;
            trkFontSize.Size = new Size(444, 45);
            trkFontSize.TickFrequency = 2;
            trkFontSize.Value = 26;
            trkFontSize.Scroll += trkFontSize_Scroll;

            lblSampleWord.BackColor = Color.FromArgb(241, 245, 249);
            lblSampleWord.BorderStyle = BorderStyle.FixedSingle;
            lblSampleWord.ForeColor = Color.FromArgb(30, 58, 138);
            lblSampleWord.Location = new Point(22, 228);
            lblSampleWord.Size = new Size(444, 58);
            lblSampleWord.Text = "programlama";
            lblSampleWord.TextAlign = ContentAlignment.MiddleCenter;

            chkNotify.AutoSize = true;
            chkNotify.Checked = true;
            chkNotify.Font = new Font("Segoe UI", 9F);
            chkNotify.Location = new Point(22, 298);
            chkNotify.Text = "Bildirimleri Göster (NotifyIcon)";
            chkNotify.CheckedChanged += PreferenceChanged;

            chkSound.AutoSize = true;
            chkSound.Checked = true;
            chkSound.Font = new Font("Segoe UI", 9F);
            chkSound.Location = new Point(256, 298);
            chkSound.Text = "Doğru/Yanlış Sesli Uyarı";
            chkSound.CheckedChanged += PreferenceChanged;

            btnStartGame.BackColor = Color.FromArgb(37, 99, 235);
            btnStartGame.Cursor = Cursors.Hand;
            btnStartGame.FlatAppearance.BorderSize = 0;
            btnStartGame.FlatStyle = FlatStyle.Flat;
            btnStartGame.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnStartGame.ForeColor = Color.White;
            btnStartGame.Location = new Point(22, 332);
            btnStartGame.Size = new Size(192, 46);
            btnStartGame.Text = "OYUNU BAŞLAT";
            btnStartGame.UseVisualStyleBackColor = false;
            btnStartGame.Click += btnStartGame_Click;

            btnStats.BackColor = Color.FromArgb(14, 165, 233);
            btnStats.Cursor = Cursors.Hand;
            btnStats.FlatAppearance.BorderSize = 0;
            btnStats.FlatStyle = FlatStyle.Flat;
            btnStats.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnStats.ForeColor = Color.White;
            btnStats.Location = new Point(224, 332);
            btnStats.Size = new Size(118, 46);
            btnStats.Text = "İstatistikler";
            btnStats.UseVisualStyleBackColor = false;
            btnStats.Click += btnStats_Click;

            btnWords.BackColor = Color.FromArgb(16, 185, 129);
            btnWords.Cursor = Cursors.Hand;
            btnWords.FlatAppearance.BorderSize = 0;
            btnWords.FlatStyle = FlatStyle.Flat;
            btnWords.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnWords.ForeColor = Color.White;
            btnWords.Location = new Point(352, 332);
            btnWords.Size = new Size(114, 46);
            btnWords.Text = "Kelimeler";
            btnWords.UseVisualStyleBackColor = false;
            btnWords.Click += btnWords_Click;

            // MainMenuForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 252);
            ClientSize = new Size(920, 588);
            Controls.Add(grpStart);
            Controls.Add(grpLevels);
            Controls.Add(grpProfile);
            Controls.Add(menuStrip);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip;
            MaximizeBox = false;
            Name = "MainMenuForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SpeedType - Ana Menü";
            FormClosing += MainMenuForm_FormClosing;
            Load += MainMenuForm_Load;

            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            trayMenu.ResumeLayout(false);
            grpProfile.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picAvatar).EndInit();
            grpLevels.ResumeLayout(false);
            grpStart.ResumeLayout(false);
            grpStart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trkFontSize).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}

using System;
using System.Drawing;
using System.Windows.Forms;

namespace SpeedType.Forms
{
    partial class GameForm
    {
        private System.ComponentModel.IContainer components = null;
        private Timer gameTimer;
        private GroupBox grpHeader;
        private Label lblLevelTitle;
        private Label lblGoalInfo;
        private Label lblTimerText;
        private ProgressBar pbTime;
        private ProgressBar pbGoal;
        private Label lblGoalProgress;

        private GroupBox grpWord;
        private PictureBox picStatus;
        private Label lblNextHint;
        private Label lblTargetWord;
        private TextBox txtInput;
        private Label lblFeedback;
        private Label lblMode;
        private DomainUpDown dudMatchMode;
        private Label lblSize;
        private TrackBar trkWordSize;
        private Button btnStart;
        private Button btnPause;
        private Button btnSkip;

        private GroupBox grpLiveStats;
        private Label lblCorrect;
        private Label lblWrong;
        private Label lblAccuracy;
        private Label lblWpm;
        private Label lblScore;

        private GroupBox grpHistory;
        private ListBox lstHistory;

        private Button btnNextLevel;
        private Button btnRetry;
        private Button btnBackMenu;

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
            gameTimer = new Timer(components);

            grpHeader = new GroupBox();
            lblLevelTitle = new Label();
            lblGoalInfo = new Label();
            lblTimerText = new Label();
            pbTime = new ProgressBar();
            pbGoal = new ProgressBar();
            lblGoalProgress = new Label();

            grpWord = new GroupBox();
            picStatus = new PictureBox();
            lblNextHint = new Label();
            lblTargetWord = new Label();
            txtInput = new TextBox();
            lblFeedback = new Label();
            lblMode = new Label();
            dudMatchMode = new DomainUpDown();
            lblSize = new Label();
            trkWordSize = new TrackBar();
            btnStart = new Button();
            btnPause = new Button();
            btnSkip = new Button();

            grpLiveStats = new GroupBox();
            lblCorrect = new Label();
            lblWrong = new Label();
            lblAccuracy = new Label();
            lblWpm = new Label();
            lblScore = new Label();

            grpHistory = new GroupBox();
            lstHistory = new ListBox();

            btnNextLevel = new Button();
            btnRetry = new Button();
            btnBackMenu = new Button();

            grpHeader.SuspendLayout();
            grpWord.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picStatus).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkWordSize).BeginInit();
            grpLiveStats.SuspendLayout();
            grpHistory.SuspendLayout();
            SuspendLayout();

            // Timer (her 100 ms'de geri sayımı ve istatistikleri günceller)
            gameTimer.Interval = 100;
            gameTimer.Tick += gameTimer_Tick;

            // grpHeader
            grpHeader.BackColor = Color.White;
            grpHeader.Controls.Add(lblLevelTitle);
            grpHeader.Controls.Add(lblGoalInfo);
            grpHeader.Controls.Add(lblTimerText);
            grpHeader.Controls.Add(pbTime);
            grpHeader.Controls.Add(pbGoal);
            grpHeader.Controls.Add(lblGoalProgress);
            grpHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpHeader.Location = new Point(20, 14);
            grpHeader.Size = new Size(880, 118);
            grpHeader.TabStop = false;
            grpHeader.Text = "Seviye ve Süre Durumu";

            lblLevelTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblLevelTitle.ForeColor = Color.FromArgb(30, 58, 138);
            lblLevelTitle.Location = new Point(18, 22);
            lblLevelTitle.Size = new Size(520, 28);
            lblLevelTitle.Text = "Seviye 1 - Çırak Yazıcı";

            lblGoalInfo.Font = new Font("Segoe UI", 9.5F);
            lblGoalInfo.ForeColor = Color.FromArgb(71, 85, 105);
            lblGoalInfo.Location = new Point(18, 52);
            lblGoalInfo.Size = new Size(560, 20);
            lblGoalInfo.Text = "20 saniyede en az 5 doğru kelime yaz!";

            lblTimerText.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTimerText.ForeColor = Color.FromArgb(37, 99, 235);
            lblTimerText.Location = new Point(660, 22);
            lblTimerText.Size = new Size(200, 44);
            lblTimerText.Text = "20.0 sn";
            lblTimerText.TextAlign = ContentAlignment.MiddleRight;

            pbTime.Location = new Point(18, 80);
            pbTime.Maximum = 200;
            pbTime.Size = new Size(490, 22);
            pbTime.Value = 200;

            pbGoal.Location = new Point(526, 80);
            pbGoal.Maximum = 5;
            pbGoal.Size = new Size(200, 22);
            pbGoal.Value = 0;

            lblGoalProgress.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblGoalProgress.ForeColor = Color.FromArgb(15, 23, 42);
            lblGoalProgress.Location = new Point(734, 80);
            lblGoalProgress.Size = new Size(126, 22);
            lblGoalProgress.Text = "Hedef: 0 / 5";
            lblGoalProgress.TextAlign = ContentAlignment.MiddleRight;

            // grpWord
            grpWord.BackColor = Color.White;
            grpWord.Controls.Add(picStatus);
            grpWord.Controls.Add(lblNextHint);
            grpWord.Controls.Add(lblTargetWord);
            grpWord.Controls.Add(txtInput);
            grpWord.Controls.Add(lblFeedback);
            grpWord.Controls.Add(lblMode);
            grpWord.Controls.Add(dudMatchMode);
            grpWord.Controls.Add(lblSize);
            grpWord.Controls.Add(trkWordSize);
            grpWord.Controls.Add(btnStart);
            grpWord.Controls.Add(btnPause);
            grpWord.Controls.Add(btnSkip);
            grpWord.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpWord.Location = new Point(20, 146);
            grpWord.Size = new Size(576, 396);
            grpWord.TabStop = false;
            grpWord.Text = "Kelime Alanı";

            picStatus.Location = new Point(20, 28);
            picStatus.Size = new Size(52, 52);
            picStatus.SizeMode = PictureBoxSizeMode.Zoom;
            picStatus.TabStop = false;

            lblNextHint.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblNextHint.ForeColor = Color.FromArgb(100, 116, 139);
            lblNextHint.Location = new Point(84, 42);
            lblNextHint.Size = new Size(468, 24);
            lblNextHint.Text = "Başlamak için 'BAŞLAT' butonuna tıklayın.";
            lblNextHint.TextAlign = ContentAlignment.MiddleLeft;

            lblTargetWord.BackColor = Color.FromArgb(241, 245, 249);
            lblTargetWord.BorderStyle = BorderStyle.FixedSingle;
            lblTargetWord.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblTargetWord.ForeColor = Color.FromArgb(15, 23, 42);
            lblTargetWord.Location = new Point(20, 92);
            lblTargetWord.Size = new Size(534, 86);
            lblTargetWord.Text = "HAZIR MISIN?";
            lblTargetWord.TextAlign = ContentAlignment.MiddleCenter;

            txtInput.Enabled = false;
            txtInput.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            txtInput.Location = new Point(20, 192);
            txtInput.Size = new Size(534, 40);
            txtInput.TextAlign = HorizontalAlignment.Center;
            txtInput.KeyDown += txtInput_KeyDown;
            txtInput.TextChanged += txtInput_TextChanged;

            lblFeedback.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblFeedback.ForeColor = Color.FromArgb(71, 85, 105);
            lblFeedback.Location = new Point(20, 238);
            lblFeedback.Size = new Size(534, 24);
            lblFeedback.Text = "Kelimeyi yazıp ENTER veya BOŞLUK tuşuna basın.";
            lblFeedback.TextAlign = ContentAlignment.MiddleCenter;

            lblMode.AutoSize = true;
            lblMode.Font = new Font("Segoe UI", 9F);
            lblMode.Location = new Point(20, 276);
            lblMode.Text = "Yazım Modu (DomainUpDown):";

            dudMatchMode.Font = new Font("Segoe UI", 9.5F);
            dudMatchMode.Items.Add("Normal (Harf Duyarsız)");
            dudMatchMode.Items.Add("Titiz (Büyük-Küçük Duyarlı)");
            dudMatchMode.Location = new Point(20, 296);
            dudMatchMode.ReadOnly = true;
            dudMatchMode.SelectedIndex = 0;
            dudMatchMode.Size = new Size(236, 24);

            lblSize.AutoSize = true;
            lblSize.Font = new Font("Segoe UI", 9F);
            lblSize.Location = new Point(290, 276);
            lblSize.Text = "Yazı Boyutu (TrackBar): 28 pt";

            trkWordSize.Location = new Point(290, 292);
            trkWordSize.Maximum = 44;
            trkWordSize.Minimum = 16;
            trkWordSize.Size = new Size(264, 42);
            trkWordSize.TickFrequency = 2;
            trkWordSize.Value = 28;
            trkWordSize.Scroll += trkWordSize_Scroll;

            btnStart.BackColor = Color.FromArgb(37, 99, 235);
            btnStart.Cursor = Cursors.Hand;
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnStart.ForeColor = Color.White;
            btnStart.Location = new Point(20, 336);
            btnStart.Size = new Size(200, 44);
            btnStart.Text = "▶ BAŞLAT";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;

            btnPause.BackColor = Color.FromArgb(245, 158, 11);
            btnPause.Cursor = Cursors.Hand;
            btnPause.Enabled = false;
            btnPause.FlatAppearance.BorderSize = 0;
            btnPause.FlatStyle = FlatStyle.Flat;
            btnPause.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPause.ForeColor = Color.White;
            btnPause.Location = new Point(236, 336);
            btnPause.Size = new Size(152, 44);
            btnPause.Text = "Duraklat";
            btnPause.UseVisualStyleBackColor = false;
            btnPause.Click += btnPause_Click;

            btnSkip.BackColor = Color.FromArgb(100, 116, 139);
            btnSkip.Cursor = Cursors.Hand;
            btnSkip.Enabled = false;
            btnSkip.FlatAppearance.BorderSize = 0;
            btnSkip.FlatStyle = FlatStyle.Flat;
            btnSkip.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSkip.ForeColor = Color.White;
            btnSkip.Location = new Point(404, 336);
            btnSkip.Size = new Size(150, 44);
            btnSkip.Text = "Pas Geç";
            btnSkip.UseVisualStyleBackColor = false;
            btnSkip.Click += btnSkip_Click;

            // grpLiveStats
            grpLiveStats.BackColor = Color.White;
            grpLiveStats.Controls.Add(lblCorrect);
            grpLiveStats.Controls.Add(lblWrong);
            grpLiveStats.Controls.Add(lblAccuracy);
            grpLiveStats.Controls.Add(lblWpm);
            grpLiveStats.Controls.Add(lblScore);
            grpLiveStats.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpLiveStats.Location = new Point(612, 146);
            grpLiveStats.Size = new Size(288, 156);
            grpLiveStats.TabStop = false;
            grpLiveStats.Text = "Canlı İstatistikler";

            lblCorrect.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCorrect.ForeColor = Color.FromArgb(22, 163, 74);
            lblCorrect.Location = new Point(16, 28);
            lblCorrect.Size = new Size(125, 24);
            lblCorrect.Text = "Doğru: 0";

            lblWrong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblWrong.ForeColor = Color.FromArgb(220, 38, 38);
            lblWrong.Location = new Point(150, 28);
            lblWrong.Size = new Size(125, 24);
            lblWrong.Text = "Yanlış: 0";

            lblAccuracy.Font = new Font("Segoe UI", 10F);
            lblAccuracy.Location = new Point(16, 62);
            lblAccuracy.Size = new Size(256, 24);
            lblAccuracy.Text = "Doğruluk: %0.0";

            lblWpm.Font = new Font("Segoe UI", 10F);
            lblWpm.Location = new Point(16, 90);
            lblWpm.Size = new Size(256, 24);
            lblWpm.Text = "Hız: 0.0 WPM (kelime/dk)";

            lblScore.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblScore.ForeColor = Color.FromArgb(30, 58, 138);
            lblScore.Location = new Point(16, 118);
            lblScore.Size = new Size(256, 28);
            lblScore.Text = "Tahmini Puan: 0";

            // grpHistory
            grpHistory.BackColor = Color.White;
            grpHistory.Controls.Add(lstHistory);
            grpHistory.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpHistory.Location = new Point(612, 314);
            grpHistory.Size = new Size(288, 228);
            grpHistory.TabStop = false;
            grpHistory.Text = "Yazılan Kelime Geçmişi (ListBox)";

            lstHistory.Font = new Font("Consolas", 9.5F);
            lstHistory.Location = new Point(14, 26);
            lstHistory.Size = new Size(260, 186);

            // Alt Butonlar
            btnNextLevel.BackColor = Color.FromArgb(16, 185, 129);
            btnNextLevel.Cursor = Cursors.Hand;
            btnNextLevel.Enabled = false;
            btnNextLevel.FlatAppearance.BorderSize = 0;
            btnNextLevel.FlatStyle = FlatStyle.Flat;
            btnNextLevel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNextLevel.ForeColor = Color.White;
            btnNextLevel.Location = new Point(20, 558);
            btnNextLevel.Size = new Size(236, 40);
            btnNextLevel.Text = "Sonraki Seviyeye Geç →";
            btnNextLevel.UseVisualStyleBackColor = false;
            btnNextLevel.Click += btnNextLevel_Click;

            btnRetry.BackColor = Color.FromArgb(14, 165, 233);
            btnRetry.Cursor = Cursors.Hand;
            btnRetry.FlatAppearance.BorderSize = 0;
            btnRetry.FlatStyle = FlatStyle.Flat;
            btnRetry.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRetry.ForeColor = Color.White;
            btnRetry.Location = new Point(272, 558);
            btnRetry.Size = new Size(180, 40);
            btnRetry.Text = "Yeniden Başlat";
            btnRetry.UseVisualStyleBackColor = false;
            btnRetry.Click += btnRetry_Click;

            btnBackMenu.BackColor = Color.FromArgb(226, 232, 240);
            btnBackMenu.Cursor = Cursors.Hand;
            btnBackMenu.FlatAppearance.BorderSize = 0;
            btnBackMenu.FlatStyle = FlatStyle.Flat;
            btnBackMenu.Font = new Font("Segoe UI", 10F);
            btnBackMenu.ForeColor = Color.FromArgb(51, 65, 85);
            btnBackMenu.Location = new Point(720, 558);
            btnBackMenu.Size = new Size(180, 40);
            btnBackMenu.Text = "Ana Menüye Dön";
            btnBackMenu.UseVisualStyleBackColor = false;
            btnBackMenu.Click += btnBackMenu_Click;

            // GameForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 252);
            ClientSize = new Size(920, 616);
            Controls.Add(btnBackMenu);
            Controls.Add(btnRetry);
            Controls.Add(btnNextLevel);
            Controls.Add(grpHistory);
            Controls.Add(grpLiveStats);
            Controls.Add(grpWord);
            Controls.Add(grpHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "GameForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SpeedType - Oyun Ekranı";
            FormClosing += GameForm_FormClosing;
            Load += GameForm_Load;

            grpHeader.ResumeLayout(false);
            grpWord.ResumeLayout(false);
            grpWord.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picStatus).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkWordSize).EndInit();
            grpLiveStats.ResumeLayout(false);
            grpHistory.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}

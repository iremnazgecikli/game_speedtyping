using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Media;
using System.Windows.Forms;
using SpeedType.Data;
using SpeedType.Models;

namespace SpeedType.Forms
{
    public partial class GameForm : Form
    {
        private readonly User _currentUser;
        private readonly string _category;
        private readonly AppSettings _settings;
        private readonly Random _random = new Random();
        private readonly CultureInfo _trCulture = new CultureInfo("tr-TR");

        private LevelConfig _levelConfig;
        private List<string> _wordPool = new List<string>();
        private Queue<string> _wordQueue = new Queue<string>();
        private string _currentWord = string.Empty;

        private int _totalTicks;
        private int _remainingTicks;
        private int _correctWords;
        private int _wrongWords;
        private bool _isPlaying;
        private bool _isPaused;
        private bool _roundFinished;

        public GameForm(User user, int levelNumber, string category, AppSettings settings)
        {
            InitializeComponent();
            _currentUser = user;
            _category = string.IsNullOrWhiteSpace(category) ? "Karışık" : category;
            _settings = settings ?? new AppSettings();
            _levelConfig = LevelConfig.GetLevel(levelNumber);
        }

        private void GameForm_Load(object sender, EventArgs e)
        {
            BackColor = _settings.BackgroundColor;
            int clamped = Math.Max(trkWordSize.Minimum, Math.Min(trkWordSize.Maximum, (int)Math.Round(_settings.FontSize)));
            trkWordSize.Value = clamped;
            lblSize.Text = $"Yazı Boyutu (TrackBar): {clamped} pt";
            lblTargetWord.Font = _settings.GetWordFont(clamped);

            SetupLevelUi();
        }

        private void SetupLevelUi()
        {
            gameTimer.Stop();
            _isPlaying = false;
            _isPaused = false;
            _roundFinished = false;

            _totalTicks = _levelConfig.DurationSeconds * 10; // 100ms tick -> saniye * 10
            _remainingTicks = _totalTicks;
            _correctWords = 0;
            _wrongWords = 0;
            _currentWord = string.Empty;

            lblLevelTitle.Text = $"{_levelConfig.Title}  [{_category}]";
            lblGoalInfo.Text = _levelConfig.Description;
            lblTimerText.Text = $"{_levelConfig.DurationSeconds:F1} sn";
            lblTimerText.ForeColor = Color.FromArgb(37, 99, 235);

            pbTime.Maximum = _totalTicks;
            pbTime.Value = _totalTicks;
            pbGoal.Maximum = _levelConfig.RequiredCorrectWords;
            pbGoal.Value = 0;
            lblGoalProgress.Text = $"Hedef: 0 / {_levelConfig.RequiredCorrectWords}";

            lblTargetWord.Text = "HAZIR MISIN?";
            lblTargetWord.ForeColor = Color.FromArgb(15, 23, 42);
            lblNextHint.Text = "Başlamak için 'BAŞLAT' butonuna tıklayın.";
            lblFeedback.Text = "Kelimeyi yazıp ENTER veya BOŞLUK tuşuna basın.";
            lblFeedback.ForeColor = Color.FromArgb(71, 85, 105);

            txtInput.Clear();
            txtInput.BackColor = Color.White;
            txtInput.Enabled = false;
            lstHistory.Items.Clear();

            btnStart.Enabled = true;
            btnPause.Enabled = false;
            btnPause.Text = "Duraklat";
            btnSkip.Enabled = false;
            btnNextLevel.Enabled = _levelConfig.LevelNumber < 3 && _currentUser.MaxUnlockedLevel > _levelConfig.LevelNumber;
            btnNextLevel.Text = _levelConfig.LevelNumber < 3
                ? $"Seviye {_levelConfig.LevelNumber + 1}'e Geç →"
                : "Tüm Seviyeler Tamamlandı";

            SetStatusIcon("ready");
            UpdateLiveStats();
            LoadWordQueue();
        }

        private void LoadWordQueue()
        {
            _wordPool = DatabaseHelper.GetWordsForGame(_levelConfig.LevelNumber, _category);
            if (_wordPool.Count == 0)
            {
                _wordPool = new List<string> { "klavye", "ekran", "yazılım", "bilgisayar", "algoritma", "veritabanı" };
            }

            RefillShuffledQueue();
        }

        private void RefillShuffledQueue()
        {
            List<string> copy = new List<string>(_wordPool);
            // Fisher-Yates karıştırma (while döngüsü örneği)
            int i = copy.Count - 1;
            while (i > 0)
            {
                int j = _random.Next(i + 1);
                string temp = copy[i];
                copy[i] = copy[j];
                copy[j] = temp;
                i--;
            }

            foreach (string word in copy)
            {
                _wordQueue.Enqueue(word);
            }
        }

        private void PickNextWord()
        {
            if (_wordQueue.Count < 2)
            {
                RefillShuffledQueue();
            }

            _currentWord = _wordQueue.Dequeue();
            lblTargetWord.Text = _currentWord;
            lblTargetWord.ForeColor = Color.FromArgb(15, 23, 42);

            string upcoming = _wordQueue.Count > 0 ? _wordQueue.Peek() : string.Empty;
            lblNextHint.Text = string.IsNullOrEmpty(upcoming) ? "Sıradaki kelime hazırlanıyor..." : $"Sıradaki: {upcoming}";
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (_isPlaying)
            {
                return;
            }

            if (_roundFinished)
            {
                SetupLevelUi();
            }

            _isPlaying = true;
            _isPaused = false;
            btnStart.Enabled = false;
            btnPause.Enabled = true;
            btnSkip.Enabled = true;
            txtInput.Enabled = true;
            dudMatchMode.Enabled = false;

            PickNextWord();
            txtInput.Clear();
            txtInput.BackColor = Color.White;
            txtInput.Focus();

            gameTimer.Start();
            FileManager.AppendLog($"OYUN BAŞLADI: '{_currentUser.Username}' - Seviye {_levelConfig.LevelNumber} ({_category}).");
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (!_isPlaying)
            {
                return;
            }

            if (_isPaused)
            {
                _isPaused = false;
                gameTimer.Start();
                txtInput.Enabled = true;
                txtInput.Focus();
                btnPause.Text = "Duraklat";
                lblFeedback.Text = "Oyun devam ediyor!";
            }
            else
            {
                _isPaused = true;
                gameTimer.Stop();
                txtInput.Enabled = false;
                btnPause.Text = "Devam Et";
                lblFeedback.Text = "Oyun duraklatıldı.";
            }
        }

        private void btnSkip_Click(object sender, EventArgs e)
        {
            if (!_isPlaying || _isPaused)
            {
                return;
            }

            _wrongWords++;
            lstHistory.Items.Insert(0, $"[PAS] {_currentWord}");
            lblFeedback.Text = $"Pas geçildi: '{_currentWord}'";
            lblFeedback.ForeColor = Color.FromArgb(217, 119, 6);
            SetStatusIcon("wrong");

            txtInput.Clear();
            txtInput.BackColor = Color.White;
            PickNextWord();
            UpdateLiveStats();
            txtInput.Focus();
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            if (_remainingTicks > 0)
            {
                _remainingTicks--;
                double remainingSeconds = _remainingTicks / 10.0;
                lblTimerText.Text = $"{remainingSeconds:F1} sn";
                pbTime.Value = _remainingTicks;

                if (remainingSeconds <= 5.0)
                {
                    lblTimerText.ForeColor = Color.FromArgb(220, 38, 38);
                }
                else if (remainingSeconds <= 10.0)
                {
                    lblTimerText.ForeColor = Color.FromArgb(217, 119, 6);
                }

                UpdateLiveStats();
            }
            else
            {
                FinishRound();
            }
        }

        private void txtInput_TextChanged(object sender, EventArgs e)
        {
            if (!_isPlaying || string.IsNullOrEmpty(_currentWord))
            {
                return;
            }

            string typed = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(typed))
            {
                txtInput.BackColor = Color.White;
                return;
            }

            bool strict = IsStrictCaseMode();
            string compareTyped = strict ? typed : typed.ToLower(_trCulture);
            string compareTarget = strict ? _currentWord : _currentWord.ToLower(_trCulture);

            if (compareTarget.StartsWith(compareTyped, StringComparison.Ordinal))
            {
                txtInput.BackColor = Color.FromArgb(220, 252, 231); // Doğru gidiyor (açık yeşil)
            }
            else
            {
                txtInput.BackColor = Color.FromArgb(254, 226, 226); // Yazım hatası (açık kırmızı)
            }
        }

        private void txtInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (!_isPlaying || _isPaused)
            {
                return;
            }

            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                e.SuppressKeyPress = true;
                SubmitCurrentWord();
            }
        }

        private void SubmitCurrentWord()
        {
            string typed = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(typed))
            {
                return;
            }

            bool strict = IsStrictCaseMode();
            bool isCorrect = strict
                ? string.Equals(typed, _currentWord, StringComparison.Ordinal)
                : string.Equals(typed.ToLower(_trCulture), _currentWord.ToLower(_trCulture), StringComparison.Ordinal);

            if (isCorrect)
            {
                _correctWords++;
                lstHistory.Items.Insert(0, $"[✓] {_currentWord}");
                lblFeedback.Text = $"Harika! '{_currentWord}' doğru yazıldı.";
                lblFeedback.ForeColor = Color.FromArgb(22, 163, 74);
                SetStatusIcon("correct");

                if (_settings.EnableSoundBeep)
                {
                    SystemSounds.Asterisk.Play();
                }
            }
            else
            {
                _wrongWords++;
                lstHistory.Items.Insert(0, $"[✕] {typed} -> {_currentWord}");
                lblFeedback.Text = $"Yanlış! Doğrusu: '{_currentWord}'";
                lblFeedback.ForeColor = Color.FromArgb(220, 38, 38);
                SetStatusIcon("wrong");

                if (_settings.EnableSoundBeep)
                {
                    SystemSounds.Hand.Play();
                }
            }

            pbGoal.Value = Math.Min(pbGoal.Maximum, _correctWords);
            lblGoalProgress.Text = $"Hedef: {_correctWords} / {_levelConfig.RequiredCorrectWords}";

            txtInput.Clear();
            txtInput.BackColor = Color.White;
            PickNextWord();
            UpdateLiveStats();
        }

        private bool IsStrictCaseMode()
        {
            return dudMatchMode.SelectedIndex == 1;
        }

        private void UpdateLiveStats()
        {
            int total = _correctWords + _wrongWords;
            double accuracy = total > 0 ? (_correctWords * 100.0) / total : 0.0;
            double elapsedSeconds = Math.Max(0.1, (_totalTicks - _remainingTicks) / 10.0);
            double wpm = (_correctWords / elapsedSeconds) * 60.0;
            int score = CalculateScore(accuracy, wpm, _correctWords >= _levelConfig.RequiredCorrectWords);

            lblCorrect.Text = $"Doğru: {_correctWords}";
            lblWrong.Text = $"Yanlış: {_wrongWords}";
            lblAccuracy.Text = $"Doğruluk: %{accuracy:F1}";
            lblWpm.Text = $"Hız: {wpm:F1} WPM (kelime/dk)";
            lblScore.Text = $"Tahmini Puan: {score}";
        }

        private int CalculateScore(double accuracy, double wpm, bool passed)
        {
            double basePoints = _correctWords * _levelConfig.PointsPerWord;
            double accuracyBonus = (accuracy / 100.0) * 50.0;
            double speedBonus = wpm * 1.5;
            double total = (basePoints + accuracyBonus + speedBonus) * _levelConfig.ScoreMultiplier;

            if (passed)
            {
                total += 100.0;
            }
            if (IsStrictCaseMode() && _correctWords > 0)
            {
                total *= 1.15; // Büyük-küçük harf duyarlı mod bonusu
            }

            return (int)Math.Round(total);
        }

        private void FinishRound()
        {
            gameTimer.Stop();
            _isPlaying = false;
            _isPaused = false;
            _roundFinished = true;

            txtInput.Enabled = false;
            btnPause.Enabled = false;
            btnSkip.Enabled = false;
            btnStart.Enabled = true;
            dudMatchMode.Enabled = true;
            lblTimerText.Text = "0.0 sn";

            int total = _correctWords + _wrongWords;
            double accuracy = total > 0 ? (_correctWords * 100.0) / total : 0.0;
            double wpm = (_correctWords / (double)_levelConfig.DurationSeconds) * 60.0;
            bool passed = _correctWords >= _levelConfig.RequiredCorrectWords;
            int finalScore = CalculateScore(accuracy, wpm, passed);

            GameScore record = new GameScore
            {
                UserId = _currentUser.Id,
                Username = _currentUser.Username,
                Level = _levelConfig.LevelNumber,
                Category = _category,
                CorrectWords = _correctWords,
                WrongWords = _wrongWords,
                TotalWords = total,
                Accuracy = Math.Round(accuracy, 1),
                Wpm = Math.Round(wpm, 1),
                Score = finalScore,
                DurationSeconds = _levelConfig.DurationSeconds,
                PassedLevel = passed,
                PlayedAt = DateTime.Now
            };

            DatabaseHelper.SaveGameScore(record);
            FileManager.AppendLog(
                $"OYUN BİTTİ: '{_currentUser.Username}' | Seviye {_levelConfig.LevelNumber} | " +
                $"Doğru: {_correctWords} | Yanlış: {_wrongWords} | WPM: {wpm:F1} | Puan: {finalScore} | " +
                $"Durum: {(passed ? "GEÇTİ" : "TEKRAR")}");

            if (passed)
            {
                SetStatusIcon("win");
                lblTargetWord.Text = "TEBRİKLER!";
                lblTargetWord.ForeColor = Color.FromArgb(22, 163, 74);

                int nextLevel = _levelConfig.LevelNumber + 1;
                if (nextLevel <= 3)
                {
                    DatabaseHelper.UpdateUnlockedLevel(_currentUser.Id, nextLevel);
                    if (_currentUser.MaxUnlockedLevel < nextLevel)
                    {
                        _currentUser.MaxUnlockedLevel = nextLevel;
                    }
                    btnNextLevel.Enabled = true;
                    btnNextLevel.Text = $"Seviye {nextLevel}'e Geç →";
                }

                string msg =
                    $"Seviye {_levelConfig.LevelNumber} başarıyla tamamlandı!\n\n" +
                    $"Doğru Kelime: {_correctWords} / Hedef: {_levelConfig.RequiredCorrectWords}\n" +
                    $"Yanlış Kelime: {_wrongWords}\n" +
                    $"Doğruluk Oranı: %{accuracy:F1}\n" +
                    $"Yazma Hızı: {wpm:F1} WPM\n" +
                    $"Toplam Puan: {finalScore}" +
                    (nextLevel <= 3 ? $"\n\n🎉 Seviye {nextLevel} kilidi açıldı!" : "\n\n🏆 Tüm seviyeleri bitirdin!");

                MessageBox.Show(msg, "Seviye Geçildi!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                SetStatusIcon("wrong");
                lblTargetWord.Text = "SÜRE DOLDU";
                lblTargetWord.ForeColor = Color.FromArgb(220, 38, 38);

                MessageBox.Show(
                    $"Süre bitti! Seviye geçiş hedefine ulaşamadınız.\n\n" +
                    $"Doğru Kelime: {_correctWords} / Gereken: {_levelConfig.RequiredCorrectWords}\n" +
                    $"Doğruluk Oranı: %{accuracy:F1}\n" +
                    $"Yazma Hızı: {wpm:F1} WPM\n" +
                    $"Toplam Puan: {finalScore}\n\n" +
                    "Tekrar deneyerek sonraki seviyenin kilidini açabilirsiniz!",
                    "Tur Tamamlandı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void SetStatusIcon(string status)
        {
            if (picStatus.Image != null)
            {
                picStatus.Image.Dispose();
            }
            picStatus.Image = AvatarHelper.CreateStatusBitmap(status, 52);
        }

        private void trkWordSize_Scroll(object sender, EventArgs e)
        {
            lblSize.Text = $"Yazı Boyutu (TrackBar): {trkWordSize.Value} pt";
            lblTargetWord.Font = _settings.GetWordFont(trkWordSize.Value);
            _settings.FontSize = trkWordSize.Value;
        }

        private void btnNextLevel_Click(object sender, EventArgs e)
        {
            int nextLevel = _levelConfig.LevelNumber + 1;
            if (nextLevel <= 3 && nextLevel <= _currentUser.MaxUnlockedLevel)
            {
                _levelConfig = LevelConfig.GetLevel(nextLevel);
                SetupLevelUi();
            }
        }

        private void btnRetry_Click(object sender, EventArgs e)
        {
            SetupLevelUi();
        }

        private void btnBackMenu_Click(object sender, EventArgs e)
        {
            if (_isPlaying)
            {
                DialogResult answer = MessageBox.Show(
                    "Aktif oyun devam ediyor. Çıkmak istediğinize emin misiniz?",
                    "Oyundan Çık",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (answer != DialogResult.Yes)
                {
                    return;
                }
            }

            gameTimer.Stop();
            FileManager.SaveSettings(_settings);
            Close();
        }

        private void GameForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            gameTimer.Stop();
        }
    }
}

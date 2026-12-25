using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using SpeedType.Data;
using SpeedType.Models;

namespace SpeedType.Forms
{
    public partial class StatsForm : Form
    {
        private readonly User _currentUser;
        private readonly AppSettings _settings;
        private List<GameScore> _loadedScores = new List<GameScore>();
        private bool _isLoading;

        public StatsForm(User user, AppSettings settings)
        {
            InitializeComponent();
            _currentUser = user;
            _settings = settings ?? new AppSettings();
        }

        private void StatsForm_Load(object sender, EventArgs e)
        {
            BackColor = _settings.BackgroundColor;
            _isLoading = true;
            cmbLevelFilter.SelectedIndex = 0;
            _isLoading = false;

            LoadDataAndCharts();
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            if (_isLoading) return;
            LoadDataAndCharts();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDataAndCharts();
        }

        private void LoadDataAndCharts()
        {
            int? userIdFilter = chkOnlyMine.Checked ? _currentUser.Id : (int?)null;
            int? levelFilter = cmbLevelFilter.SelectedIndex > 0 ? cmbLevelFilter.SelectedIndex : (int?)null;
            bool onlyPassed = chkOnlyPassed.Checked;

            _loadedScores = DatabaseHelper.GetGameScores(userIdFilter, levelFilter, onlyPassed);

            dgvScores.DataSource = null;
            dgvScores.Columns.Clear();
            dgvScores.Columns.Add("Id", "ID");
            dgvScores.Columns.Add("Username", "Kullanıcı");
            dgvScores.Columns.Add("Level", "Seviye");
            dgvScores.Columns.Add("Category", "Kategori");
            dgvScores.Columns.Add("Correct", "Doğru");
            dgvScores.Columns.Add("Wrong", "Yanlış");
            dgvScores.Columns.Add("Accuracy", "Doğruluk (%)");
            dgvScores.Columns.Add("Wpm", "WPM");
            dgvScores.Columns.Add("Score", "Puan");
            dgvScores.Columns.Add("Passed", "Geçti mi?");
            dgvScores.Columns.Add("PlayedAt", "Tarih");

            dgvScores.Columns["Id"].FillWeight = 45;
            dgvScores.Columns["Level"].FillWeight = 55;
            dgvScores.Columns["Correct"].FillWeight = 55;
            dgvScores.Columns["Wrong"].FillWeight = 55;
            dgvScores.Columns["Score"].FillWeight = 65;
            dgvScores.Columns["PlayedAt"].FillWeight = 125;

            foreach (GameScore s in _loadedScores)
            {
                dgvScores.Rows.Add(
                    s.Id,
                    s.Username,
                    s.Level,
                    s.Category,
                    s.CorrectWords,
                    s.WrongWords,
                    s.Accuracy.ToString("F1"),
                    s.Wpm.ToString("F1"),
                    s.Score,
                    s.PassedLevel ? "Evet" : "Hayır",
                    s.PlayedAt.ToString("dd.MM.yyyy HH:mm"));
            }

            PopulateCharts();
        }

        private void PopulateCharts()
        {
            // 1. Grafik: Son 10 oyunun Puan ve WPM değişimi
            chartScores.Series.Clear();
            Series scoreSeries = new Series("Puan")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(37, 99, 235),
                IsValueShownAsLabel = true
            };
            Series wpmSeries = new Series("WPM (Hız)")
            {
                ChartType = SeriesChartType.Line,
                Color = Color.FromArgb(16, 185, 129),
                BorderWidth = 3,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 8
            };

            int takeCount = Math.Min(10, _loadedScores.Count);
            // Kronolojik sıra için sondan başa ekle
            for (int i = takeCount - 1; i >= 0; i--)
            {
                GameScore s = _loadedScores[i];
                string xLabel = $"#{s.Id}\n(S{s.Level})";
                scoreSeries.Points.AddXY(xLabel, s.Score);
                wpmSeries.Points.AddXY(xLabel, s.Wpm);
            }

            chartScores.Series.Add(scoreSeries);
            chartScores.Series.Add(wpmSeries);

            // 2. Grafik: Seviye bazlı oyun dağılımı (Pasta grafiği)
            chartLevels.Series.Clear();
            Series levelSeries = new Series("Seviyeler")
            {
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true
            };

            int[] levelCounts = new int[4];
            foreach (GameScore s in _loadedScores)
            {
                if (s.Level >= 1 && s.Level <= 3)
                {
                    levelCounts[s.Level]++;
                }
            }

            bool hasAny = false;
            for (int lvl = 1; lvl <= 3; lvl++)
            {
                if (levelCounts[lvl] > 0)
                {
                    levelSeries.Points.AddXY($"Seviye {lvl}", levelCounts[lvl]);
                    hasAny = true;
                }
            }

            if (!hasAny)
            {
                levelSeries.Points.AddXY("Henüz Oyun Yok", 1);
            }

            chartLevels.Series.Add(levelSeries);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvScores.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek için tablodan bir kayıt seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int scoreId = Convert.ToInt32(dgvScores.SelectedRows[0].Cells["Id"].Value);
            DialogResult answer = MessageBox.Show(
                $"ID #{scoreId} numaralı skor kaydı SQLite veritabanından kalıcı olarak silinecek.\nOnaylıyor musunuz?",
                "Kayıt Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer == DialogResult.Yes)
            {
                if (DatabaseHelper.DeleteGameScore(scoreId))
                {
                    FileManager.AppendLog($"SKOR SİLİNDİ: '{_currentUser.Username}' ID #{scoreId} kaydını sildi.");
                    LoadDataAndCharts();
                    MessageBox.Show("Kayıt başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (_loadedScores.Count == 0)
            {
                MessageBox.Show("Dışa aktarılacak skor kaydı bulunamadı.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Skor Tablosunu CSV Olarak Dışa Aktar";
                sfd.Filter = "CSV Dosyası (*.csv)|*.csv|Metin Dosyası (*.txt)|*.txt";
                sfd.FileName = $"SpeedType_Skorlar_{DateTime.Now:yyyyMMdd_HHmm}.csv";

                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        FileManager.ExportScoresToCsv(sfd.FileName, _loadedScores);
                        FileManager.AppendLog($"DIŞA AKTARIM: '{_currentUser.Username}' skorları '{sfd.FileName}' dosyasına aktardı.");
                        MessageBox.Show("Skorlar başarıyla dosyaya aktarıldı!", "Dışa Aktarım Tamamlandı",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Dosya yazılırken hata oluştu: " + ex.Message, "Hata",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnOpenLog_Click(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(FileManager.LogFilePath))
                {
                    FileManager.AppendLog("Log dosyası oluşturuldu.");
                }

                Process.Start(new ProcessStartInfo
                {
                    FileName = "notepad.exe",
                    Arguments = $"\"{FileManager.LogFilePath}\"",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Log dosyası açılamadı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

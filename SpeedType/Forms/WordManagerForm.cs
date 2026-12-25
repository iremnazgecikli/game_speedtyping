using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SpeedType.Data;
using SpeedType.Models;

namespace SpeedType.Forms
{
    public partial class WordManagerForm : Form
    {
        private readonly AppSettings _settings;
        private List<WordItem> _currentWords = new List<WordItem>();
        private bool _isLoading;

        public WordManagerForm(AppSettings settings)
        {
            InitializeComponent();
            _settings = settings ?? new AppSettings();
        }

        private void WordManagerForm_Load(object sender, EventArgs e)
        {
            BackColor = _settings.BackgroundColor;
            _isLoading = true;
            cmbCategory.SelectedIndex = 0;
            cmbFilterLevel.SelectedIndex = 0;
            _isLoading = false;

            LoadWords();
        }

        private void cmbFilterLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading) return;
            LoadWords();
        }

        private void LoadWords()
        {
            int? levelFilter = cmbFilterLevel.SelectedIndex > 0 ? cmbFilterLevel.SelectedIndex : (int?)null;
            _currentWords = DatabaseHelper.GetAllWords(levelFilter);

            dgvWords.Rows.Clear();
            dgvWords.Columns.Clear();
            dgvWords.Columns.Add("Id", "ID");
            dgvWords.Columns.Add("Text", "Kelime");
            dgvWords.Columns.Add("Level", "Seviye");
            dgvWords.Columns.Add("Category", "Kategori");

            dgvWords.Columns["Id"].FillWeight = 45;
            dgvWords.Columns["Level"].FillWeight = 65;
            dgvWords.Columns["Category"].FillWeight = 85;

            foreach (WordItem item in _currentWords)
            {
                dgvWords.Rows.Add(item.Id, item.Text, item.Level, item.Category);
            }

            lblCount.Text = $"Toplam: {_currentWords.Count} kelime";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string word = txtWord.Text.Trim();
            if (string.IsNullOrWhiteSpace(word))
            {
                MessageBox.Show("Lütfen eklemek istediğiniz kelimeyi yazın.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int level = dudLevel.SelectedIndex + 1;
            if (level < 1 || level > 3) level = 1;
            string category = cmbCategory.SelectedItem?.ToString() ?? "Günlük";

            if (DatabaseHelper.AddWord(word, level, category))
            {
                txtWord.Clear();
                txtWord.Focus();
                LoadWords();
                MessageBox.Show($"'{word}' kelimesi Seviye {level} ({category}) havuzuna eklendi.", "Eklendi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Bu kelime aynı seviyede zaten mevcut!", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvWords.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek için tablodan bir kelime seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int wordId = Convert.ToInt32(dgvWords.SelectedRows[0].Cells["Id"].Value);
            string wordText = dgvWords.SelectedRows[0].Cells["Text"].Value?.ToString();

            DialogResult answer = MessageBox.Show(
                $"'{wordText}' kelimesi SQLite veritabanından silinsin mi?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Yes && DatabaseHelper.DeleteWord(wordId))
            {
                LoadWords();
            }
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "TXT Dosyasından Kelime Listesi İçe Aktar";
                ofd.Filter = "Metin Dosyası (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*";

                if (ofd.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        int defaultLevel = dudLevel.SelectedIndex + 1;
                        if (defaultLevel < 1 || defaultLevel > 3) defaultLevel = 1;
                        string defaultCategory = cmbCategory.SelectedItem?.ToString() ?? "Günlük";

                        List<WordItem> imported = FileManager.ImportWordsFromTxt(ofd.FileName, defaultLevel, defaultCategory);
                        int addedCount = 0;
                        foreach (WordItem item in imported)
                        {
                            if (DatabaseHelper.AddWord(item.Text, item.Level, item.Category))
                            {
                                addedCount++;
                            }
                        }

                        LoadWords();
                        MessageBox.Show(
                            $"Dosyada {imported.Count} satır okundu.\n{addedCount} yeni kelime veritabanına eklendi.",
                            "İçe Aktarım Tamamlandı",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Dosya okunurken hata oluştu: " + ex.Message, "Hata",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (_currentWords.Count == 0)
            {
                MessageBox.Show("Dışa aktarılacak kelime bulunmuyor.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Kelime Havuzunu TXT Olarak Dışa Aktar";
                sfd.Filter = "Metin Dosyası (*.txt)|*.txt";
                sfd.FileName = "SpeedType_Kelimeler.txt";

                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        FileManager.ExportWordsToTxt(sfd.FileName, _currentWords);
                        MessageBox.Show("Kelimeler başarıyla dışa aktarıldı!", "Tamamlandı",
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

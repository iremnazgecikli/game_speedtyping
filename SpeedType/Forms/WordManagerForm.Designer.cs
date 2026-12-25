using System;
using System.Drawing;
using System.Windows.Forms;

namespace SpeedType.Forms
{
    partial class WordManagerForm
    {
        private System.ComponentModel.IContainer components = null;
        private GroupBox grpAdd;
        private Label lblWord;
        private TextBox txtWord;
        private Label lblLevel;
        private DomainUpDown dudLevel;
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnImport;
        private Button btnExport;

        private GroupBox grpList;
        private Label lblFilter;
        private ComboBox cmbFilterLevel;
        private DataGridView dgvWords;
        private Label lblCount;
        private Button btnClose;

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
            grpAdd = new GroupBox();
            lblWord = new Label();
            txtWord = new TextBox();
            lblLevel = new Label();
            dudLevel = new DomainUpDown();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            btnAdd = new Button();
            btnDelete = new Button();
            btnImport = new Button();
            btnExport = new Button();

            grpList = new GroupBox();
            lblFilter = new Label();
            cmbFilterLevel = new ComboBox();
            dgvWords = new DataGridView();
            lblCount = new Label();
            btnClose = new Button();

            grpAdd.SuspendLayout();
            grpList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWords).BeginInit();
            SuspendLayout();

            // grpAdd
            grpAdd.BackColor = Color.White;
            grpAdd.Controls.Add(lblWord);
            grpAdd.Controls.Add(txtWord);
            grpAdd.Controls.Add(lblLevel);
            grpAdd.Controls.Add(dudLevel);
            grpAdd.Controls.Add(lblCategory);
            grpAdd.Controls.Add(cmbCategory);
            grpAdd.Controls.Add(btnAdd);
            grpAdd.Controls.Add(btnDelete);
            grpAdd.Controls.Add(btnImport);
            grpAdd.Controls.Add(btnExport);
            grpAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpAdd.Location = new Point(16, 14);
            grpAdd.Size = new Size(728, 126);
            grpAdd.TabStop = false;
            grpAdd.Text = "Kelime Ekle / Dosyadan İçe-Dışa Aktar";

            lblWord.AutoSize = true;
            lblWord.Font = new Font("Segoe UI", 9F);
            lblWord.Location = new Point(18, 28);
            lblWord.Text = "Yeni Kelime:";

            txtWord.Font = new Font("Segoe UI", 10F);
            txtWord.Location = new Point(18, 48);
            txtWord.Size = new Size(216, 25);

            lblLevel.AutoSize = true;
            lblLevel.Font = new Font("Segoe UI", 9F);
            lblLevel.Location = new Point(250, 28);
            lblLevel.Text = "Seviye (DomainUpDown):";

            dudLevel.Font = new Font("Segoe UI", 9.5F);
            dudLevel.Items.Add("1 - Çırak");
            dudLevel.Items.Add("2 - Hızlı");
            dudLevel.Items.Add("3 - Efsane");
            dudLevel.Location = new Point(250, 48);
            dudLevel.ReadOnly = true;
            dudLevel.SelectedIndex = 0;
            dudLevel.Size = new Size(150, 24);

            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 9F);
            lblCategory.Location = new Point(418, 28);
            lblCategory.Text = "Kategori:";

            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Font = new Font("Segoe UI", 9.5F);
            cmbCategory.Items.AddRange(new object[] { "Günlük", "Bilişim" });
            cmbCategory.Location = new Point(418, 48);
            cmbCategory.Size = new Size(140, 24);

            btnAdd.BackColor = Color.FromArgb(37, 99, 235);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(576, 44);
            btnAdd.Size = new Size(134, 32);
            btnAdd.Text = "+ Kelime Ekle";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;

            btnDelete.BackColor = Color.FromArgb(220, 38, 38);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(18, 84);
            btnDelete.Size = new Size(150, 30);
            btnDelete.Text = "Seçili Kelimeyi Sil";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;

            btnImport.BackColor = Color.FromArgb(14, 165, 233);
            btnImport.Cursor = Cursors.Hand;
            btnImport.FlatAppearance.BorderSize = 0;
            btnImport.FlatStyle = FlatStyle.Flat;
            btnImport.ForeColor = Color.White;
            btnImport.Location = new Point(366, 84);
            btnImport.Size = new Size(170, 30);
            btnImport.Text = "TXT'den İçe Aktar";
            btnImport.UseVisualStyleBackColor = false;
            btnImport.Click += btnImport_Click;

            btnExport.BackColor = Color.FromArgb(16, 185, 129);
            btnExport.Cursor = Cursors.Hand;
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.ForeColor = Color.White;
            btnExport.Location = new Point(544, 84);
            btnExport.Size = new Size(166, 30);
            btnExport.Text = "TXT Olarak Dışa Aktar";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;

            // grpList
            grpList.BackColor = Color.White;
            grpList.Controls.Add(lblFilter);
            grpList.Controls.Add(cmbFilterLevel);
            grpList.Controls.Add(dgvWords);
            grpList.Controls.Add(lblCount);
            grpList.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpList.Location = new Point(16, 152);
            grpList.Size = new Size(728, 344);
            grpList.TabStop = false;
            grpList.Text = "SQLite Kelime Havuzu (WordBank)";

            lblFilter.AutoSize = true;
            lblFilter.Font = new Font("Segoe UI", 9F);
            lblFilter.Location = new Point(18, 28);
            lblFilter.Text = "Seviye Filtresi:";

            cmbFilterLevel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterLevel.Font = new Font("Segoe UI", 9F);
            cmbFilterLevel.Items.AddRange(new object[] { "Tümü", "Seviye 1", "Seviye 2", "Seviye 3" });
            cmbFilterLevel.Location = new Point(112, 24);
            cmbFilterLevel.Size = new Size(120, 23);
            cmbFilterLevel.SelectedIndexChanged += cmbFilterLevel_SelectedIndexChanged;

            lblCount.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblCount.ForeColor = Color.FromArgb(71, 85, 105);
            lblCount.Location = new Point(480, 28);
            lblCount.Size = new Size(230, 20);
            lblCount.TextAlign = ContentAlignment.MiddleRight;
            lblCount.Text = "Toplam: 0 kelime";

            dgvWords.AllowUserToAddRows = false;
            dgvWords.AllowUserToDeleteRows = false;
            dgvWords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWords.BackgroundColor = Color.FromArgb(248, 250, 252);
            dgvWords.Location = new Point(18, 56);
            dgvWords.MultiSelect = false;
            dgvWords.ReadOnly = true;
            dgvWords.RowHeadersVisible = false;
            dgvWords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWords.Size = new Size(692, 272);

            // btnClose
            btnClose.BackColor = Color.FromArgb(226, 232, 240);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClose.ForeColor = Color.FromArgb(51, 65, 85);
            btnClose.Location = new Point(614, 506);
            btnClose.Size = new Size(130, 34);
            btnClose.Text = "Kapat";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;

            // WordManagerForm
            AcceptButton = btnAdd;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 252);
            ClientSize = new Size(760, 554);
            Controls.Add(btnClose);
            Controls.Add(grpList);
            Controls.Add(grpAdd);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "WordManagerForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "SpeedType - Kelime Havuzu Yönetimi";
            Load += WordManagerForm_Load;

            grpAdd.ResumeLayout(false);
            grpAdd.PerformLayout();
            grpList.ResumeLayout(false);
            grpList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWords).EndInit();
            ResumeLayout(false);
        }
    }
}

using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace SpeedType.Forms
{
    partial class StatsForm
    {
        private System.ComponentModel.IContainer components = null;
        private GroupBox grpFilters;
        private Label lblLevelFilter;
        private ComboBox cmbLevelFilter;
        private CheckBox chkOnlyMine;
        private CheckBox chkOnlyPassed;
        private Button btnRefresh;
        private Button btnDelete;
        private Button btnExportCsv;
        private Button btnOpenLog;

        private GroupBox grpGrid;
        private DataGridView dgvScores;

        private GroupBox grpCharts;
        private Chart chartScores;
        private Chart chartLevels;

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
            ChartArea areaScores = new ChartArea("ScoresArea");
            Legend legendScores = new Legend("ScoresLegend");
            ChartArea areaLevels = new ChartArea("LevelsArea");
            Legend legendLevels = new Legend("LevelsLegend");

            grpFilters = new GroupBox();
            lblLevelFilter = new Label();
            cmbLevelFilter = new ComboBox();
            chkOnlyMine = new CheckBox();
            chkOnlyPassed = new CheckBox();
            btnRefresh = new Button();
            btnDelete = new Button();
            btnExportCsv = new Button();
            btnOpenLog = new Button();

            grpGrid = new GroupBox();
            dgvScores = new DataGridView();

            grpCharts = new GroupBox();
            chartScores = new Chart();
            chartLevels = new Chart();

            btnClose = new Button();

            grpFilters.SuspendLayout();
            grpGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvScores).BeginInit();
            grpCharts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartScores).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartLevels).BeginInit();
            SuspendLayout();

            // grpFilters
            grpFilters.BackColor = Color.White;
            grpFilters.Controls.Add(lblLevelFilter);
            grpFilters.Controls.Add(cmbLevelFilter);
            grpFilters.Controls.Add(chkOnlyMine);
            grpFilters.Controls.Add(chkOnlyPassed);
            grpFilters.Controls.Add(btnRefresh);
            grpFilters.Controls.Add(btnDelete);
            grpFilters.Controls.Add(btnExportCsv);
            grpFilters.Controls.Add(btnOpenLog);
            grpFilters.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpFilters.Location = new Point(16, 12);
            grpFilters.Size = new Size(1008, 70);
            grpFilters.TabStop = false;
            grpFilters.Text = "Filtreler ve İşlemler";

            lblLevelFilter.AutoSize = true;
            lblLevelFilter.Font = new Font("Segoe UI", 9F);
            lblLevelFilter.Location = new Point(16, 30);
            lblLevelFilter.Text = "Seviye:";

            cmbLevelFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLevelFilter.Font = new Font("Segoe UI", 9F);
            cmbLevelFilter.Items.AddRange(new object[] { "Tümü", "Seviye 1", "Seviye 2", "Seviye 3" });
            cmbLevelFilter.Location = new Point(66, 26);
            cmbLevelFilter.Size = new Size(110, 23);
            cmbLevelFilter.SelectedIndexChanged += FilterChanged;

            chkOnlyMine.AutoSize = true;
            chkOnlyMine.Checked = true;
            chkOnlyMine.Font = new Font("Segoe UI", 9F);
            chkOnlyMine.Location = new Point(194, 28);
            chkOnlyMine.Text = "Sadece Benim Oyunlarım";
            chkOnlyMine.CheckedChanged += FilterChanged;

            chkOnlyPassed.AutoSize = true;
            chkOnlyPassed.Font = new Font("Segoe UI", 9F);
            chkOnlyPassed.Location = new Point(368, 28);
            chkOnlyPassed.Text = "Sadece Geçilenler";
            chkOnlyPassed.CheckedChanged += FilterChanged;

            btnRefresh.BackColor = Color.FromArgb(37, 99, 235);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(526, 22);
            btnRefresh.Size = new Size(92, 34);
            btnRefresh.Text = "Yenile";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;

            btnDelete.BackColor = Color.FromArgb(220, 38, 38);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(626, 22);
            btnDelete.Size = new Size(122, 34);
            btnDelete.Text = "Seçili Kaydı Sil";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;

            btnExportCsv.BackColor = Color.FromArgb(16, 185, 129);
            btnExportCsv.Cursor = Cursors.Hand;
            btnExportCsv.FlatAppearance.BorderSize = 0;
            btnExportCsv.FlatStyle = FlatStyle.Flat;
            btnExportCsv.ForeColor = Color.White;
            btnExportCsv.Location = new Point(756, 22);
            btnExportCsv.Size = new Size(122, 34);
            btnExportCsv.Text = "CSV Dışa Aktar";
            btnExportCsv.UseVisualStyleBackColor = false;
            btnExportCsv.Click += btnExportCsv_Click;

            btnOpenLog.BackColor = Color.FromArgb(71, 85, 105);
            btnOpenLog.Cursor = Cursors.Hand;
            btnOpenLog.FlatAppearance.BorderSize = 0;
            btnOpenLog.FlatStyle = FlatStyle.Flat;
            btnOpenLog.ForeColor = Color.White;
            btnOpenLog.Location = new Point(886, 22);
            btnOpenLog.Size = new Size(106, 34);
            btnOpenLog.Text = "Log Aç";
            btnOpenLog.UseVisualStyleBackColor = false;
            btnOpenLog.Click += btnOpenLog_Click;

            // grpGrid
            grpGrid.BackColor = Color.White;
            grpGrid.Controls.Add(dgvScores);
            grpGrid.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpGrid.Location = new Point(16, 92);
            grpGrid.Size = new Size(1008, 240);
            grpGrid.TabStop = false;
            grpGrid.Text = "Oyun Skor Tablosu (SQLite -> DataGridView)";

            dgvScores.AllowUserToAddRows = false;
            dgvScores.AllowUserToDeleteRows = false;
            dgvScores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvScores.BackgroundColor = Color.FromArgb(248, 250, 252);
            dgvScores.Location = new Point(14, 24);
            dgvScores.MultiSelect = false;
            dgvScores.ReadOnly = true;
            dgvScores.RowHeadersVisible = false;
            dgvScores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvScores.Size = new Size(980, 202);

            // grpCharts
            grpCharts.BackColor = Color.White;
            grpCharts.Controls.Add(chartScores);
            grpCharts.Controls.Add(chartLevels);
            grpCharts.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpCharts.Location = new Point(16, 344);
            grpCharts.Size = new Size(1008, 290);
            grpCharts.TabStop = false;
            grpCharts.Text = "Performans Grafikleri (Chart)";

            // chartScores
            areaScores.AxisX.Title = "Oyun";
            areaScores.AxisY.Title = "Değer";
            areaScores.BackColor = Color.FromArgb(248, 250, 252);
            chartScores.ChartAreas.Add(areaScores);
            legendScores.Docking = Docking.Top;
            chartScores.Legends.Add(legendScores);
            chartScores.Location = new Point(14, 24);
            chartScores.Name = "chartScores";
            chartScores.Size = new Size(610, 250);
            chartScores.Titles.Add("Son Oyunların Puan ve Hız (WPM) Grafiği");

            // chartLevels
            areaLevels.BackColor = Color.FromArgb(248, 250, 252);
            chartLevels.ChartAreas.Add(areaLevels);
            legendLevels.Docking = Docking.Bottom;
            chartLevels.Legends.Add(legendLevels);
            chartLevels.Location = new Point(638, 24);
            chartLevels.Name = "chartLevels";
            chartLevels.Size = new Size(356, 250);
            chartLevels.Titles.Add("Seviye Bazlı Oyun Dağılımı");

            // btnClose
            btnClose.BackColor = Color.FromArgb(226, 232, 240);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClose.ForeColor = Color.FromArgb(51, 65, 85);
            btnClose.Location = new Point(884, 644);
            btnClose.Size = new Size(140, 34);
            btnClose.Text = "Kapat";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;

            // StatsForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 252);
            ClientSize = new Size(1040, 690);
            Controls.Add(btnClose);
            Controls.Add(grpCharts);
            Controls.Add(grpGrid);
            Controls.Add(grpFilters);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "StatsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "SpeedType - İstatistikler, Skor Tablosu ve Grafikler";
            Load += StatsForm_Load;

            grpFilters.ResumeLayout(false);
            grpFilters.PerformLayout();
            grpGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvScores).EndInit();
            grpCharts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartScores).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartLevels).EndInit();
            ResumeLayout(false);
        }
    }
}

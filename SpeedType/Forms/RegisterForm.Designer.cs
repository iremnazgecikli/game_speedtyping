using System;
using System.Drawing;
using System.Windows.Forms;

namespace SpeedType.Forms
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;
        private GroupBox grpRegister;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblConfirm;
        private TextBox txtConfirm;
        private Label lblBirthDate;
        private DateTimePicker dtpBirthDate;
        private Label lblSkill;
        private ComboBox cmbSkillLevel;
        private GroupBox grpAvatar;
        private PictureBox picAvatarPreview;
        private RadioButton rbBlue;
        private RadioButton rbGreen;
        private RadioButton rbPurple;
        private RadioButton rbOrange;
        private CheckBox chkTerms;
        private Button btnSave;
        private Button btnCancel;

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
            grpRegister = new GroupBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblConfirm = new Label();
            txtConfirm = new TextBox();
            lblBirthDate = new Label();
            dtpBirthDate = new DateTimePicker();
            lblSkill = new Label();
            cmbSkillLevel = new ComboBox();
            grpAvatar = new GroupBox();
            picAvatarPreview = new PictureBox();
            rbBlue = new RadioButton();
            rbGreen = new RadioButton();
            rbPurple = new RadioButton();
            rbOrange = new RadioButton();
            chkTerms = new CheckBox();
            btnSave = new Button();
            btnCancel = new Button();

            grpRegister.SuspendLayout();
            grpAvatar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAvatarPreview).BeginInit();
            SuspendLayout();

            // grpRegister
            grpRegister.BackColor = Color.White;
            grpRegister.Controls.Add(lblFullName);
            grpRegister.Controls.Add(txtFullName);
            grpRegister.Controls.Add(lblUsername);
            grpRegister.Controls.Add(txtUsername);
            grpRegister.Controls.Add(lblPassword);
            grpRegister.Controls.Add(txtPassword);
            grpRegister.Controls.Add(lblConfirm);
            grpRegister.Controls.Add(txtConfirm);
            grpRegister.Controls.Add(lblBirthDate);
            grpRegister.Controls.Add(dtpBirthDate);
            grpRegister.Controls.Add(lblSkill);
            grpRegister.Controls.Add(cmbSkillLevel);
            grpRegister.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpRegister.Location = new Point(20, 18);
            grpRegister.Name = "grpRegister";
            grpRegister.Size = new Size(340, 342);
            grpRegister.TabStop = false;
            grpRegister.Text = "Yeni Kullanıcı Bilgileri";

            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 9F);
            lblFullName.Location = new Point(20, 28);
            lblFullName.Text = "Ad Soyad:";

            txtFullName.Font = new Font("Segoe UI", 10F);
            txtFullName.Location = new Point(20, 48);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(298, 25);
            txtFullName.TabIndex = 0;
            txtFullName.TextChanged += AvatarInputsChanged;

            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 9F);
            lblUsername.Location = new Point(20, 82);
            lblUsername.Text = "Kullanıcı Adı:";

            txtUsername.Font = new Font("Segoe UI", 10F);
            txtUsername.Location = new Point(20, 102);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(298, 25);
            txtUsername.TabIndex = 1;
            txtUsername.TextChanged += AvatarInputsChanged;

            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9F);
            lblPassword.Location = new Point(20, 136);
            lblPassword.Text = "Şifre:";

            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(20, 156);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new Size(298, 25);
            txtPassword.TabIndex = 2;

            lblConfirm.AutoSize = true;
            lblConfirm.Font = new Font("Segoe UI", 9F);
            lblConfirm.Location = new Point(20, 190);
            lblConfirm.Text = "Şifre (Tekrar):";

            txtConfirm.Font = new Font("Segoe UI", 10F);
            txtConfirm.Location = new Point(20, 210);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.PasswordChar = '●';
            txtConfirm.Size = new Size(298, 25);
            txtConfirm.TabIndex = 3;

            lblBirthDate.AutoSize = true;
            lblBirthDate.Font = new Font("Segoe UI", 9F);
            lblBirthDate.Location = new Point(20, 244);
            lblBirthDate.Text = "Doğum Tarihi:";

            dtpBirthDate.Font = new Font("Segoe UI", 9.5F);
            dtpBirthDate.Format = DateTimePickerFormat.Short;
            dtpBirthDate.Location = new Point(20, 264);
            dtpBirthDate.MaxDate = DateTime.Today;
            dtpBirthDate.MinDate = new DateTime(1940, 1, 1);
            dtpBirthDate.Name = "dtpBirthDate";
            dtpBirthDate.Size = new Size(140, 24);
            dtpBirthDate.TabIndex = 4;
            dtpBirthDate.Value = new DateTime(2004, 1, 1);

            lblSkill.AutoSize = true;
            lblSkill.Font = new Font("Segoe UI", 9F);
            lblSkill.Location = new Point(176, 244);
            lblSkill.Text = "Yazma Deneyimi:";

            cmbSkillLevel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSkillLevel.Font = new Font("Segoe UI", 9.5F);
            cmbSkillLevel.Items.AddRange(new object[] { "Başlangıç", "Orta", "Hızlı", "Profesyonel" });
            cmbSkillLevel.Location = new Point(176, 264);
            cmbSkillLevel.Name = "cmbSkillLevel";
            cmbSkillLevel.Size = new Size(142, 24);
            cmbSkillLevel.TabIndex = 5;

            // grpAvatar
            grpAvatar.BackColor = Color.White;
            grpAvatar.Controls.Add(picAvatarPreview);
            grpAvatar.Controls.Add(rbBlue);
            grpAvatar.Controls.Add(rbGreen);
            grpAvatar.Controls.Add(rbPurple);
            grpAvatar.Controls.Add(rbOrange);
            grpAvatar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpAvatar.Location = new Point(376, 18);
            grpAvatar.Name = "grpAvatar";
            grpAvatar.Size = new Size(168, 342);
            grpAvatar.TabStop = false;
            grpAvatar.Text = "Profil Avatarı";

            picAvatarPreview.Location = new Point(32, 36);
            picAvatarPreview.Name = "picAvatarPreview";
            picAvatarPreview.Size = new Size(104, 104);
            picAvatarPreview.SizeMode = PictureBoxSizeMode.Zoom;
            picAvatarPreview.TabStop = false;

            rbBlue.AutoSize = true;
            rbBlue.Checked = true;
            rbBlue.Font = new Font("Segoe UI", 9.5F);
            rbBlue.Location = new Point(32, 165);
            rbBlue.Name = "rbBlue";
            rbBlue.Text = "Mavi";
            rbBlue.CheckedChanged += AvatarInputsChanged;

            rbGreen.AutoSize = true;
            rbGreen.Font = new Font("Segoe UI", 9.5F);
            rbGreen.Location = new Point(32, 198);
            rbGreen.Name = "rbGreen";
            rbGreen.Text = "Yeşil";
            rbGreen.CheckedChanged += AvatarInputsChanged;

            rbPurple.AutoSize = true;
            rbPurple.Font = new Font("Segoe UI", 9.5F);
            rbPurple.Location = new Point(32, 231);
            rbPurple.Name = "rbPurple";
            rbPurple.Text = "Mor";
            rbPurple.CheckedChanged += AvatarInputsChanged;

            rbOrange.AutoSize = true;
            rbOrange.Font = new Font("Segoe UI", 9.5F);
            rbOrange.Location = new Point(32, 264);
            rbOrange.Name = "rbOrange";
            rbOrange.Text = "Turuncu";
            rbOrange.CheckedChanged += AvatarInputsChanged;

            // chkTerms
            chkTerms.AutoSize = true;
            chkTerms.Font = new Font("Segoe UI", 9.25F);
            chkTerms.Location = new Point(22, 374);
            chkTerms.Name = "chkTerms";
            chkTerms.Size = new Size(330, 21);
            chkTerms.TabIndex = 6;
            chkTerms.Text = "Bilgilerimin yerel SQLite veritabanına kaydedilmesini onaylıyorum.";

            // btnSave
            btnSave.BackColor = Color.FromArgb(16, 185, 129);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(204, 408);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(165, 38);
            btnSave.TabIndex = 7;
            btnSave.Text = "Kayıt Tamamla";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;

            // btnCancel
            btnCancel.BackColor = Color.FromArgb(226, 232, 240);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.ForeColor = Color.FromArgb(51, 65, 85);
            btnCancel.Location = new Point(379, 408);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(165, 38);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "İptal";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;

            // RegisterForm
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 252);
            ClientSize = new Size(564, 464);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(chkTerms);
            Controls.Add(grpAvatar);
            Controls.Add(grpRegister);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "SpeedType - Yeni Kayıt";
            Load += RegisterForm_Load;

            grpRegister.ResumeLayout(false);
            grpRegister.PerformLayout();
            grpAvatar.ResumeLayout(false);
            grpAvatar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picAvatarPreview).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}

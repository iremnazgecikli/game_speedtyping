using System;
using System.Drawing;
using System.Windows.Forms;

namespace SpeedType.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private PictureBox picLogo;
        private Label lblTitle;
        private Label lblSubtitle;
        private GroupBox grpLogin;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private CheckBox chkShowPassword;
        private CheckBox chkRememberMe;
        private Button btnLogin;
        private Button btnRegister;
        private Label lblDemoHint;
        private Button btnExit;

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
            picLogo = new PictureBox();
            lblTitle = new Label();
            lblSubtitle = new Label();
            grpLogin = new GroupBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            chkShowPassword = new CheckBox();
            chkRememberMe = new CheckBox();
            btnLogin = new Button();
            btnRegister = new Button();
            lblDemoHint = new Label();
            btnExit = new Button();

            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            grpLogin.SuspendLayout();
            SuspendLayout();

            // picLogo
            picLogo.Location = new Point(193, 20);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(84, 84);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabStop = false;

            // lblTitle
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 58, 138);
            lblTitle.Location = new Point(25, 110);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(420, 38);
            lblTitle.Text = "SpeedType";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblSubtitle
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblSubtitle.Location = new Point(25, 148);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(420, 24);
            lblSubtitle.Text = "Hızlı Yazma Oyunu — Kullanıcı Girişi";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;

            // grpLogin
            grpLogin.BackColor = Color.White;
            grpLogin.Controls.Add(lblUsername);
            grpLogin.Controls.Add(txtUsername);
            grpLogin.Controls.Add(lblPassword);
            grpLogin.Controls.Add(txtPassword);
            grpLogin.Controls.Add(chkShowPassword);
            grpLogin.Controls.Add(chkRememberMe);
            grpLogin.Controls.Add(btnLogin);
            grpLogin.Controls.Add(btnRegister);
            grpLogin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpLogin.ForeColor = Color.FromArgb(30, 41, 59);
            grpLogin.Location = new Point(35, 185);
            grpLogin.Name = "grpLogin";
            grpLogin.Size = new Size(400, 235);
            grpLogin.TabStop = false;
            grpLogin.Text = "Hesap Bilgileri";

            // lblUsername
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 9.5F);
            lblUsername.Location = new Point(28, 34);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(88, 17);
            lblUsername.Text = "Kullanıcı Adı:";

            // txtUsername
            txtUsername.Font = new Font("Segoe UI", 10.5F);
            txtUsername.Location = new Point(28, 56);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(344, 26);
            txtUsername.TabIndex = 0;

            // lblPassword
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9.5F);
            lblPassword.Location = new Point(28, 92);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(40, 17);
            lblPassword.Text = "Şifre:";

            // txtPassword
            txtPassword.Font = new Font("Segoe UI", 10.5F);
            txtPassword.Location = new Point(28, 114);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new Size(344, 26);
            txtPassword.TabIndex = 1;

            // chkShowPassword
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 9F);
            chkShowPassword.Location = new Point(28, 148);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(105, 19);
            chkShowPassword.TabIndex = 2;
            chkShowPassword.Text = "Şifreyi Göster";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

            // chkRememberMe
            chkRememberMe.AutoSize = true;
            chkRememberMe.Font = new Font("Segoe UI", 9F);
            chkRememberMe.Location = new Point(250, 148);
            chkRememberMe.Name = "chkRememberMe";
            chkRememberMe.Size = new Size(97, 19);
            chkRememberMe.TabIndex = 3;
            chkRememberMe.Text = "Beni Hatırla";
            chkRememberMe.UseVisualStyleBackColor = true;

            // btnLogin
            btnLogin.BackColor = Color.FromArgb(37, 99, 235);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(28, 180);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(165, 38);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Giriş Yap";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;

            // btnRegister
            btnRegister.BackColor = Color.FromArgb(16, 185, 129);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(207, 180);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(165, 38);
            btnRegister.TabIndex = 5;
            btnRegister.Text = "Kayıt Ol";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;

            // lblDemoHint
            lblDemoHint.Font = new Font("Segoe UI", 8.75F, FontStyle.Italic);
            lblDemoHint.ForeColor = Color.FromArgb(100, 116, 139);
            lblDemoHint.Location = new Point(35, 428);
            lblDemoHint.Name = "lblDemoHint";
            lblDemoHint.Size = new Size(400, 22);
            lblDemoHint.Text = "Demo hesap -> Kullanıcı adı: demo | Şifre: 1234";
            lblDemoHint.TextAlign = ContentAlignment.MiddleCenter;

            // btnExit
            btnExit.BackColor = Color.FromArgb(226, 232, 240);
            btnExit.Cursor = Cursors.Hand;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 9F);
            btnExit.ForeColor = Color.FromArgb(51, 65, 85);
            btnExit.Location = new Point(185, 456);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 30);
            btnExit.TabIndex = 6;
            btnExit.Text = "Çıkış";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;

            // LoginForm
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 252);
            ClientSize = new Size(470, 502);
            Controls.Add(btnExit);
            Controls.Add(lblDemoHint);
            Controls.Add(grpLogin);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Controls.Add(picLogo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SpeedType - Giriş Ekranı";
            Load += LoginForm_Load;

            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            grpLogin.ResumeLayout(false);
            grpLogin.PerformLayout();
            ResumeLayout(false);
        }
    }
}

using System;
using System.Windows.Forms;
using SpeedType.Data;
using SpeedType.Models;

namespace SpeedType.Forms
{
    public partial class LoginForm : Form
    {
        private AppSettings _settings;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            picLogo.Image = AvatarHelper.CreateLogoBitmap(84, 84);
            _settings = FileManager.LoadSettings();

            if (!string.IsNullOrWhiteSpace(_settings.RememberedUsername))
            {
                txtUsername.Text = _settings.RememberedUsername;
                chkRememberMe.Checked = true;
                txtPassword.Focus();
            }
            else
            {
                txtUsername.Focus();
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '●';
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Lütfen kullanıcı adı ve şifre alanlarını doldurun.",
                    "Eksik Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            User user = DatabaseHelper.AuthenticateUser(username, password);
            if (user == null)
            {
                MessageBox.Show(
                    "Kullanıcı adı veya şifre hatalı!",
                    "Giriş Başarısız",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                txtPassword.SelectAll();
                txtPassword.Focus();
                return;
            }

            // Dosyalama: Beni Hatırla seçeneğini ayarlar.txt dosyasına kaydet
            _settings.RememberedUsername = chkRememberMe.Checked ? user.Username : string.Empty;
            FileManager.SaveSettings(_settings);
            FileManager.AppendLog($"GİRİŞ: '{user.Username}' sisteme giriş yaptı.");

            // Formlar arası veri alışverişi: User ve AppSettings nesneleri MainMenuForm'a aktarılır
            Hide();
            using (MainMenuForm menuForm = new MainMenuForm(user, _settings))
            {
                menuForm.ShowDialog();
            }

            // Menüden çıkış yapıldığında giriş ekranını yeniden göster
            _settings = FileManager.LoadSettings();
            txtPassword.Clear();
            Show();
            txtPassword.Focus();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (RegisterForm registerForm = new RegisterForm())
            {
                DialogResult result = registerForm.ShowDialog(this);
                if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(registerForm.RegisteredUsername))
                {
                    // Formlar arası veri dönüşü: Kayıt ekranından gelen kullanıcı adı kutuya yazılır
                    txtUsername.Text = registerForm.RegisteredUsername;
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(
                "Uygulamadan çıkmak istediğinize emin misiniz?",
                "Çıkış Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}

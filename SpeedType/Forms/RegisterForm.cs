using System;
using System.Windows.Forms;
using SpeedType.Data;
using SpeedType.Models;

namespace SpeedType.Forms
{
    public partial class RegisterForm : Form
    {
        public string RegisteredUsername { get; private set; }

        public RegisterForm()
        {
            InitializeComponent();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            cmbSkillLevel.SelectedIndex = 0;
            UpdateAvatarPreview();
        }

        private void AvatarInputsChanged(object sender, EventArgs e)
        {
            UpdateAvatarPreview();
        }

        private string GetSelectedAvatarColor()
        {
            if (rbGreen.Checked) return "Yeşil";
            if (rbPurple.Checked) return "Mor";
            if (rbOrange.Checked) return "Turuncu";
            return "Mavi";
        }

        private void UpdateAvatarPreview()
        {
            string labelText = !string.IsNullOrWhiteSpace(txtFullName.Text)
                ? txtFullName.Text
                : (!string.IsNullOrWhiteSpace(txtUsername.Text) ? txtUsername.Text : "ST");

            if (picAvatarPreview.Image != null)
            {
                picAvatarPreview.Image.Dispose();
            }
            picAvatarPreview.Image = AvatarHelper.CreateAvatarBitmap(labelText, GetSelectedAvatarColor(), 104);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirm.Text;

            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Ad Soyad ve Kullanıcı Adı boş bırakılamaz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (username.Length < 3)
            {
                MessageBox.Show("Kullanıcı adı en az 3 karakter olmalıdır.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password.Length < 4)
            {
                MessageBox.Show("Şifre en az 4 karakter olmalıdır.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Girilen şifreler birbiriyle eşleşmiyor!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!chkTerms.Checked)
            {
                MessageBox.Show("Lütfen kayıt onay kutusunu işaretleyin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            User newUser = new User
            {
                FullName = fullName,
                Username = username,
                BirthDate = dtpBirthDate.Value.Date,
                SkillLevel = cmbSkillLevel.SelectedItem?.ToString() ?? "Başlangıç",
                AvatarColor = GetSelectedAvatarColor(),
                MaxUnlockedLevel = 1
            };

            if (!DatabaseHelper.RegisterUser(newUser, password, out string error))
            {
                MessageBox.Show(error, "Kayıt Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FileManager.AppendLog($"KAYIT: Yeni kullanıcı oluşturuldu -> '{newUser.Username}' ({newUser.SkillLevel}).");

            RegisteredUsername = newUser.Username;
            MessageBox.Show(
                $"Tebrikler {newUser.FullName}! Hesabınız oluşturuldu.\nŞimdi giriş yapabilirsiniz.",
                "Kayıt Başarılı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}

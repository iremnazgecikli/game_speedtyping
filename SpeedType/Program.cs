using System;
using System.Windows.Forms;
using SpeedType.Data;
using SpeedType.Forms;

namespace SpeedType
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                // Uygulama açılırken SQLite veritabanını ve varsayılan kelimeleri hazırla
                DatabaseHelper.InitializeDatabase();
                FileManager.EnsureDataDirectory();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Veritabanı başlatılırken bir hata oluştu:\n" + ex.Message,
                    "SpeedType - Başlatma Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new LoginForm());
        }
    }
}

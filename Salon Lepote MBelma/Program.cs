using System;
using System.IO;
using System.Windows.Forms;

namespace Salon_Lepote_MBelma
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var configPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SalonLepoteMBelma", "mysql.json");

            try
            {
                using var conn = MysqlPodešavanja.CreateConnection();
                conn.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Aplikacija ne može da se poveže sa MariaDB bazom (salon_lepote_mbelma).\n" +
                    "Proverite da li MariaDB/MySQL servis u XAMPP-u radi i podešavanja u:\n" +
                    configPath + "\n\n" + ex.GetBaseException().Message,
                    "MariaDB veza nije dostupna", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new FrmDobrodosli());
        }
    }
}
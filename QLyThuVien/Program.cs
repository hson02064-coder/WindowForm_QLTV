using QLyThuVien.Helper;
using System;
using System.Windows.Forms;

namespace QLyThuVien
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Ensure database and tables exist before opening forms
            DatabaseHelper.EnsureDatabaseAndSchema();
            Application.Run(new frmMain());
        }
    }
}

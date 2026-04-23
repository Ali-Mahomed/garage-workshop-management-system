using System;
using System.Windows.Forms;

namespace GarageWorkshopManagementSystem
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            AppData.LoadAllData();
            Application.Run(new LoginForm());
        }
    }
}

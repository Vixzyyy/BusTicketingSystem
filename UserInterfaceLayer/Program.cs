using UserInterfaceLayer.KioskApplication.Forms;
using UserInterfaceLayer.StaffApplication.AdminForms;
using UserInterfaceLayer.StaffApplication.Forms;

namespace UserInterfaceLayer
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            StaffLoginForm loadform = new StaffLoginForm();
            loadform.Show();

            System.Windows.Forms.Application.Run(new LandingForm());
        }
    }
}
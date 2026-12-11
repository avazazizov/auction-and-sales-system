using Auction_and_Sales_System.Services;
using Auction_and_Sales_System.Forms;

namespace Auction_and_Sales_System
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            AuthService.EnsureAdmin();
            DemoData.Seed();

            using var login = new LoginForm();
            if (login.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new MainForm()); 
            }
        }
    }
}
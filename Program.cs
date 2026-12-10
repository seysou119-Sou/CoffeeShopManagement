using CoffeeShopManagement.Data;
using CoffeeShopManagement.Forms;

namespace CoffeeShopManagement
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                DatabaseInitializer.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database initialization failed:\n\n{ex.Message}",
                    "Startup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using var login = new LoginForm();
            if (login.ShowDialog() != DialogResult.OK || login.CurrentUser == null)
                return;

            Application.Run(new MainForm(login.CurrentUser));
        }
    }
}
using System;
using System.Windows.Forms;
using DryCleaningSystem.Forms;

namespace DryCleaningSystem
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                using (var loginForm = new LoginForm())
                {
                    if (loginForm.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }
                }

                using (var mainForm = new MainForm(AppSession.User))
                {
                    Application.Run(mainForm);

                    if (!mainForm.LogoutRequested)
                    {
                        return;
                    }
                }
            }
        }
    }
}

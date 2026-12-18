using System;
using System.Windows.Forms;
using AutoCare.Forms;

namespace AutoCare
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (SplashForm splash = new SplashForm())
            {
                splash.ShowDialog();
            }

            Application.Run(new LoginForm());
        }
    }
}
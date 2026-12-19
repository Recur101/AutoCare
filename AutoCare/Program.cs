using System;
using System.Threading;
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
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += Application_ThreadException;

            using (SplashForm splash = new SplashForm())
            {
                splash.ShowDialog();
            }

            Application.Run(new LoginForm());
        }

        private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            MessageBox.Show(
                "Something went wrong:\n" + e.Exception.Message,
                "AutoCare",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
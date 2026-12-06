using System;
using System.Windows.Forms;

namespace frmboottosafemode
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // High DPI awareness is configured via app.manifest (dpiAwareness=PerMonitorV2).
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
using OOPLabs.Lab1;
using OOPLabs.Lab2;
using OOPLabs.Lab3;
using System;
using System.Windows.Forms;

namespace OOPLabs
{
    internal class Program
    {
        /// <summary>
        /// Main entry point for the application.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new FormLab3());
        }
    }
}

using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace DBUtils
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();


            //DataGridView dataGridView1 = new DataGridView();


            Application.Run(new Form1());
        }
    }
}
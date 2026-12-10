using System.Globalization;

namespace WinFormsApp1
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            var culturaCostaRica = CultureInfo.GetCultureInfo("es-CR");
            CultureInfo.DefaultThreadCurrentCulture = culturaCostaRica;
            CultureInfo.DefaultThreadCurrentUICulture = culturaCostaRica;

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
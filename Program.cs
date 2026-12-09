using Rozwojowa_Uprawa.src.Framework;

namespace Rozwojowa_Uprawa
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
            var settings = WindowSettings.Load();
            Loc.Load(settings.Language);
            Application.Run(new Form1(settings));
        }
    }
}
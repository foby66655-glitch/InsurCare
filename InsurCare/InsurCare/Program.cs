using System;
using System.Windows.Forms;
using InsurCare.Data;
using InsurCare.Forms;
using InsurCare.Services;

namespace InsurCare
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Завантаження налаштувань із XML перед створенням будь-якої форми
            var settings = SettingsService.Load();
            DbSettings.Apply(settings.Host, settings.Port, settings.Database,
                             settings.Username, settings.Password);

            Application.Run(new LoginForm());
        }
    }
}

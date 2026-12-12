using System;
using System.IO;
using System.Xml.Linq;

namespace InsurCare.Services
{
    /// <summary>
    /// Збереження користувацьких налаштувань інтерфейсу та підключення у XML-файл.
    /// Файл розташовано в %AppData%/InsurCare/settings.xml.
    /// </summary>
    public static class SettingsService
    {
        private static string AppDataDir =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "InsurCare");

        public static string FilePath => Path.Combine(AppDataDir, "settings.xml");

        public class AppSettings
        {
            public string Theme { get; set; } = "Light";
            public string Host { get; set; } = "127.0.0.1";
            public int Port { get; set; } = 3306;
            public string Database { get; set; } = "insurcare";
            public string Username { get; set; } = "root";
            public string Password { get; set; } = "";
            public string LastUser { get; set; } = "";
        }

        public static AppSettings Load()
        {
            var result = new AppSettings();
            if (!File.Exists(FilePath)) return result;
            try
            {
                XDocument doc = XDocument.Load(FilePath);
                XElement root = doc.Root;
                if (root == null) return result;

                result.Theme = Value(root, "Theme", result.Theme);
                result.Host = Value(root, "Host", result.Host);
                if (result.Host == "localhost") result.Host = "127.0.0.1";
                result.Database = Value(root, "Database", result.Database);
                result.Username = Value(root, "Username", result.Username);
                result.Password = Value(root, "Password", result.Password);
                result.LastUser = Value(root, "LastUser", result.LastUser);
                int port;
                if (int.TryParse(Value(root, "Port", "3306"), out port)) result.Port = port;
            }
            catch (Exception)
            {
                // Пошкоджений файл налаштувань — повертаємо значення за замовчуванням.
            }
            return result;
        }

        public static void Save(AppSettings settings)
        {
            if (settings == null) throw new ArgumentNullException(nameof(settings));
            Directory.CreateDirectory(AppDataDir);
            var doc = new XDocument(
                new XElement("InsurCareSettings",
                    new XElement("Theme", settings.Theme),
                    new XElement("Host", settings.Host),
                    new XElement("Port", settings.Port.ToString()),
                    new XElement("Database", settings.Database),
                    new XElement("Username", settings.Username),
                    new XElement("Password", settings.Password),
                    new XElement("LastUser", settings.LastUser)));
            doc.Save(FilePath);
        }

        private static string Value(XElement root, string name, string fallback)
        {
            XElement el = root.Element(name);
            return el != null && !string.IsNullOrWhiteSpace(el.Value) ? el.Value : fallback;
        }
    }
}

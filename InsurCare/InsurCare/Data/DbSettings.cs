namespace InsurCare.Data
{
    /// <summary>
    /// Перший допоміжний клас — зберігає основні параметри підключення до бази даних.
    /// Значення завантажуються з XML-файлу налаштувань (див. SettingsService).
    /// </summary>
    public static class DbSettings
    {
        public static string Host { get; set; } = "127.0.0.1";
        public static int Port { get; set; } = 3306;
        public static string Database { get; set; } = "insurcare";
        public static string Username { get; set; } = "root";
        public static string Password { get; set; } = "";

        public static void Apply(string host, int port, string database, string username, string password)
        {
            Host = string.IsNullOrWhiteSpace(host) ? "127.0.0.1" : host;
            // MySQL 8 у Windows зазвичай слухає IPv4 (127.0.0.1), а 'localhost'
            // може резолвитися у IPv6 ::1 — це найчастіша причина помилки підключення.
            if (Host == "localhost") Host = "127.0.0.1";
            Port = port <= 0 ? 3306 : port;
            Database = string.IsNullOrWhiteSpace(database) ? "insurcare" : database;
            Username = string.IsNullOrWhiteSpace(username) ? "root" : username;
            Password = password ?? string.Empty;
        }
    }
}

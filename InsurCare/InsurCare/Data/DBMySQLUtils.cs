using MySql.Data.MySqlClient;

namespace InsurCare.Data
{
    /// <summary>
    /// Другий допоміжний клас — формує рядок підключення та створює MySqlConnection.
    /// </summary>
    public static class DBMySQLUtils
    {
        public static string BuildConnectionString(string host, int port, string database,
                                                    string username, string password)
        {
            return "Server=" + host + ";" +
                   "Port=" + port + ";" +
                   "Database=" + database + ";" +
                   "Uid=" + username + ";" +
                   "Pwd=" + password + ";" +
                   "CharSet=utf8mb4;" +
                   "Connect Timeout=5;" +
                   "SslMode=none;";
        }

        public static MySqlConnection GetDBConnection(string host, int port, string database,
                                                       string username, string password)
        {
            return new MySqlConnection(BuildConnectionString(host, port, database, username, password));
        }
    }
}

using MySql.Data.MySqlClient;

namespace InsurCare.Data
{
    /// <summary>
    /// Фасадний клас підключення: бере параметри з DbSettings і повертає готове з'єднання.
    /// Використовується всіма формами та репозитарієм.
    /// </summary>
    public static class DBUtils
    {
        public static MySqlConnection GetDBConnection()
        {
            return DBMySQLUtils.GetDBConnection(
                DbSettings.Host,
                DbSettings.Port,
                DbSettings.Database,
                DbSettings.Username,
                DbSettings.Password);
        }

        public static bool IsAvailable(out string error)
        {
            error = string.Empty;
            try
            {
                using (var conn = GetDBConnection())
                {
                    conn.Open();
                    return conn.State == System.Data.ConnectionState.Open;
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
    }
}

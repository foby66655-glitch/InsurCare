using System;
using System.Collections.Generic;
using System.Text;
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

        /// <summary>
        /// Діагностика підключення: перевіряє поточний хост, а також 127.0.0.1 і localhost.
        /// Повертає зрозумілі користувачеві поради замість "Unable to connect...".
        /// </summary>
        public static string DescribeProblem()
        {
            var variants = new List<string> { DbSettings.Host, "127.0.0.1", "localhost" };
            var checkedHosts = new HashSet<string>();
            var sb = new StringBuilder();
            sb.AppendLine("Параметри: сервер = " + DbSettings.Host + ", порт = " + DbSettings.Port +
                          ", база = " + DbSettings.Database + ", користувач = " + DbSettings.Username);
            foreach (string host in variants)
            {
                if (!checkedHosts.Add(host)) continue;
                try
                {
                    using (var conn = DBMySQLUtils.GetDBConnection(
                        host, DbSettings.Port, DbSettings.Database,
                        DbSettings.Username, DbSettings.Password))
                    {
                        conn.Open();
                        sb.AppendLine("[OK] " + host + ":" + DbSettings.Port + " — підключення успішне");
                    }
                }
                catch (Exception ex)
                {
                    sb.AppendLine("[✗] " + host + ":" + DbSettings.Port + " — " + ex.Message);
                }
            }
            sb.AppendLine();
            sb.AppendLine("Найчастіші причини:");
            sb.AppendLine("1. Служба MySQL не запущена (Windows: net start MySQL80).");
            sb.AppendLine("2. MySQL слухає інший порт (часто 3307) — перевірте netstat -ano | findstr 3306.");
            sb.AppendLine("3. Неправильний пароль користувача БД (установлюється при інсталяції MySQL).");
            sb.AppendLine("4. База insurcare не створена — виконайте database/schema.sql.");
            return sb.ToString();
        }
    }
}

using System;
using InsurCare.Data;
using MySql.Data.MySqlClient;

namespace InsurCare.Services
{
    /// <summary>
    /// Антифрод-аналіз: перевіряє історію виплат клієнта.
    /// Перевищення норми => блокування поліса або надбавка +200 % до тарифу.
    /// </summary>
    public static class AntiFraudService
    {
        /// <summary>Гранична кількість виплат за 12 місяців.</summary>
        public const int PayoutLimit = 3;

        public static int GetPayoutCount(int clientId, int months = 12)
        {
            using (var conn = DBUtils.GetDBConnection())
            {
                conn.Open();
                const string sql =
                    "SELECT COUNT(*) FROM payouts " +
                    "WHERE client_id = @clientId AND payout_date >= DATE_SUB(CURDATE(), INTERVAL @months MONTH)";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@clientId", clientId);
                    cmd.Parameters.AddWithValue("@months", months);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static bool IsSuspicious(int clientId)
        {
            return GetPayoutCount(clientId) > PayoutLimit;
        }

        /// <summary>Повертає причину блокування або порожній рядок.</summary>
        public static string Check(int clientId)
        {
            int count = GetPayoutCount(clientId);
            return count > PayoutLimit
                ? $"Клієнт має {count} виплат за останні 12 місяців (норма — {PayoutLimit}). " +
                  "Видачу нового поліса заблоковано, застосовано надбавку 200 %."
                : string.Empty;
        }

        /// <summary>Блокує поліс у базі даних.</summary>
        public static void BlockPolicy(int policyId)
        {
            using (var conn = DBUtils.GetDBConnection())
            {
                conn.Open();
                const string sql = "UPDATE policies SET status = 'blocked' WHERE id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", policyId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}

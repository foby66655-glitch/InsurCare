using System;
using System.Collections.Generic;
using System.Data;
using InsurCare.Models;
using MySql.Data.MySqlClient;

namespace InsurCare.Data
{
    /// <summary>
    /// Репозитарій — реалізація операцій виведення, додавання, редагування та видалення записів.
    /// </summary>
    public static class Repository
    {
        // ---------- Клієнти ----------
        public static DataTable GetClients()
        {
            return Query("SELECT id, full_name, birth_date, region, vin, phone FROM clients ORDER BY full_name");
        }

        // ---------- Поліси (CRUD) ----------
        public static DataTable GetPolicies()
        {
            return Query(
                "SELECT p.id, p.number, p.client_id, c.full_name AS client_name, p.type, p.premium, " +
                "p.start_date, p.end_date, p.status " +
                "FROM policies p INNER JOIN clients c ON c.id = p.client_id ORDER BY p.number");
        }

        public static int AddPolicy(Policy p)
        {
            const string sql =
                "INSERT INTO policies (number, client_id, type, base_rate, coefficient, " +
                "premium, franchise, start_date, end_date, status) " +
                "VALUES (@number, @clientId, @type, @baseRate, @coefficient, @premium, " +
                "@franchise, @startDate, @endDate, @status); SELECT LAST_INSERT_ID();";
            using (var conn = DBUtils.GetDBConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@number", p.Number);
                    cmd.Parameters.AddWithValue("@clientId", p.ClientId);
                    cmd.Parameters.AddWithValue("@type", p.Type);
                    cmd.Parameters.AddWithValue("@baseRate", p.BaseRate);
                    cmd.Parameters.AddWithValue("@coefficient", p.Coefficient);
                    cmd.Parameters.AddWithValue("@premium", p.Premium);
                    cmd.Parameters.AddWithValue("@franchise", p.Franchise);
                    cmd.Parameters.AddWithValue("@startDate", p.StartDate.Date);
                    cmd.Parameters.AddWithValue("@endDate", p.EndDate.Date);
                    cmd.Parameters.AddWithValue("@status", string.IsNullOrEmpty(p.Status) ? "active" : p.Status);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static void UpdatePolicyStatus(int id, string status)
        {
            Execute("UPDATE policies SET status = @status WHERE id = @id",
                new MySqlParameter("@status", status), new MySqlParameter("@id", id));
        }

        /// <summary>Кількість страхових випадків, пов'язаних із полісом.</summary>
        public static int GetPolicyClaimCount(int id)
        {
            using (var conn = DBUtils.GetDBConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand(
                    "SELECT COUNT(*) FROM claims WHERE policy_id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// Видалення поліса разом із залежними записами (клейми, фото, виплати)
        /// в одній транзакції — інакше зовнішні ключі забороняють видалення.
        /// </summary>
        public static void DeletePolicy(int id)
        {
            using (var conn = DBUtils.GetDBConnection())
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        RunInTran(tran, conn,
                            "DELETE py FROM payouts py INNER JOIN claims c ON c.id = py.claim_id " +
                            "WHERE c.policy_id = @id", id);
                        RunInTran(tran, conn,
                            "DELETE ph FROM claim_photos ph INNER JOIN claims c ON c.id = ph.claim_id " +
                            "WHERE c.policy_id = @id", id);
                        RunInTran(tran, conn, "DELETE FROM claims WHERE policy_id = @id", id);
                        RunInTran(tran, conn, "DELETE FROM policies WHERE id = @id", id);
                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        // ---------- Страхові випадки (CRUD) ----------
        public static DataTable GetClaims()
        {
            return Query(
                "SELECT cl.id, p.number AS policy_number, c.full_name AS client_name, " +
                "cl.accident_date, cl.status, cl.payout_amount " +
                "FROM claims cl " +
                "INNER JOIN policies p ON p.id = cl.policy_id " +
                "INNER JOIN clients c ON c.id = cl.client_id ORDER BY cl.accident_date DESC");
        }

        public static int AddClaim(Claim claim)
        {
            const string sql =
                "INSERT INTO claims (policy_id, client_id, accident_date, description, status) " +
                "VALUES (@policyId, @clientId, @date, @description, 'new'); SELECT LAST_INSERT_ID();";
            using (var conn = DBUtils.GetDBConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@policyId", claim.PolicyId);
                    cmd.Parameters.AddWithValue("@clientId", claim.ClientId);
                    cmd.Parameters.AddWithValue("@date", claim.AccidentDate.Date);
                    cmd.Parameters.AddWithValue("@description", claim.Description ?? "");
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        /// <summary>Редагування висновку експерта (RichTextBox) та суми відшкодування.</summary>
        public static void UpdateClaim(int id, string conclusion, decimal payout, string status)
        {
            Execute(
                "UPDATE claims SET conclusion = @conclusion, payout_amount = @payout, status = @status WHERE id = @id",
                new MySqlParameter("@conclusion", conclusion ?? ""),
                new MySqlParameter("@payout", payout),
                new MySqlParameter("@status", status),
                new MySqlParameter("@id", id));
        }

        /// <summary>Видалення випадку разом із фото та виплатами в одній транзакції.</summary>
        public static void DeleteClaim(int id)
        {
            using (var conn = DBUtils.GetDBConnection())
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        RunInTran(tran, conn, "DELETE FROM payouts WHERE claim_id = @id", id);
                        RunInTran(tran, conn, "DELETE FROM claim_photos WHERE claim_id = @id", id);
                        RunInTran(tran, conn, "DELETE FROM claims WHERE id = @id", id);
                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        private static void RunInTran(MySqlTransaction tran, MySqlConnection conn, string sql, int id)
        {
            using (var cmd = new MySqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public static Claim GetClaim(int id)
        {
            Claim result = null;
            using (var conn = DBUtils.GetDBConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand(
                    "SELECT id, policy_id, client_id, accident_date, description, conclusion, status, payout_amount " +
                    "FROM claims WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            result = new Claim
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                PolicyId = Convert.ToInt32(reader["policy_id"]),
                                ClientId = Convert.ToInt32(reader["client_id"]),
                                AccidentDate = Convert.ToDateTime(reader["accident_date"]),
                                Description = reader["description"].ToString(),
                                Conclusion = reader["conclusion"].ToString(),
                                Status = reader["status"].ToString(),
                                PayoutAmount = Convert.ToDecimal(reader["payout_amount"])
                            };
                        }
                    }
                }
            }
            return result;
        }

        // ---------- Фотографії пошкоджень (BLOB) ----------
        public static List<byte[]> GetPhotos(int claimId)
        {
            var list = new List<byte[]>();
            using (var conn = DBUtils.GetDBConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand("SELECT photo FROM claim_photos WHERE claim_id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", claimId);
                    using (var reader = cmd.ExecuteReader())
                        while (reader.Read())
                            list.Add((byte[])reader["photo"]);
                }
            }
            return list;
        }

        public static void AddPhoto(int claimId, byte[] data, string caption)
        {
            if (data == null || data.Length == 0) throw new ArgumentException("Порожнє зображення", nameof(data));
            if (data.Length > 16 * 1024 * 1024)
                throw new ArgumentException("Зображення занадто велике (макс. 16 МБ)", nameof(data));
            using (var conn = DBUtils.GetDBConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand(
                    "INSERT INTO claim_photos (claim_id, caption, photo) VALUES (@id, @caption, @photo)", conn))
                {
                    cmd.Parameters.AddWithValue("@id", claimId);
                    cmd.Parameters.AddWithValue("@caption", caption ?? "");
                    cmd.Parameters.AddWithValue("@photo", data);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ---------- Авторизація ----------
        public static bool Authenticate(string login, string password, out string fullName)
        {
            fullName = "";
            using (var conn = DBUtils.GetDBConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand(
                    "SELECT full_name FROM users WHERE login = @login AND password = @password", conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@password", password);
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        fullName = result.ToString();
                        return true;
                    }
                }
            }
            return false;
        }

        private static DataTable Query(string sql)
        {
            var table = new DataTable();
            using (var conn = DBUtils.GetDBConnection())
            {
                conn.Open();
                using (var adapter = new MySqlDataAdapter(sql, conn))
                    adapter.Fill(table);
            }
            return table;
        }

        private static void Execute(string sql, params MySqlParameter[] parameters)
        {
            using (var conn = DBUtils.GetDBConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddRange(parameters);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}

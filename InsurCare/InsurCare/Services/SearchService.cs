using System;
using System.Collections.Generic;
using System.Data;
using InsurCare.Data;
using MySql.Data.MySqlClient;

namespace InsurCare.Services
{
    /// <summary>
    /// Гнучкий пошук полісів за номером, ПІБ, VIN-кодом або датою.
    /// Усі значення передаються параметрами — захист від SQL-ін'єкцій.
    /// </summary>
    public static class SearchService
    {
        public class Criteria
        {
            public string Number { get; set; } = "";
            public string FullName { get; set; } = "";
            public string Vin { get; set; } = "";
            public DateTime? DateFrom { get; set; }
            public DateTime? DateTo { get; set; }
        }

        public static DataTable Search(Criteria c)
        {
            if (c == null) throw new ArgumentNullException(nameof(c));

            var conditions = new List<string>();
            var parameters = new List<MySqlParameter>();

            if (!string.IsNullOrWhiteSpace(c.Number))
            {
                conditions.Add("p.number LIKE @number");
                parameters.Add(new MySqlParameter("@number", "%" + c.Number.Trim() + "%"));
            }
            if (!string.IsNullOrWhiteSpace(c.FullName))
            {
                conditions.Add("c.full_name LIKE @fullName");
                parameters.Add(new MySqlParameter("@fullName", "%" + c.FullName.Trim() + "%"));
            }
            if (!string.IsNullOrWhiteSpace(c.Vin))
            {
                conditions.Add("c.vin LIKE @vin");
                parameters.Add(new MySqlParameter("@vin", "%" + c.Vin.Trim() + "%"));
            }
            if (c.DateFrom.HasValue)
            {
                conditions.Add("p.start_date >= @dateFrom");
                parameters.Add(new MySqlParameter("@dateFrom", c.DateFrom.Value.Date));
            }
            if (c.DateTo.HasValue)
            {
                conditions.Add("p.start_date <= @dateTo");
                parameters.Add(new MySqlParameter("@dateTo", c.DateTo.Value.Date));
            }

            string where = conditions.Count > 0 ? "WHERE " + string.Join(" AND ", conditions) : string.Empty;
            string sql =
                "SELECT p.number AS 'Номер поліса', c.full_name AS 'ПІБ клієнта', " +
                "c.vin AS 'VIN-код', p.type AS 'Тип', p.premium AS 'Премія', " +
                "p.start_date AS 'Дата початку', p.status AS 'Статус' " +
                "FROM policies p INNER JOIN clients c ON c.id = p.client_id " + where +
                " ORDER BY p.start_date DESC";

            var table = new DataTable();
            using (var conn = DBUtils.GetDBConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddRange(parameters.ToArray());
                    using (var adapter = new MySqlDataAdapter(cmd))
                        adapter.Fill(table);
                }
            }
            return table;
        }
    }
}

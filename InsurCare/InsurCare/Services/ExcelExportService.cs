using System;
using System.Data;
using System.IO;
using ClosedXML.Excel;
using InsurCare.Data;
using MySql.Data.MySqlClient;

namespace InsurCare.Services
{
    /// <summary>
    /// Експорт журналу виплат за місяць у формат Excel (.xlsx)
    /// із сортуванням за типами страхування.
    /// </summary>
    public static class ExcelExportService
    {
        public static DataTable GetPayouts(DateTime month, string typeFilter = "")
        {
            DateTime from = new DateTime(month.Year, month.Month, 1);
            DateTime to = from.AddMonths(1);

            string sql =
                "SELECT p.payout_date AS 'Дата виплати', c.full_name AS 'Клієнт', " +
                "p.type AS 'Тип страхування', p.amount AS 'Сума, грн' " +
                "FROM payouts p INNER JOIN clients c ON c.id = p.client_id " +
                "WHERE p.payout_date >= @from AND p.payout_date < @to";
            if (!string.IsNullOrWhiteSpace(typeFilter) && typeFilter != "Усі")
                sql += " AND p.type = @type";
            sql += " ORDER BY p.type, p.payout_date";

            var table = new DataTable();
            using (var conn = DBUtils.GetDBConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@from", from.Date);
                    cmd.Parameters.AddWithValue("@to", to.Date);
                    if (!string.IsNullOrWhiteSpace(typeFilter) && typeFilter != "Усі")
                        cmd.Parameters.AddWithValue("@type", typeFilter);
                    using (var adapter = new MySqlDataAdapter(cmd))
                        adapter.Fill(table);
                }
            }
            return table;
        }

        public static string Export(DateTime month, string typeFilter, string filePath)
        {
            DataTable data = GetPayouts(month, typeFilter);
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Не вказано шлях до файлу", nameof(filePath));

            using (var workbook = new XLWorkbook())
            {
                var sheet = workbook.AddWorksheet("Виплати");
                sheet.Cell(1, 1).Value = $"Журнал виплат за {month:MMMM yyyy}";
                sheet.Cell(1, 1).Style.Font.Bold = true;
                sheet.Cell(1, 1).Style.Font.FontSize = 14;
                sheet.Range(1, 1, 1, data.Columns.Count).Merge();

                for (int col = 0; col < data.Columns.Count; col++)
                {
                    sheet.Cell(3, col + 1).Value = data.Columns[col].ColumnName;
                    sheet.Cell(3, col + 1).Style.Font.Bold = true;
                    sheet.Cell(3, col + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
                }

                for (int row = 0; row < data.Rows.Count; row++)
                    for (int col = 0; col < data.Columns.Count; col++)
                        sheet.Cell(row + 4, col + 1).Value = data.Rows[row][col] == DBNull.Value
                            ? "" : data.Rows[row][col].ToString();

                sheet.Columns().AdjustToContents();
                workbook.SaveAs(filePath);
            }
            return filePath;
        }
    }
}

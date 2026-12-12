using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using InsurCare.Services;

namespace InsurCare.Forms
{
    /// <summary>Журнал виплат за місяць та експорт у Excel із сортуванням за типами.</summary>
    public class PayoutsControl : UserControl
    {
        private readonly DateTimePicker _month = new DateTimePicker();
        private readonly ComboBox _type = new ComboBox();
        private readonly DataGridView _grid = new DataGridView();
        private readonly Label _status = new Label();

        public PayoutsControl()
        {
            Dock = DockStyle.Fill;

            _month.Location = new Point(120, 28);
            _month.Size = new Size(180, 28);
            _month.Format = DateTimePickerFormat.Custom;
            _month.CustomFormat = "MMMM yyyy";

            _type.DropDownStyle = ComboBoxStyle.DropDownList;
            _type.Items.AddRange(new object[] { "Усі", "KASKO", "OSCPV", "MEDICAL" });
            _type.SelectedIndex = 0;
            _type.Location = new Point(360, 28);
            _type.Size = new Size(160, 28);

            var show = new Button { Text = "Показати", Location = new Point(560, 25), Size = new Size(120, 34) };
            show.Click += Show_Click;

            var export = new Button { Text = "Експорт у Excel", Location = new Point(700, 25), Size = new Size(160, 34) };
            export.Click += Export_Click;

            _status.Location = new Point(880, 30);
            _status.Size = new Size(200, 30);

            _grid.Location = new Point(20, 80);
            _grid.Dock = DockStyle.Fill;
            _grid.ReadOnly = true;
            _grid.AllowUserToAddRows = false;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            var top = new Panel { Dock = DockStyle.Top, Height = 75 };
            top.Controls.AddRange(new Control[]
            {
                new Label { Text = "Місяць:", Location = new Point(20, 31) }, _month,
                new Label { Text = "Тип:", Location = new Point(320, 31) }, _type,
                show, export, _status
            });
            Controls.Add(_grid);
            Controls.Add(top);

            ThemeHelper.Apply(this, SettingsService.Load().Theme);
            Show_Click(this, EventArgs.Empty);
        }

        private void Show_Click(object sender, EventArgs e)
        {
            try
            {
                var data = ExcelExportService.GetPayouts(_month.Value, _type.Text);
                _grid.DataSource = data;
                decimal total = 0;
                foreach (DataRow row in data.Rows)
                    total += Convert.ToDecimal(row["Сума, грн"]);
                _status.Text = $"Разом: {total:0.00} грн";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не вдалося завантажити виплати: " + ex.Message, "Помилка БД",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Export_Click(object sender, EventArgs e)
        {
            using (var dlg = new SaveFileDialog())
            {
                dlg.Filter = "Книга Excel|*.xlsx";
                dlg.FileName = $"Виплати_{_month.Value:yyyy-MM}.xlsx";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    ExcelExportService.Export(_month.Value, _type.Text, dlg.FileName);
                    MessageBox.Show("Журнал виплат успішно експортовано", "Готово",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка експорту: " + ex.Message, "Помилка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}

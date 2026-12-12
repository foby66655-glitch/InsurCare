using System;
using System.Drawing;
using System.Windows.Forms;
using InsurCare.Services;

namespace InsurCare.Forms
{
    /// <summary>Форма пошуку полісів за номером, ПІБ, VIN та датою.</summary>
    public class SearchControl : UserControl
    {
        private readonly TextBox _number = new TextBox();
        private readonly TextBox _name = new TextBox();
        private readonly TextBox _vin = new TextBox();
        private readonly DateTimePicker _from = new DateTimePicker();
        private readonly DateTimePicker _to = new DateTimePicker();
        private readonly CheckBox _useFrom = new CheckBox();
        private readonly CheckBox _useTo = new CheckBox();
        private readonly DataGridView _grid = new DataGridView();
        private readonly Label _status = new Label();

        public SearchControl()
        {
            Dock = DockStyle.Fill;

            _number.Location = new Point(130, 30); _number.Size = new Size(230, 28);
            _name.Location = new Point(130, 68); _name.Size = new Size(230, 28);
            _vin.Location = new Point(130, 106); _vin.Size = new Size(230, 28);
            _from.Location = new Point(130, 144); _from.Size = new Size(180, 28);
            _from.Format = DateTimePickerFormat.Short;
            _to.Location = new Point(420, 144); _to.Size = new Size(180, 28);
            _to.Format = DateTimePickerFormat.Short;
            _useFrom.Location = new Point(320, 146); _useFrom.Text = "з";
            _useTo.Location = new Point(610, 146); _useTo.Text = "по";

            var search = new Button { Text = "Пошук", Location = new Point(20, 190), Size = new Size(120, 34) };
            search.Click += Search_Click;
            var clear = new Button { Text = "Скинути", Location = new Point(155, 190), Size = new Size(120, 34) };
            clear.Click += (s, e) => { _number.Clear(); _name.Clear(); _vin.Clear(); _status.Text = ""; _grid.DataSource = null; };

            _status.Location = new Point(300, 196); _status.Size = new Size(400, 30);

            _grid.Location = new Point(20, 240);
            _grid.Dock = DockStyle.Fill;
            _grid.ReadOnly = true;
            _grid.AllowUserToAddRows = false;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            var top = new Panel { Dock = DockStyle.Top, Height = 235 };
            top.Controls.AddRange(new Control[]
            {
                new Label { Text = "Номер поліса:", Location = new Point(20, 33) }, _number,
                new Label { Text = "ПІБ клієнта:", Location = new Point(20, 71) }, _name,
                new Label { Text = "VIN-код:", Location = new Point(20, 109) }, _vin,
                new Label { Text = "Дата оформлення:", Location = new Point(20, 147) },
                _useFrom, _from, _useTo, _to, search, clear, _status
            });

            Controls.Add(_grid);
            Controls.Add(top);
            ThemeHelper.Apply(this, SettingsService.Load().Theme);
        }

        private void Search_Click(object sender, EventArgs e)
        {
            var criteria = new SearchService.Criteria
            {
                Number = _number.Text,
                FullName = _name.Text,
                Vin = _vin.Text,
                DateFrom = _useFrom.Checked ? _from.Value.Date : (DateTime?)null,
                DateTo = _useTo.Checked ? _to.Value.Date : (DateTime?)null
            };
            try
            {
                var data = SearchService.Search(criteria);
                _grid.DataSource = data;
                _status.Text = data.Rows.Count == 0
                    ? "За вашим запитом нічого не знайдено"
                    : $"Знайдено записів: {data.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка пошуку: " + ex.Message, "Помилка БД",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

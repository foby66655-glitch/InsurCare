using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using InsurCare.Data;
using InsurCare.Models;
using InsurCare.Services;

namespace InsurCare.Forms
{
    /// <summary>Діалог оформлення поліса з калькулятором тарифів і перевіркою антифроду.</summary>
    public class PolicyEditorForm : Form
    {
        private readonly ComboBox _client = new ComboBox();
        private readonly ComboBox _type = new ComboBox();
        private readonly ComboBox _region = new ComboBox();
        private readonly NumericUpDown _age = new NumericUpDown();
        private readonly NumericUpDown _experience = new NumericUpDown();
        private readonly NumericUpDown _franchise = new NumericUpDown();
        private readonly TextBox _number = new TextBox();
        private readonly Label _result = new Label();
        private readonly Label _fraud = new Label();
        private DataTable _clients;

        public PolicyEditorForm()
        {
            Text = "Оформлення поліса — калькулятор тарифів";
            Size = new Size(560, 560);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;

            _type.DropDownStyle = ComboBoxStyle.DropDownList;
            _type.Items.AddRange(TariffCalculator.InsuranceTypes);
            _type.SelectedIndex = 0;
            _region.DropDownStyle = ComboBoxStyle.DropDownList;
            _region.Items.AddRange(new object[]
            {
                "Київська", "Харківська", "Одеська", "Дніпропетровська", "Львівська", "Інша"
            });
            _region.SelectedIndex = 0;

            _age.Minimum = 18; _age.Maximum = 100; _age.Value = 30;
            _experience.Minimum = 0; _experience.Maximum = 60; _experience.Value = 5;
            _franchise.Minimum = 0; _franchise.Maximum = 100000; _franchise.Value = 0;
            _franchise.Increment = 500;

            _clients = Repository.GetClients();
            _client.DropDownStyle = ComboBoxStyle.DropDownList;
            _client.DisplayMember = "full_name";
            _client.ValueMember = "id";
            _client.DataSource = _clients;

            int y = 45;
            AddRow("Клієнт:", _client, ref y, 120, 390);
            AddRow("Номер поліса:", _number, ref y, 120, 390);
            AddRow("Тип страхування:", _type, ref y, 120, 390);
            AddRow("Вік:", _age, ref y, 120, 150);
            AddRow("Стаж водіння (років):", _experience, ref y, 120, 150);
            AddRow("Регіон:", _region, ref y, 120, 390);
            AddRow("Франшиза, грн:", _franchise, ref y, 120, 150);

            var calc = new Button { Text = "Розрахувати", Location = new Point(120, y + 10), Size = new Size(140, 34) };
            calc.Click += Calc_Click;

            _result.Location = new Point(120, y + 55);
            _result.Size = new Size(390, 60);
            _result.Font = new Font("Times New Roman", 12, FontStyle.Bold);
            _fraud.Location = new Point(120, y + 120);
            _fraud.Size = new Size(390, 60);
            _fraud.ForeColor = Color.Firebrick;

            var save = new Button { Text = "Зберегти поліс", Location = new Point(280, y + 10), Size = new Size(160, 34) };
            save.Click += Save_Click;

            Controls.AddRange(new Control[] { calc, save, _result, _fraud });
            ThemeHelper.Apply(this, SettingsService.Load().Theme);
            _fraud.ForeColor = Color.Firebrick;

            if (_clients.Rows.Count == 0)
                MessageBox.Show("Спочатку додайте клієнтів у базу даних (testdata.sql)",
                    "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void AddRow(string label, Control control, ref int y, int x, int width)
        {
            var lb = new Label { Text = label, Location = new Point(20, y + 3), Size = new Size(95, 28) };
            control.Location = new Point(x, y);
            control.Size = new Size(width, 28);
            Controls.Add(lb);
            Controls.Add(control);
            y += 38;
        }

        private TariffResult CurrentResult()
        {
            var input = new TariffInput
            {
                Type = _type.Text,
                BaseRate = TariffCalculator.GetBaseRate(_type.Text),
                Age = (int)_age.Value,
                DrivingExperience = (int)_experience.Value,
                Region = _region.Text,
                Franchise = _franchise.Value
            };
            int clientId = Convert.ToInt32(_client.SelectedValue);
            bool suspicious = AntiFraudService.IsSuspicious(clientId);
            return TariffCalculator.Calculate(input, suspicious);
        }

        private void Calc_Click(object sender, EventArgs e)
        {
            try
            {
                var r = CurrentResult();
                _result.Text = $"Базовий тариф: {r.BaseRate:0.00} грн\n" +
                               $"Загальний коефіцієнт: {r.TotalCoefficient:0.000}\n" +
                               $"Премія: {r.Premium:0.00} грн";
                int clientId = Convert.ToInt32(_client.SelectedValue);
                _fraud.Text = AntiFraudService.Check(clientId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка розрахунку", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_number.Text))
            {
                MessageBox.Show("Введіть номер поліса", "Помилка вводу",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                var r = CurrentResult();
                int clientId = Convert.ToInt32(_client.SelectedValue);
                var policy = new Policy
                {
                    Number = _number.Text.Trim(),
                    ClientId = clientId,
                    Type = _type.Text,
                    BaseRate = r.BaseRate,
                    Coefficient = r.TotalCoefficient,
                    Premium = r.Premium,
                    Franchise = _franchise.Value,
                    StartDate = DateTime.Today,
                    EndDate = DateTime.Today.AddYears(1),
                    Status = r.FraudSurchargeApplied ? "blocked" : "active"
                };
                Repository.AddPolicy(policy);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не вдалося зберегти поліс: " + ex.Message, "Помилка БД",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

using System;
using System.Drawing;
using System.Windows.Forms;
using InsurCare.Data;
using InsurCare.Services;

namespace InsurCare.Forms
{
    /// <summary>Налаштування теми інтерфейсу та параметрів підключення до БД.</summary>
    public class SettingsControl : UserControl
    {
        private readonly ComboBox _theme = new ComboBox();
        private readonly TextBox _host = new TextBox();
        private readonly NumericUpDown _port = new NumericUpDown();
        private readonly TextBox _database = new TextBox();
        private readonly TextBox _user = new TextBox();
        private readonly TextBox _password = new TextBox();
        private readonly Label _path = new Label();

        public SettingsControl()
        {
            Dock = DockStyle.Fill;
            var s = SettingsService.Load();

            _theme.DropDownStyle = ComboBoxStyle.DropDownList;
            _theme.Items.AddRange(new object[] { "Light", "Dark", "Purple" });
            _theme.SelectedItem = s.Theme;

            _host.Text = s.Host;
            _port.Minimum = 1; _port.Maximum = 65535; _port.Value = s.Port;
            _database.Text = s.Database;
            _user.Text = s.Username;
            _password.Text = s.Password;

            int y = 40;
            AddRow("Тема оформлення:", _theme, ref y);
            AddRow("Сервер БД:", _host, ref y);
            AddRow("Порт:", _port, ref y);
            AddRow("База даних:", _database, ref y);
            AddRow("Користувач БД:", _user, ref y);
            AddRow("Пароль:", _password, ref y);

            var save = new Button { Text = "Зберегти налаштування", Location = new Point(200, y + 20), Size = new Size(220, 36) };
            save.Click += Save_Click;

            var test = new Button { Text = "Перевірити з'єднання", Location = new Point(440, y + 20), Size = new Size(200, 36) };
            test.Click += Test_Click;

            _path.Location = new Point(30, y + 80);
            _path.Size = new Size(700, 40);
            _path.Text = "Файл налаштувань: " + SettingsService.FilePath;

            Controls.AddRange(new Control[] { save, test, _path });
            ThemeHelper.Apply(this, s.Theme);
        }

        private void AddRow(string label, Control control, ref int y)
        {
            var lb = new Label { Text = label, Location = new Point(30, y + 3), Size = new Size(170, 28) };
            control.Location = new Point(210, y);
            control.Size = new Size(300, 28);
            if (control == _password) ((TextBox)control).UseSystemPasswordChar = true;
            Controls.Add(lb);
            Controls.Add(control);
            y += 40;
        }

        private SettingsService.AppSettings Collect()
        {
            return new SettingsService.AppSettings
            {
                Theme = _theme.Text,
                Host = _host.Text,
                Port = (int)_port.Value,
                Database = _database.Text,
                Username = _user.Text,
                Password = _password.Text
            };
        }

        private void Save_Click(object sender, EventArgs e)
        {
            try
            {
                var s = Collect();
                SettingsService.Save(s);
                DbSettings.Apply(s.Host, s.Port, s.Database, s.Username, s.Password);
                ThemeHelper.Apply(Parent?.Parent ?? this, s.Theme);
                MessageBox.Show("Налаштування збережено у XML-файл", "Готово",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка збереження: " + ex.Message, "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Test_Click(object sender, EventArgs e)
        {
            DbSettings.Apply(_host.Text, (int)_port.Value, _database.Text, _user.Text, _password.Text);
            string error;
            if (DBUtils.IsAvailable(out error))
                MessageBox.Show("Підключення до бази даних успішне", "Перевірка",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Немає підключення: " + error, "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

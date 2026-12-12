using System;
using System.Drawing;
using System.Windows.Forms;
using InsurCare.Data;
using InsurCare.Services;

namespace InsurCare.Forms
{
    /// <summary>
    /// Діалог налаштування підключення до MySQL. Доступний ще до авторизації,
    /// якщо база даних недоступна або розташована не на localhost.
    /// </summary>
    public class ConnectionSettingsForm : Form
    {
        private readonly TextBox _host = new TextBox();
        private readonly NumericUpDown _port = new NumericUpDown();
        private readonly TextBox _database = new TextBox();
        private readonly TextBox _username = new TextBox();
        private readonly TextBox _password = new TextBox();
        private readonly Label _status = new Label();

        public ConnectionSettingsForm()
        {
            Text = "Налаштування підключення до бази даних";
            Size = new Size(560, 420);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var s = SettingsService.Load();
            _host.Text = s.Host;
            _port.Minimum = 1;
            _port.Maximum = 65535;
            _port.Value = s.Port;
            _database.Text = s.Database;
            _username.Text = s.Username;
            _password.Text = s.Password;
            _password.UseSystemPasswordChar = true;

            int y = 40;
            Row("Сервер (краще 127.0.0.1):", _host, ref y);
            Row("Порт (за замовчуванням 3306):", _port, ref y);
            Row("База даних:", _database, ref y);
            Row("Користувач MySQL:", _username, ref y);
            Row("Пароль:", _password, ref y);

            var check = new Button { Text = "Перевірити", Location = new Point(40, y + 15), Size = new Size(140, 34) };
            check.Click += Check_Click;

            var save = new Button { Text = "Зберегти", Location = new Point(200, y + 15), Size = new Size(140, 34) };
            save.Click += Save_Click;

            var cancel = new Button { Text = "Скасувати", Location = new Point(360, y + 15), Size = new Size(140, 34) };
            cancel.Click += (sender, e) => { DialogResult = DialogResult.Cancel; Close(); };

            _status.Location = new Point(40, y + 65);
            _status.Size = new Size(460, 70);
            _status.ForeColor = Color.Firebrick;

            Controls.AddRange(new Control[] { check, save, cancel, _status });
            ThemeHelper.Apply(this, s.Theme);
            _status.ForeColor = Color.Firebrick;
        }

        private void Row(string label, Control control, ref int y)
        {
            var lb = new Label { Text = label, Location = new Point(30, y + 3), Size = new Size(230, 26) };
            control.Location = new Point(270, y);
            control.Size = new Size(240, 28);
            Controls.Add(lb);
            Controls.Add(control);
            y += 38;
        }

        private void Apply()
        {
            string host = string.IsNullOrWhiteSpace(_host.Text) ? "127.0.0.1" : _host.Text.Trim();
            if (host == "localhost") host = "127.0.0.1";
            DbSettings.Apply(host, (int)_port.Value, _database.Text.Trim(),
                             _username.Text.Trim(), _password.Text);
        }

        private void Check_Click(object sender, EventArgs e)
        {
            Apply();
            string error;
            if (DBUtils.IsAvailable(out error))
            {
                _status.ForeColor = Color.ForestGreen;
                _status.Text = "Підключення успішне. Натисніть «Зберегти».";
            }
            else
            {
                _status.ForeColor = Color.Firebrick;
                _status.Text = error.Length > 160 ? error.Substring(0, 160) + "…" : error;
            }
        }

        private void Save_Click(object sender, EventArgs e)
        {
            Apply();
            var old = SettingsService.Load();
            var s = new SettingsService.AppSettings
            {
                Theme = old.Theme,
                Host = DbSettings.Host,
                Port = DbSettings.Port,
                Database = DbSettings.Database,
                Username = DbSettings.Username,
                Password = DbSettings.Password,
                LastUser = old.LastUser
            };
            SettingsService.Save(s);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}

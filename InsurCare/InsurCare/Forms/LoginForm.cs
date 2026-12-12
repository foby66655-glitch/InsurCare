using System;
using System.Drawing;
using System.Windows.Forms;
using InsurCare.Data;
using InsurCare.Services;

namespace InsurCare.Forms
{
    /// <summary>Форма авторизації співробітника страхової компанії.</summary>
    public class LoginForm : Form
    {
        private readonly TextBox _login = new TextBox();
        private readonly TextBox _password = new TextBox();
        private readonly Button _loginButton = new Button();
        private readonly Button _settingsButton = new Button();
        private readonly Label _status = new Label();

        public LoginForm()
        {
            Text = "InsurCare — авторизація";
            Size = new Size(420, 280);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var settings = SettingsService.Load();

            var title = new Label
            {
                Text = "Вхід до системи InsurCare",
                Font = new Font("Times New Roman", 16, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 50,
                TextAlign = ContentAlignment.MiddleCenter
            };

            _login.Location = new Point(120, 70);
            _login.Size = new Size(260, 28);
            _password.Location = new Point(120, 110);
            _password.Size = new Size(260, 28);
            _password.UseSystemPasswordChar = true;

            var l1 = new Label { Text = "Логін:", Location = new Point(30, 73), Size = new Size(85, 25) };
            var l2 = new Label { Text = "Пароль:", Location = new Point(30, 113), Size = new Size(85, 25) };

            _loginButton.Text = "Увійти";
            _loginButton.Location = new Point(25, 155);
            _loginButton.Size = new Size(115, 35);
            _loginButton.Click += LoginButton_Click;

            _settingsButton.Text = "Налаштування БД";
            _settingsButton.Location = new Point(150, 155);
            _settingsButton.Size = new Size(160, 35);
            _settingsButton.Click += SettingsButton_Click;

            _status.Location = new Point(30, 205);
            _status.Size = new Size(350, 30);
            _status.ForeColor = Color.Firebrick;

            Controls.AddRange(new Control[] { title, l1, l2, _login, _password,
                                              _loginButton, _settingsButton, _status });
            ThemeHelper.Apply(this, settings.Theme);
            _status.ForeColor = Color.Firebrick;
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_login.Text) || string.IsNullOrWhiteSpace(_password.Text))
            {
                MessageBox.Show("Заповніть обидва поля", "Помилка вводу",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string fullName;
                if (Repository.Authenticate(_login.Text.Trim(), _password.Text.Trim(), out fullName))
                {
                    var s = SettingsService.Load();
                    s.LastUser = fullName;
                    SettingsService.Save(s);

                    new MainForm(fullName).Show();
                    Hide();
                }
                else
                {
                    _status.Text = "Неправильний логін або пароль";
                    MessageBox.Show("Неправильний логін або пароль", "Помилка авторизації",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                string details = DBUtils.DescribeProblem();
                MessageBox.Show(
                    "Не вдалося підключитися до MySQL: " + ex.Message + "\n\n" + details +
                    "\n\nДля зміни параметрів натисніть «Налаштування БД».",
                    "Помилка підключення", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _status.Text = "Немає підключення до бази даних";
            }
        }

        private void SettingsButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new ConnectionSettingsForm())
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                var s = SettingsService.Load();
                DbSettings.Apply(s.Host, s.Port, s.Database, s.Username, s.Password);
                _status.Text = "Параметри підключення оновлено";
            }
        }
    }
}

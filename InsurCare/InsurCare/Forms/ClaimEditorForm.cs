using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using InsurCare.Data;
using InsurCare.Models;
using InsurCare.Services;

namespace InsurCare.Forms
{
    /// <summary>
    /// Редактор страхового випадку: фото пошкоджень (PictureBox + BLOB),
    /// розгорнутий висновок експерта (RichTextBox), сума відшкодування.
    /// </summary>
    public class ClaimEditorForm : Form
    {
        private readonly int _claimId;
        private readonly ComboBox _policy = new ComboBox();
        private readonly DateTimePicker _date = new DateTimePicker();
        private readonly TextBox _description = new TextBox();
        private readonly RichTextBox _conclusion = new RichTextBox();
        private readonly NumericUpDown _payout = new NumericUpDown();
        private readonly ComboBox _status = new ComboBox();
        private readonly PictureBox _photo = new PictureBox();
        private readonly Label _photoInfo = new Label();
        private int _currentId;

        public ClaimEditorForm(int claimId)
        {
            _claimId = claimId;
            Text = claimId == 0 ? "Новий страховий випадок" : "Справа №" + claimId;
            Size = new Size(900, 680);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;

            var policies = Repository.GetPolicies();
            _policy.DropDownStyle = ComboBoxStyle.DropDownList;
            _policy.DisplayMember = "number";
            _policy.ValueMember = "id";
            _policy.DataSource = policies;
            _policy.Location = new Point(150, 40);
            _policy.Size = new Size(300, 28);

            _date.Location = new Point(150, 78);
            _date.Size = new Size(300, 28);
            _date.Format = DateTimePickerFormat.Short;

            _description.Location = new Point(150, 116);
            _description.Size = new Size(300, 60);
            _description.Multiline = true;

            _status.DropDownStyle = ComboBoxStyle.DropDownList;
            _status.Items.AddRange(new object[] { "new", "under_review", "approved", "rejected" });
            _status.SelectedIndex = 0;
            _status.Location = new Point(150, 190);
            _status.Size = new Size(300, 28);

            _payout.Location = new Point(150, 228);
            _payout.Size = new Size(300, 28);
            _payout.Maximum = 1000000;
            _payout.DecimalPlaces = 2;

            _conclusion.Location = new Point(480, 40);
            _conclusion.Size = new Size(390, 300);
            _conclusion.Font = new Font("Times New Roman", 11);

            _photo.Location = new Point(150, 280);
            _photo.Size = new Size(300, 230);
            _photo.SizeMode = PictureBoxSizeMode.Zoom;
            _photo.BorderStyle = BorderStyle.FixedSingle;
            _photoInfo.Location = new Point(150, 515);
            _photoInfo.Size = new Size(300, 25);
            _photoInfo.Text = "Фото відсутнє";

            var upload = new Button { Text = "Завантажити фото", Location = new Point(150, 545), Size = new Size(150, 34) };
            upload.Click += Upload_Click;

            var save = new Button { Text = "Зберегти", Location = new Point(480, 360), Size = new Size(180, 36) };
            save.Click += Save_Click;

            var cancel = new Button { Text = "Скасувати", Location = new Point(680, 360), Size = new Size(180, 36) };
            cancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            Controls.AddRange(new Control[]
            {
                new Label { Text = "Поліс:", Location = new Point(20, 43) }, _policy,
                new Label { Text = "Дата ДТП:", Location = new Point(20, 81) }, _date,
                new Label { Text = "Опис:", Location = new Point(20, 118) }, _description,
                new Label { Text = "Статус:", Location = new Point(20, 193) }, _status,
                new Label { Text = "Сума, грн:", Location = new Point(20, 231) }, _payout,
                new Label { Text = "Висновок експерта:", Location = new Point(480, 15) }, _conclusion,
                _photo, _photoInfo, upload, save, cancel
            });

            ThemeHelper.Apply(this, SettingsService.Load().Theme);
            if (claimId > 0) LoadExisting(claimId);
        }

        private void LoadExisting(int id)
        {
            Claim c = Repository.GetClaim(id);
            if (c == null) return;
            _currentId = c.Id;
            _policy.SelectedValue = c.PolicyId;
            _date.Value = c.AccidentDate;
            _description.Text = c.Description;
            _conclusion.Text = c.Conclusion;
            _payout.Value = Math.Min(c.PayoutAmount, _payout.Maximum);
            _status.SelectedItem = c.Status;

            var photos = Repository.GetPhotos(id);
            if (photos.Count > 0)
            {
                using (var ms = new MemoryStream(photos[0]))
                    _photo.Image = Image.FromStream(ms);
                _photoInfo.Text = $"Фото збережено в БД ({photos.Count} шт.)";
            }
        }

        private void Upload_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = "Зображення|*.jpg;*.jpeg;*.png;*.bmp";
                dlg.Title = "Оберіть фото пошкоджень";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    using (var stream = new FileStream(dlg.FileName, FileMode.Open, FileAccess.Read))
                    {
                        byte[] data = new byte[stream.Length];
                        stream.Read(data, 0, data.Length);
                        _photo.Image = Image.FromStream(new MemoryStream(data));
                        _photo.Tag = data;          // тимчасово — до збереження форми
                        _photoInfo.Text = Path.GetFileName(dlg.FileName);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Не вдалося завантажити зображення: " + ex.Message,
                        "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (_policy.SelectedValue == null)
            {
                MessageBox.Show("Оберіть поліс", "Помилка вводу", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(_conclusion.Text))
            {
                MessageBox.Show("Заповніть висновок експерта", "Помилка вводу",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                int policyId = Convert.ToInt32(_policy.SelectedValue);
                DataRow row = Repository.GetPolicies().Select("id = " + policyId)[0];
                int clientId = Convert.ToInt32(row["client_id"]);

                if (_claimId == 0)
                {
                    _currentId = Repository.AddClaim(new Claim
                    {
                        PolicyId = policyId,
                        ClientId = clientId,
                        AccidentDate = _date.Value,
                        Description = _description.Text,
                        Status = "new"
                    });
                }

                Repository.UpdateClaim(_currentId, _conclusion.Text, _payout.Value, _status.Text);

                if (_photo.Tag is byte[] bytes && bytes.Length > 0)
                    Repository.AddPhoto(_currentId, bytes, _photoInfo.Text);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не вдалося зберегти справу: " + ex.Message, "Помилка БД",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using InsurCare.Data;
using InsurCare.Services;

namespace InsurCare.Forms
{
    /// <summary>Виведення, додавання та видалення страхових полісів.</summary>
    public class PoliciesControl : UserControl
    {
        private readonly DataGridView _grid = new DataGridView();
        private readonly Button _add = new Button();
        private readonly Button _delete = new Button();
        private readonly Button _refresh = new Button();
        private readonly Label _hint = new Label();

        public PoliciesControl()
        {
            Dock = DockStyle.Fill;

            _add.Text = "Оформити поліс (калькулятор)";
            _add.Location = new Point(20, 20);
            _add.Size = new Size(240, 36);
            _add.Click += Add_Click;

            _delete.Text = "Видалити поліс";
            _delete.Location = new Point(275, 20);
            _delete.Size = new Size(160, 36);
            _delete.Click += Delete_Click;

            _refresh.Text = "Оновити";
            _refresh.Location = new Point(450, 20);
            _refresh.Size = new Size(100, 36);
            _refresh.Click += (s, e) => LoadData();

            _hint.Location = new Point(570, 25);
            _hint.Size = new Size(500, 30);
            _hint.Text = "Виберіть рядок для видалення";

            _grid.Location = new Point(20, 70);
            _grid.Size = new Size(1060, 560);
            _grid.Dock = DockStyle.Fill;
            _grid.ReadOnly = true;
            _grid.AllowUserToAddRows = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            var top = new Panel { Dock = DockStyle.Top, Height = 65 };
            top.Controls.AddRange(new Control[] { _add, _delete, _refresh, _hint });
            Controls.Add(_grid);
            Controls.Add(top);

            ThemeHelper.Apply(this, SettingsService.Load().Theme);
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                _grid.DataSource = Repository.GetPolicies();
                _hint.Text = $"Записів: {_grid.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не вдалося завантажити класифікатор полісів: " + ex.Message,
                    "Помилка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Add_Click(object sender, EventArgs e)
        {
            using (var form = new PolicyEditorForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK) LoadData();
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (_grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Оберіть запис для видалення", "Увага",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id = Convert.ToInt32(_grid.SelectedRows[0].Cells["id"].Value);
            int claims = Repository.GetPolicyClaimCount(id);
            string question = claims > 0
                ? $"Поліс має {claims} страхових випадків. Видалити поліс разом із ними?"
                : "Видалити обраний поліс?";
            if (MessageBox.Show(question, "Підтвердження",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                Repository.DeletePolicy(id);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не вдалося видалити поліс: " + ex.Message +
                    "\n\nМожливо, є пов'язані записи, які вже змінено іншим користувачем.",
                    "Помилка видалення", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

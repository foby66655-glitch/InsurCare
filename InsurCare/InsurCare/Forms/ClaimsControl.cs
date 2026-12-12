using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using InsurCare.Data;
using InsurCare.Models;
using InsurCare.Services;

namespace InsurCare.Forms
{
    /// <summary>Список страхових випадків та перехід до редактора клейму.</summary>
    public class ClaimsControl : UserControl
    {
        private readonly DataGridView _grid = new DataGridView();
        private readonly Button _add = new Button();
        private readonly Button _edit = new Button();
        private readonly Button _delete = new Button();

        public ClaimsControl()
        {
            Dock = DockStyle.Fill;

            _add.Text = "Новий випадок";
            _add.Location = new Point(20, 18);
            _add.Size = new Size(160, 34);
            _add.Click += Add_Click;

            _edit.Text = "Відкрити справу";
            _edit.Location = new Point(195, 18);
            _edit.Size = new Size(160, 34);
            _edit.Click += Edit_Click;

            _delete.Text = "Видалити";
            _delete.Location = new Point(370, 18);
            _delete.Size = new Size(120, 34);
            _delete.Click += Delete_Click;

            _grid.Location = new Point(20, 65);
            _grid.ReadOnly = true;
            _grid.Dock = DockStyle.Fill;
            _grid.AllowUserToAddRows = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            var top = new Panel { Dock = DockStyle.Top, Height = 62 };
            top.Controls.AddRange(new Control[] { _add, _edit, _delete });
            Controls.Add(_grid);
            Controls.Add(top);

            ThemeHelper.Apply(this, SettingsService.Load().Theme);
            LoadData();
        }

        private void LoadData()
        {
            try { _grid.DataSource = Repository.GetClaims(); }
            catch (Exception ex)
            {
                MessageBox.Show("Не вдалося завантажити випадки: " + ex.Message, "Помилка БД",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int SelectedId()
        {
            if (_grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Оберіть запис для роботи", "Увага",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return 0;
            }
            return Convert.ToInt32(_grid.SelectedRows[0].Cells["id"].Value);
        }

        private void Add_Click(object sender, EventArgs e)
        {
            try
            {
                using (var form = new ClaimEditorForm(0))
                    if (form.ShowDialog(this) == DialogResult.OK) LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Edit_Click(object sender, EventArgs e)
        {
            int id = SelectedId();
            if (id == 0) return;
            using (var form = new ClaimEditorForm(id))
                if (form.ShowDialog(this) == DialogResult.OK) LoadData();
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            int id = SelectedId();
            if (id == 0) return;
            if (MessageBox.Show("Видалити страховий випадок?", "Підтвердження",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try { Repository.DeleteClaim(id); LoadData(); }
            catch (Exception ex)
            {
                MessageBox.Show("Не вдалося видалити випадок: " + ex.Message,
                    "Помилка видалення", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

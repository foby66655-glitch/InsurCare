using System;
using System.Drawing;
using System.Windows.Forms;
using InsurCare.Services;

namespace InsurCare.Forms
{
    /// <summary>Головна форма застосунку. Містить навігацію між підсистемами.</summary>
    public class MainForm : Form
    {
        private readonly string _userName;

        public MainForm(string userName)
        {
            _userName = userName;
            Text = "InsurCare — система адміністрування страхової компанії";
            Size = new Size(1120, 720);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(900, 600);

            var header = new MenuStrip();
            var file = new ToolStripMenuItem("Файл");
            var exit = new ToolStripMenuItem("Вихід");
            exit.Click += (s, e) => Close();
            file.DropDownItems.Add(exit);
            var help = new ToolStripMenuItem("Довідка");
            help.Click += (s, e) => MessageBox.Show(
                "InsurCare — облік полісів, страхових випадків та виплат.\n" +
                "Користувач: " + _userName,
                "Про програму", MessageBoxButtons.OK, MessageBoxIcon.Information);
            header.Items.AddRange(new ToolStripItem[] { file, help });
            MainMenuStrip = header;
            Controls.Add(header);

            var tabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(12, 6) };
            tabs.Controls.Add(new TabPage("Поліси") { Dock = DockStyle.Fill });
            tabs.Controls[0].Controls.Add(new PoliciesControl());
            tabs.Controls.Add(new TabPage("Страхові випадки"));
            tabs.Controls[1].Controls.Add(new ClaimsControl());
            tabs.Controls.Add(new TabPage("Пошук"));
            tabs.Controls[2].Controls.Add(new SearchControl());
            tabs.Controls.Add(new TabPage("Виплати та звіти"));
            tabs.Controls[3].Controls.Add(new PayoutsControl());
            tabs.Controls.Add(new TabPage("Налаштування"));
            tabs.Controls[4].Controls.Add(new SettingsControl());

            Controls.Add(tabs);

            var theme = SettingsService.Load().Theme;
            ThemeHelper.Apply(this, theme);
        }
    }
}

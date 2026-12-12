using System.Drawing;
using System.Windows.Forms;

namespace InsurCare.Services
{
    /// <summary>Керування темою оформлення інтерфейсу (світла / темна / фіолетова).</summary>
    public static class ThemeHelper
    {
        public static Color Background(string theme)
        {
            switch (theme)
            {
                case "Dark": return Color.FromArgb(28, 28, 28);
                case "Purple": return Color.FromArgb(45, 0, 66);
                default: return SystemColors.Control;
            }
        }

        public static Color Foreground(string theme)
        {
            return theme == "Light" ? Color.Black : Color.White;
        }

        public static void Apply(Control root, string theme)
        {
            root.BackColor = Background(theme);
            root.ForeColor = Foreground(theme);
            foreach (Control child in root.Controls)
            {
                if (child is TextBox || child is ComboBox || child is DateTimePicker)
                {
                    child.BackColor = theme == "Light" ? Color.White : Color.FromArgb(55, 55, 55);
                    child.ForeColor = Foreground(theme);
                }
                else if (!(child is DataGridView))
                {
                    child.BackColor = Background(theme);
                    child.ForeColor = Foreground(theme);
                }
                if (child.HasChildren) Apply(child, theme);
            }
        }
    }
}

using System.Drawing;
using System.Windows.Forms;

namespace AutoCare.Helpers
{
    public static class ThemeHelper
    {
        public static readonly Color Background = ColorTranslator.FromHtml("#121417");
        public static readonly Color PanelColor = ColorTranslator.FromHtml("#1B1F24");
        public static readonly Color InputColor = ColorTranslator.FromHtml("#15191E");
        public static readonly Color BorderColor = ColorTranslator.FromHtml("#2E343D");
        public static readonly Color TextColor = ColorTranslator.FromHtml("#E6E8EB");
        public static readonly Color MutedColor = ColorTranslator.FromHtml("#9AA3AE");
        public static readonly Color AccentColor = ColorTranslator.FromHtml("#2563EB");
        public static readonly Color SelectionColor = ColorTranslator.FromHtml("#1E3A5F");
        public static readonly Color SuccessColor = ColorTranslator.FromHtml("#15803D");
        public static readonly Color DangerColor = ColorTranslator.FromHtml("#DC2626");
        public static readonly Color ErrorTextColor = ColorTranslator.FromHtml("#F87171");

        public static void Apply(Form form)
        {
            form.BackColor = Background;
            form.ForeColor = TextColor;
            ApplyToChildren(form.Controls);
        }

        private static void ApplyToChildren(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                StyleControl(c);

                if (c.HasChildren)
                {
                    ApplyToChildren(c.Controls);
                }
            }
        }

        private static void StyleControl(Control c)
        {
            string tag = c.Tag == null ? "" : c.Tag.ToString();

            if (c is DataGridView)
            {
                StyleGrid((DataGridView)c);
            }
            else if (c is Button)
            {
                StyleButton((Button)c, tag);
            }
            else if (c is TextBox)
            {
                TextBox box = (TextBox)c;
                box.BackColor = InputColor;
                box.ForeColor = TextColor;
                box.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (c is ComboBox)
            {
                ComboBox combo = (ComboBox)c;
                combo.FlatStyle = FlatStyle.Flat;
                combo.BackColor = InputColor;
                combo.ForeColor = TextColor;
            }
            else if (c is NumericUpDown)
            {
                c.BackColor = InputColor;
                c.ForeColor = TextColor;
            }
            else if (c is LinkLabel)
            {
                LinkLabel link = (LinkLabel)c;
                link.BackColor = Color.Transparent;
                link.LinkColor = ColorTranslator.FromHtml("#60A5FA");
                link.ActiveLinkColor = ColorTranslator.FromHtml("#93C5FD");
                link.VisitedLinkColor = ColorTranslator.FromHtml("#60A5FA");
            }
            else if (c is Label)
            {
                c.BackColor = Color.Transparent;

                if (tag == "muted")
                {
                    c.ForeColor = MutedColor;
                }
                else if (tag == "error")
                {
                    c.ForeColor = ErrorTextColor;
                }
                else
                {
                    c.ForeColor = TextColor;
                }
            }
            else if (c is PictureBox)
            {
                c.BackColor = Color.Transparent;
            }
            else if (c is Panel)
            {
                c.BackColor = tag == "bg" ? Background : PanelColor;
                c.ForeColor = TextColor;
            }
        }

        private static void StyleButton(Button button, string tag)
        {
            button.UseVisualStyleBackColor = false;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
            button.ForeColor = Color.White;

            switch (tag)
            {
                case "menu":
                    button.BackColor = PanelColor;
                    button.ForeColor = MutedColor;
                    button.TextAlign = ContentAlignment.MiddleLeft;
                    break;
                case "secondary":
                    button.BackColor = BorderColor;
                    button.ForeColor = TextColor;
                    button.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#3A414B");
                    button.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#262B32");
                    break;
                case "success":
                    button.BackColor = SuccessColor;
                    button.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#166534");
                    button.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#14532D");
                    break;
                case "danger":
                    button.BackColor = DangerColor;
                    button.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#B91C1C");
                    button.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#991B1B");
                    break;
                default:
                    button.BackColor = AccentColor;
                    button.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#1D4ED8");
                    button.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#1E40AF");
                    break;
            }
        }

        private static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = PanelColor;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = BorderColor;
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersDefaultCellStyle.BackColor = BorderColor;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = MutedColor;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = BorderColor;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = MutedColor;
            grid.DefaultCellStyle.BackColor = PanelColor;
            grid.DefaultCellStyle.ForeColor = TextColor;
            grid.DefaultCellStyle.SelectionBackColor = SelectionColor;
            grid.DefaultCellStyle.SelectionForeColor = TextColor;
        }

        public static void ShowPage(Panel[] pages, Button[] menu, int index)
        {
            for (int i = 0; i < pages.Length; i++)
            {
                bool active = (i == index);
                pages[i].Visible = active;
                menu[i].BackColor = active ? AccentColor : PanelColor;
                menu[i].ForeColor = active ? Color.White : MutedColor;
            }

            pages[index].BringToFront();
        }
    }
}
using AutoCare.Enums;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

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
        public static readonly Color CyanColor = ColorTranslator.FromHtml("#22D3EE");
        public static readonly Color AmberColor = ColorTranslator.FromHtml("#F59E0B");
        public static readonly Color OrangeColor = ColorTranslator.FromHtml("#F97316");
        public static readonly Color BlueStatColor = ColorTranslator.FromHtml("#3B82F6");
        public static readonly Color GreenStatColor = ColorTranslator.FromHtml("#22C55E");
        public static readonly Color PurpleColor = ColorTranslator.FromHtml("#A78BFA");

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
                else if (tag == "cyan")
                {
                    c.ForeColor = CyanColor;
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
                if (tag == "bg")
                {
                    c.BackColor = Background;
                }
                else if (tag == "line")
                {
                    c.BackColor = BorderColor;
                }
                else if (tag == "accentline")
                {
                    c.BackColor = AccentColor;
                }
                else
                {
                    c.BackColor = PanelColor;
                }

                c.ForeColor = TextColor;
            }
        }

        public static void StyleButton(Button button, string tag)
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
                case "outline":
                    button.BackColor = PanelColor;
                    button.ForeColor = CyanColor;
                    button.FlatAppearance.BorderSize = 1;
                    button.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#1F5F78");
                    button.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#232830");
                    button.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#15191E");
                    break;
                case "dangeroutline":
                    button.BackColor = PanelColor;
                    button.ForeColor = ErrorTextColor;
                    button.FlatAppearance.BorderSize = 1;
                    button.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#7F1D1D");
                    button.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#2A1517");
                    button.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#1F1012");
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
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 36;
            grid.RowTemplate.Height = 36;
            grid.ColumnHeadersDefaultCellStyle.BackColor = BorderColor;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = MutedColor;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = BorderColor;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = MutedColor;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            grid.DefaultCellStyle.BackColor = PanelColor;
            grid.DefaultCellStyle.ForeColor = TextColor;
            grid.DefaultCellStyle.SelectionBackColor = SelectionColor;
            grid.DefaultCellStyle.SelectionForeColor = TextColor;
            grid.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
        }

        public static Color StatusColor(JobStatus status)
        {
            switch (status)
            {
                case JobStatus.PENDING:
                    return AmberColor;
                case JobStatus.ASSIGNED:
                    return ColorTranslator.FromHtml("#38BDF8");
                case JobStatus.IN_PROGRESS:
                    return ColorTranslator.FromHtml("#60A5FA");
                case JobStatus.COMPLETED:
                    return GreenStatColor;
                case JobStatus.PAID:
                    return PurpleColor;
                default:
                    return ColorTranslator.FromHtml("#A8A29E");
            }
        }

        public static void ShowPage(Panel[] pages, Button[] menu, int index)
        {
            for (int i = 0; i < pages.Length; i++)
            {
                bool active = (i == index);
                pages[i].Visible = active;
                menu[i].BackColor = active ? SelectionColor : PanelColor;
                menu[i].ForeColor = active ? Color.White : MutedColor;

                NavButton nav = menu[i] as NavButton;

                if (nav != null)
                {
                    nav.IsActive = active;
                }
            }

            pages[index].BringToFront();
        }
    }
}
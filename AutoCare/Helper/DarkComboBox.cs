using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AutoCare.Helpers
{
    public class DarkComboBox : ComboBox
    {
        private const int WM_PAINT = 0x000F;

        public DarkComboBox()
        {
            DropDownStyle = ComboBoxStyle.DropDownList;
            DrawMode = DrawMode.OwnerDrawFixed;
            FlatStyle = FlatStyle.Flat;
            ItemHeight = 21;
            BackColor = ThemeHelper.InputColor;
            ForeColor = ThemeHelper.TextColor;
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            bool isEditPart = (e.State & DrawItemState.ComboBoxEdit) == DrawItemState.ComboBoxEdit;
            bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            Color back = ThemeHelper.InputColor;

            if (!isEditPart)
            {
                back = isSelected ? ThemeHelper.SelectionColor : ThemeHelper.PanelColor;
            }

            using (SolidBrush backBrush = new SolidBrush(back))
            {
                e.Graphics.FillRectangle(backBrush, e.Bounds);
            }

            if (e.Index < 0)
            {
                return;
            }

            string text = GetItemText(Items[e.Index]);
            Rectangle textBounds = new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 30, e.Bounds.Height);

            TextRenderer.DrawText(
                e.Graphics,
                text,
                Font,
                textBounds,
                ThemeHelper.TextColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (m.Msg == WM_PAINT)
            {
                DrawChrome();
            }
        }

        private void DrawChrome()
        {
            using (Graphics g = Graphics.FromHwnd(Handle))
            {
                int buttonWidth = 24;
                Rectangle buttonRect = new Rectangle(Width - buttonWidth, 0, buttonWidth, Height);
                Color borderColor = (Focused || DroppedDown)
                    ? ThemeHelper.AccentColor
                    : ColorTranslator.FromHtml("#3A414B");

                using (SolidBrush fill = new SolidBrush(ThemeHelper.InputColor))
                using (Pen borderPen = new Pen(borderColor))
                using (Pen arrowPen = new Pen(ThemeHelper.MutedColor, 1.6f))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.FillRectangle(fill, buttonRect);
                    g.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);

                    int cx = buttonRect.X + buttonRect.Width / 2;
                    int cy = Height / 2;

                    Point[] arrow = new Point[]
                    {
                        new Point(cx - 4, cy - 2),
                        new Point(cx, cy + 2),
                        new Point(cx + 4, cy - 2)
                    };

                    g.DrawLines(arrowPen, arrow);
                }
            }
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        protected override void OnDropDownClosed(EventArgs e)
        {
            base.OnDropDownClosed(e);
            Invalidate();
        }
    }
}
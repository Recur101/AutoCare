using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AutoCare.Helpers
{
    public class StatCard : Panel
    {
        private string titleText = "TITLE";
        private string valueText = "0";
        private string captionText = "";
        private Color accentColor = Color.FromArgb(34, 211, 238);

        public StatCard()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint,
                true);

            Size = new Size(288, 92);
        }

        [Category("Appearance")]
        public string Title
        {
            get { return titleText; }
            set
            {
                titleText = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        public string Value
        {
            get { return valueText; }
            set
            {
                valueText = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        public string Caption
        {
            get { return captionText; }
            set
            {
                captionText = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        public Color AccentLineColor
        {
            get { return accentColor; }
            set
            {
                accentColor = value;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(ThemeHelper.PanelColor);

            using (Pen border = new Pen(ThemeHelper.BorderColor))
            using (Pen ringPen = new Pen(accentColor, 2f))
            using (SolidBrush accentBrush = new SolidBrush(accentColor))
            using (SolidBrush mutedBrush = new SolidBrush(ThemeHelper.MutedColor))
            using (SolidBrush textBrush = new SolidBrush(ThemeHelper.TextColor))
            using (Font titleFont = new Font("Segoe UI", 8f, FontStyle.Bold))
            using (Font valueFont = new Font("Segoe UI", 20f, FontStyle.Bold))
            using (Font captionFont = new Font("Segoe UI", 8f))
            {
                g.DrawRectangle(border, 0, 0, Width - 1, Height - 1);
                g.FillRectangle(accentBrush, 0, 0, Width, 3);

                g.DrawString(titleText, titleFont, mutedBrush, 14, 14);
                g.DrawString(valueText, valueFont, textBrush, 12, 28);
                g.DrawString(captionText, captionFont, mutedBrush, 14, Height - 24);

                Rectangle ring = new Rectangle(Width - 36, 12, 20, 20);
                g.DrawEllipse(ringPen, ring);
                g.FillEllipse(accentBrush, ring.X + 6, ring.Y + 6, 8, 8);
            }
        }
    }
}
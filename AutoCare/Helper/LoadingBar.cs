using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AutoCare.Helpers
{
    public class LoadingBar : Control
    {
        private float barValue = 0f;

        public LoadingBar()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint,
                true);

            Size = new Size(360, 6);
            TabStop = false;
        }

        public float Value
        {
            get { return barValue; }
            set
            {
                barValue = Math.Max(0f, Math.Min(100f, value));
                Invalidate();
            }
        }

        private static GraphicsPath PillPath(Rectangle r)
        {
            int d = Math.Max(2, r.Height);
            GraphicsPath path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 90, 180);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 180);
            path.CloseFigure();
            return path;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            Rectangle track = new Rectangle(0, 0, Width - 1, Height - 1);

            using (GraphicsPath trackPath = PillPath(track))
            using (SolidBrush trackBrush = new SolidBrush(ThemeHelper.BorderColor))
            {
                g.FillPath(trackBrush, trackPath);
            }

            if (barValue <= 0f)
            {
                return;
            }

            int fillWidth = (int)((Width - 1) * barValue / 100f);

            if (fillWidth < Height)
            {
                fillWidth = Height;
            }

            if (fillWidth > Width - 1)
            {
                fillWidth = Width - 1;
            }

            Rectangle fill = new Rectangle(0, 0, fillWidth, Height - 1);
            Rectangle gradientArea = new Rectangle(0, 0, Math.Max(2, Width), Math.Max(2, Height));

            using (GraphicsPath fillPath = PillPath(fill))
            using (LinearGradientBrush brush = new LinearGradientBrush(
                gradientArea,
                ThemeHelper.AccentColor,
                ThemeHelper.CyanColor,
                LinearGradientMode.Horizontal))
            {
                g.FillPath(brush, fillPath);
            }
        }
    }
}
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AutoCare.Helpers
{
    public class StatusTracker : Panel
    {
        private static readonly string[] stepNames =
        {
            "Request received",
            "Mechanic assigned",
            "Repair in progress",
            "Repair completed",
            "Payment received"
        };

        private int currentStep = -1;
        private bool cancelled = false;

        public StatusTracker()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint,
                true);

            Size = new Size(296, 200);
        }

        public int CurrentStep
        {
            get { return currentStep; }
            set
            {
                currentStep = value;
                Invalidate();
            }
        }

        public bool Cancelled
        {
            get { return cancelled; }
            set
            {
                cancelled = value;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(ThemeHelper.PanelColor);

            bool allDone = !cancelled && currentStep == stepNames.Length - 1;
            int radius = 10;
            int centerX = 16;
            int spacing = 40;

            using (Font normalFont = new Font("Segoe UI", 9.5f))
            using (Font boldFont = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(ThemeHelper.TextColor))
            using (SolidBrush mutedBrush = new SolidBrush(ThemeHelper.MutedColor))
            using (SolidBrush errorBrush = new SolidBrush(ThemeHelper.ErrorTextColor))
            using (SolidBrush greenBrush = new SolidBrush(ThemeHelper.GreenStatColor))
            using (SolidBrush accentBrush = new SolidBrush(ThemeHelper.AccentColor))
            using (SolidBrush dangerBrush = new SolidBrush(ThemeHelper.DangerColor))
            using (SolidBrush whiteBrush = new SolidBrush(Color.White))
            using (Pen greenPen = new Pen(ThemeHelper.GreenStatColor, 2f))
            using (Pen futurePen = new Pen(ColorTranslator.FromHtml("#3A414B"), 2f))
            using (Pen whitePen = new Pen(Color.White, 2f))
            {
                for (int i = 0; i < stepNames.Length; i++)
                {
                    int cy = 20 + i * spacing;
                    bool done = !cancelled && (i < currentStep || allDone);
                    bool current = !cancelled && !done && i == currentStep;
                    bool cancelMark = cancelled && i == 0;

                    if (i < stepNames.Length - 1)
                    {
                        bool lineDone = !cancelled && (i < currentStep || allDone);
                        g.DrawLine(lineDone ? greenPen : futurePen, centerX, cy + radius, centerX, cy + spacing - radius);
                    }

                    Rectangle ring = new Rectangle(centerX - radius, cy - radius, radius * 2, radius * 2);

                    if (done)
                    {
                        g.FillEllipse(greenBrush, ring);
                        g.DrawLines(whitePen, new Point[]
                        {
                            new Point(centerX - 4, cy),
                            new Point(centerX - 1, cy + 3),
                            new Point(centerX + 4, cy - 3)
                        });
                    }
                    else if (current)
                    {
                        g.FillEllipse(accentBrush, ring);
                        g.FillEllipse(whiteBrush, centerX - 3, cy - 3, 6, 6);
                    }
                    else if (cancelMark)
                    {
                        g.FillEllipse(dangerBrush, ring);
                        g.DrawLine(whitePen, centerX - 3, cy - 3, centerX + 3, cy + 3);
                        g.DrawLine(whitePen, centerX - 3, cy + 3, centerX + 3, cy - 3);
                    }
                    else
                    {
                        g.DrawEllipse(futurePen, ring);
                    }

                    string label = cancelMark ? "Request cancelled" : stepNames[i];
                    Font font = (current || cancelMark) ? boldFont : normalFont;
                    Brush brush = mutedBrush;

                    if (cancelMark)
                    {
                        brush = errorBrush;
                    }
                    else if (done || current)
                    {
                        brush = textBrush;
                    }

                    g.DrawString(label, font, brush, centerX + radius + 14, cy - 9);
                }
            }
        }
    }
}
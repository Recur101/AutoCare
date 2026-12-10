using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using AutoCare.Enums;

namespace AutoCare.Helpers
{
    public class JobCard : Panel
    {
        private string jobTitle = "";
        private string jobTag = "";
        private string description = "";
        private string progressText = "";
        private JobStatus status = JobStatus.PENDING;
        private readonly FlatButton actionButton;

        public JobCard()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint,
                true);

            actionButton = new FlatButton();
            actionButton.Size = new Size(130, 32);
            actionButton.Text = "View Details";
            actionButton.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            ThemeHelper.StyleButton(actionButton, "outline");
            Controls.Add(actionButton);

            Height = 104;
            PlaceButton();
        }

        public FlatButton ActionButton
        {
            get { return actionButton; }
        }

        public string ActionText
        {
            get { return actionButton.Text; }
            set { actionButton.Text = value; }
        }

        public string JobTitle
        {
            get { return jobTitle; }
            set
            {
                jobTitle = value;
                Invalidate();
            }
        }

        public string JobTag
        {
            get { return jobTag; }
            set
            {
                jobTag = value;
                Invalidate();
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                description = value;
                Invalidate();
            }
        }

        public string ProgressText
        {
            get { return progressText; }
            set
            {
                progressText = value;
                Invalidate();
            }
        }

        public JobStatus Status
        {
            get { return status; }
            set
            {
                status = value;
                Invalidate();
            }
        }

        public static int PercentFor(JobStatus s)
        {
            switch (s)
            {
                case JobStatus.PENDING:
                    return 20;
                case JobStatus.ASSIGNED:
                    return 40;
                case JobStatus.IN_PROGRESS:
                    return 60;
                case JobStatus.COMPLETED:
                    return 80;
                case JobStatus.PAID:
                    return 100;
                default:
                    return 0;
            }
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            PlaceButton();
        }

        private void PlaceButton()
        {
            if (actionButton == null)
            {
                return;
            }

            actionButton.Location = new Point(
                Width - actionButton.Width - 16,
                Height - actionButton.Height - 14);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(ThemeHelper.PanelColor);

            Color accent = ThemeHelper.StatusColor(status);
            int percent = PercentFor(status);

            using (Pen border = new Pen(ThemeHelper.BorderColor))
            using (Pen accentPen = new Pen(accent))
            using (SolidBrush accentBrush = new SolidBrush(accent))
            using (SolidBrush textBrush = new SolidBrush(ThemeHelper.TextColor))
            using (SolidBrush mutedBrush = new SolidBrush(ThemeHelper.MutedColor))
            using (SolidBrush cyanBrush = new SolidBrush(ThemeHelper.CyanColor))
            using (SolidBrush trackBrush = new SolidBrush(ThemeHelper.BorderColor))
            using (Font titleFont = new Font("Segoe UI", 10f, FontStyle.Bold))
            using (Font smallFont = new Font("Segoe UI", 8f))
            using (Font descFont = new Font("Segoe UI", 8.5f))
            using (Font badgeFont = new Font("Segoe UI", 7.5f, FontStyle.Bold))
            {
                g.DrawRectangle(border, 0, 0, Width - 1, Height - 1);
                g.FillRectangle(accentBrush, 0, 0, 4, Height);

                g.DrawString(jobTitle, titleFont, textBrush, 20, 10);
                g.DrawString(jobTag, smallFont, cyanBrush, 20, 31);
                g.DrawString(description, descFont, mutedBrush, 20, 49);

                string badge = "\u25CF " + status.ToString().Replace("_", " ");
                SizeF badgeSize = g.MeasureString(badge, badgeFont);
                int badgeWidth = (int)badgeSize.Width + 14;
                Rectangle badgeRect = new Rectangle(Width - badgeWidth - 16, 10, badgeWidth, 22);
                g.DrawRectangle(accentPen, badgeRect);

                using (StringFormat center = new StringFormat())
                {
                    center.Alignment = StringAlignment.Center;
                    center.LineAlignment = StringAlignment.Center;
                    g.DrawString(badge, badgeFont, accentBrush, badgeRect, center);
                }

                int trackWidth = 260;
                g.FillRectangle(trackBrush, 20, 80, trackWidth, 6);
                g.FillRectangle(accentBrush, 20, 80, trackWidth * percent / 100, 6);
                g.DrawString(percent + "% \u2014 " + progressText, smallFont, accentBrush, 20 + trackWidth + 12, 75);
            }
        }
    }
}
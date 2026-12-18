using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using AutoCare.Helpers;

namespace AutoCare.Forms
{
    public partial class SplashForm : Form
    {
        private readonly string[] steps = new string[]
        {
            "Starting AutoCare...",
            "Loading theme and resources...",
            "Preparing screens...",
            "Connecting to database...",
            "Ready"
        };

        private readonly int[] targets = new int[] { 20, 45, 70, 90, 100 };

        private PictureBox picLogo;
        private Label lblStatus;
        private Label lblPercent;
        private Label lblFooter;
        private LoadingBar bar;
        private Timer timer;

        private int stepIndex = 0;
        private int hold = 0;
        private float shown = 0f;
        private bool fadingOut = false;

        public SplashForm()
        {
            InitializeComponent();

            Text = "AutoCare";
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ShowInTaskbar = false;
            TopMost = true;
            DoubleBuffered = true;
            KeyPreview = true;
            ClientSize = new Size(520, 320);
            BackColor = ThemeHelper.PanelColor;
            ForeColor = ThemeHelper.TextColor;
            Opacity = 0;

            using (GraphicsPath outline = RoundedPath(new Rectangle(0, 0, Width, Height), 14))
            {
                Region = new Region(outline);
            }

            picLogo = new PictureBox();
            picLogo.Image = Properties.Resources.logo_login;
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.BackColor = Color.Transparent;
            picLogo.SetBounds(80, 52, 360, 80);
            Controls.Add(picLogo);

            bar = new LoadingBar();
            bar.SetBounds(80, 186, 360, 6);
            Controls.Add(bar);

            lblStatus = new Label();
            lblStatus.AutoSize = false;
            lblStatus.SetBounds(80, 202, 250, 20);
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            lblStatus.Font = new Font("Segoe UI", 9.5f);
            lblStatus.ForeColor = ThemeHelper.TextColor;
            lblStatus.BackColor = Color.Transparent;
            lblStatus.Text = steps[0];
            Controls.Add(lblStatus);

            lblPercent = new Label();
            lblPercent.AutoSize = false;
            lblPercent.SetBounds(330, 202, 110, 20);
            lblPercent.TextAlign = ContentAlignment.MiddleRight;
            lblPercent.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblPercent.ForeColor = ThemeHelper.CyanColor;
            lblPercent.BackColor = Color.Transparent;
            lblPercent.Text = "0%";
            Controls.Add(lblPercent);

            lblFooter = new Label();
            lblFooter.AutoSize = false;
            lblFooter.SetBounds(0, 276, 520, 20);
            lblFooter.TextAlign = ContentAlignment.MiddleCenter;
            lblFooter.Font = new Font("Segoe UI", 8f);
            lblFooter.ForeColor = ThemeHelper.MutedColor;
            lblFooter.BackColor = Color.Transparent;
            lblFooter.Text = "Vehicle Service Center Management  \u2022  Version 1.0";
            Controls.Add(lblFooter);

            timer = new Timer();
            timer.Interval = 25;
            timer.Tick += Timer_Tick;

            KeyDown += SplashForm_KeyDown;
        }

        private static GraphicsPath RoundedPath(Rectangle rect, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            timer.Start();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            timer.Stop();
            timer.Dispose();
            base.OnFormClosed(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath outline = RoundedPath(new Rectangle(0, 0, Width - 1, Height - 1), 14))
            using (Pen border = new Pen(ThemeHelper.BorderColor))
            {
                g.DrawPath(border, outline);
            }
        }

        private void SplashForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                fadingOut = true;
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (fadingOut)
            {
                Opacity -= 0.12;

                if (Opacity <= 0.02)
                {
                    timer.Stop();
                    Close();
                }

                return;
            }

            if (Opacity < 1.0)
            {
                Opacity = Math.Min(1.0, Opacity + 0.1);
            }

            float target = targets[stepIndex];

            if (shown < target)
            {
                float delta = Math.Max(0.5f, (target - shown) * 0.12f);
                shown = Math.Min(target, shown + delta);
                bar.Value = shown;
                lblPercent.Text = (int)shown + "%";
                return;
            }

            hold++;
            int wait = stepIndex == steps.Length - 1 ? 14 : 6;

            if (hold < wait)
            {
                return;
            }

            hold = 0;

            if (stepIndex < steps.Length - 1)
            {
                stepIndex++;
                lblStatus.Text = steps[stepIndex];
            }
            else
            {
                fadingOut = true;
            }
        }
    }
}
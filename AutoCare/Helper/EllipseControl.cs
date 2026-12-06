using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AutoCare.Helpers
{
    public class EllipseControl : Component
    {
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(
            int nLeftRect,
            int nTopRect,
            int nRightRect,
            int nBottomRect,
            int nWidthEllipse,
            int nHeightEllipse
        );

        [DllImport("Gdi32.dll", EntryPoint = "DeleteObject")]
        private static extern bool DeleteObject(IntPtr hObject);

        private Control control;
        private int cornerRadius = 12;

        public EllipseControl()
        {
        }

        public EllipseControl(IContainer container)
        {
            container.Add(this);
        }

        [Category("Appearance")]
        [Description("The control that gets rounded corners.")]
        public Control TargetControl
        {
            get { return control; }
            set
            {
                if (control != null)
                {
                    control.SizeChanged -= Control_SizeChanged;
                }

                control = value;

                if (control != null)
                {
                    control.SizeChanged += Control_SizeChanged;
                    ApplyRoundedCorners();
                }
            }
        }

        [Category("Appearance")]
        [Description("Corner radius in pixels.")]
        [DefaultValue(12)]
        public int CornerRadius
        {
            get { return cornerRadius; }
            set
            {
                cornerRadius = value < 0 ? 0 : value;
                ApplyRoundedCorners();
            }
        }

        private void Control_SizeChanged(object sender, EventArgs e)
        {
            ApplyRoundedCorners();
        }

        private void ApplyRoundedCorners()
        {
            if (control == null || control.Width <= 0 || control.Height <= 0)
            {
                return;
            }

            IntPtr regionHandle = CreateRoundRectRgn(
                0, 0,
                control.Width + 1,
                control.Height + 1,
                cornerRadius * 2,
                cornerRadius * 2
            );

            control.Region = Region.FromHrgn(regionHandle);
            DeleteObject(regionHandle);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && control != null)
            {
                control.SizeChanged -= Control_SizeChanged;
                control = null;
            }

            base.Dispose(disposing);
        }
    }
}
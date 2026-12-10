using System.Drawing;
using System.Windows.Forms;

namespace AutoCare.Helpers
{
    public class NavButton : FlatButton
    {
        private bool isActive;

        public bool IsActive
        {
            get { return isActive; }
            set
            {
                isActive = value;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            base.OnPaint(pevent);

            if (isActive)
            {
                using (SolidBrush brush = new SolidBrush(ThemeHelper.CyanColor))
                {
                    pevent.Graphics.FillRectangle(brush, 0, 0, 3, Height);
                }
            }
        }
    }
}
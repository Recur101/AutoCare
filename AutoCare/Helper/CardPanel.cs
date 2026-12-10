using System.Drawing;
using System.Windows.Forms;

namespace AutoCare.Helpers
{
    public class CardPanel : Panel
    {
        public CardPanel()
        {
            SetStyle(ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            using (Pen pen = new Pen(ThemeHelper.BorderColor))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
            }
        }
    }
}
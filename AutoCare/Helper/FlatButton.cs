using System.Windows.Forms;

namespace AutoCare.Helpers
{
    public class FlatButton : Button
    {
        protected override bool ShowFocusCues
        {
            get { return false; }
        }

        public override void NotifyDefault(bool value)
        {
            base.NotifyDefault(false);
        }
    }
}
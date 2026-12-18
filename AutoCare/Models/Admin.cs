using System.Windows.Forms;
using AutoCare.Forms;

namespace AutoCare.Models
{
    public class Admin : User
    {
        public override Form CreateDashboard()
        {
            return new AdminForm(this);
        }
    }
}

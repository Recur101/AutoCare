using System.Windows.Forms;
using AutoCare.Forms;

namespace AutoCare.Models
{
    public class Customer : User
    {
        public override Form CreateDashboard()
        {
            return new CustomerForm(this);
        }
    }
}

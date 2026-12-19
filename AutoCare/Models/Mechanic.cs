using System.Windows.Forms;
using AutoCare.Forms;

namespace AutoCare.Models
{
    public class Mechanic : User
    {
        public string Specialization { get; set; }
        public string Experience { get; set; }
        public string Availability { get; set; }

        public override Form CreateDashboard()
        {
            return new MechanicForm(this);
        }
    }
}

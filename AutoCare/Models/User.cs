using System.Windows.Forms;

namespace AutoCare.Models
{
    public abstract class User
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public bool IsActive { get; set; } = true;

        public abstract Form CreateDashboard();
    }
}

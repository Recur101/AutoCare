using System;
using System.Windows.Forms;
using AutoCare.Helpers;
using AutoCare.Models;

namespace AutoCare.Forms
{
    public partial class AdminForm : Form
    {
        private Panel[] pages;
        private Button[] menu;
        private string[] titles;
        private string[] subtitles;
        private readonly User currentUser;
        private bool ready = false;

        public AdminForm() : this(null)
        {
        }

        public AdminForm(User user)
        {
            currentUser = user;

            InitializeComponent();
            ThemeHelper.Apply(this);

            pages = new Panel[]
            {
                pnlOverview, pnlMechanics, pnlCustomers, pnlServices,
                pnlParts, pnlJobs, pnlReports, pnlAccount
            };

            menu = new Button[]
            {
                btnMenuOverview, btnMenuMechanics, btnMenuCustomers, btnMenuServices,
                btnMenuParts, btnMenuJobs, btnMenuReports, btnMenuAccount
            };

            titles = new string[]
            {
                "Admin Dashboard",
                "Mechanics",
                "Customers",
                "Services",
                "Spare Parts",
                "Repair Jobs",
                "Reports",
                "My Account"
            };

            subtitles = new string[]
            {
                "Workshop activity at a glance",
                "Add, update and manage your mechanics",
                "View and manage customer accounts",
                "Manage the service catalog and prices",
                "Manage spare parts and stock levels",
                "Assign mechanics and follow every job",
                "Revenue, jobs and stock reports",
                "Your administrator account"
            };

            for (int i = 0; i < menu.Length; i++)
            {
                menu[i].Click += Menu_Click;
            }

            btnQuickAssign.Click += btnQuickAssign_Click;
            btnQuickAddMech.Click += btnQuickAddMech_Click;
            btnQuickParts.Click += btnQuickParts_Click;
            btnChangePassword.Click += btnChangePassword_Click;
            btnSignOut.Click += btnSignOut_Click;
            flowJobs.Resize += FlowJobs_Resize;

            InitializeAdminData();
            InitializeMechanicsPage();
            InitializeCustomersPage();
            InitializeServicesPage();
            InitializePartsPage();
            InitializeJobsPage();
            InitializeReportsPage();
            InitializeAccountPage();
            ApplyUserHeader();
            RefreshDashboardStats();
            ShowPage(0);
            ready = true;
        }

        private void ShowPage(int index)
        {
            if (ready)
            {
                ReloadAdminData();
            }

            ThemeHelper.ShowPage(pages, menu, index);
            lblPageTitle.Text = titles[index];
            lblPageSubtitle.Text = subtitles[index];
        }

        private void Menu_Click(object sender, EventArgs e)
        {
            int index = Array.IndexOf(menu, sender);
            if (index >= 0)
            {
                ShowPage(index);
            }
        }

        private void btnQuickAssign_Click(object sender, EventArgs e)
        {
            focusPending = true;
            ShowPage(5);
        }

        private void btnQuickAddMech_Click(object sender, EventArgs e)
        {
            ShowPage(1);
            txtMechName.Focus();
        }

        private void btnQuickParts_Click(object sender, EventArgs e)
        {
            ShowPage(4);
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            ShowPage(7);
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FlowJobs_Resize(object sender, EventArgs e)
        {
            foreach (Control c in flowJobs.Controls)
            {
                c.Width = flowJobs.ClientSize.Width - c.Margin.Horizontal;
            }
        }
    }
}
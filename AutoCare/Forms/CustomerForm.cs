using System;
using System.Drawing;
using System.Windows.Forms;
using AutoCare.Helpers;

namespace AutoCare.Forms
{
    public partial class CustomerForm : Form
    {
        private Panel[] pages;
        private Button[] menu;
        private string[] titles;
        private string[] subtitles;

        public CustomerForm()
        {
            InitializeComponent();
            ThemeHelper.Apply(this);

            pages = new Panel[] { pnlOverview, pnlVehicles, pnlRequest, pnlTrack, pnlHistory, pnlProfile };
            menu = new Button[] { btnMenuOverview, btnMenuVehicles, btnMenuRequest, btnMenuTrack, btnMenuHistory, btnMenuProfile };

            titles = new string[]
            {
                "Customer Dashboard",
                "My Vehicles",
                "Request Service",
                "Track Repair",
                "History and Payments",
                "My Profile"
            };

            subtitles = new string[]
            {
                "Your vehicles, repairs and payments at a glance",
                "Register and manage your vehicles",
                "Choose a service for one of your vehicles",
                "Follow the progress of your repair jobs",
                "Past repairs, invoices and payments",
                "Your account details"
            };

            lblUserName.Text = "Karim Uddin";
            lblUserEmail.Text = "karim@mail.com";
            lblStatus.Text = "User: Karim Uddin  |  Role: Customer  |  Database: AutoCareDB";

            flowJobs.Resize += FlowJobs_Resize;

            InitializeVehiclesPage();
            InitializeJobData();
            InitializeRequestPage();
            InitializeTrackPage();
            RefreshDashboardStats();
            ShowPage(0);
        }

        private void ShowPage(int index)
        {
            ThemeHelper.ShowPage(pages, menu, index);
            lblPageTitle.Text = titles[index];
            lblPageSubtitle.Text = subtitles[index];
        }

        private void btnMenuOverview_Click(object sender, EventArgs e)
        {
            ShowPage(0);
        }

        private void btnMenuVehicles_Click(object sender, EventArgs e)
        {
            ShowPage(1);
        }

        private void btnMenuRequest_Click(object sender, EventArgs e)
        {
            ShowPage(2);
        }

        private void btnMenuTrack_Click(object sender, EventArgs e)
        {
            ShowPage(3);
        }

        private void btnMenuHistory_Click(object sender, EventArgs e)
        {
            ShowPage(4);
        }

        private void btnMenuProfile_Click(object sender, EventArgs e)
        {
            ShowPage(5);
        }

        private void btnQuickAddVehicle_Click(object sender, EventArgs e)
        {
            ShowPage(1);
        }

        private void btnQuickRequest_Click(object sender, EventArgs e)
        {
            ShowPage(2);
        }

        private void btnQuickTrack_Click(object sender, EventArgs e)
        {
            ShowPage(3);
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Change password is available on the Profile page.",
                "AutoCare",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void SetCard(StatCard card, string title, string value, string caption, Color accent)
        {
            card.Title = title;
            card.Value = value;
            card.Caption = caption;
            card.AccentLineColor = accent;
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
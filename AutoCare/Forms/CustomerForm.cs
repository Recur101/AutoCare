using System;
using System.Drawing;
using System.Windows.Forms;
using AutoCare.Data;
using AutoCare.Helpers;
using AutoCare.Models;

namespace AutoCare.Forms
{
    public partial class CustomerForm : Form
    {
        private Panel[] pages;
        private Button[] menu;
        private string[] titles;
        private string[] subtitles;

        private Customer currentUser;
        private CustomerData customerData;
        private UserData userData = new UserData();

        public CustomerForm(Customer customer)
        {
            InitializeComponent();
            ThemeHelper.Apply(this);

            currentUser = customer;
            customerData = new CustomerData(customer.UserId);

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

            flowJobs.Resize += FlowJobs_Resize;

            InitializeVehiclesPage();
            InitializeJobData();
            InitializeRequestPage();
            InitializeTrackPage();
            InitializeHistoryPage();
            InitializeProfilePage();
            RefreshDashboardStats();
            ShowPage(0);
        }

        private void ReloadJobs()
        {
            customerData.LoadJobs(jobTable);
            customerData.LoadPayments(paymentTable);
            RefreshTrackCount();
            RefreshInvoiceCount();
        }

        private void ShowPage(int index)
        {
            ReloadJobs();

            if (index == 0)
            {
                RefreshDashboardStats();
            }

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
            ShowPage(5);
            txtCurrentPw.Focus();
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
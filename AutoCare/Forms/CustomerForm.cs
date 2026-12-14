using System;
using System.Drawing;
using System.Windows.Forms;
using AutoCare.Enums;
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

            LoadSampleStats();
            LoadSampleJobs();
            InitializeVehiclesPage();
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
                "Change password is added in Phase 2.",
                "AutoCare",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void LoadSampleStats()
        {
            SetCard(cardVehicles, "MY VEHICLES", "2", "Registered vehicles", ThemeHelper.CyanColor);
            SetCard(cardPending, "PENDING REQUESTS", "1", "Waiting for assignment", ThemeHelper.AmberColor);
            SetCard(cardActive, "ACTIVE JOBS", "1", "Being repaired now", ThemeHelper.BlueStatColor);
            SetCard(cardCompleted, "COMPLETED JOBS", "3", "Finished repairs", ThemeHelper.GreenStatColor);
            SetCard(cardDue, "PAYMENTS DUE", "1,500", "Tk waiting for payment", ThemeHelper.OrangeColor);
            SetCard(cardPaid, "TOTAL PAID", "4,300", "Tk paid so far", ThemeHelper.PurpleColor);
        }

        private void SetCard(StatCard card, string title, string value, string caption, Color accent)
        {
            card.Title = title;
            card.Value = value;
            card.Caption = caption;
            card.AccentLineColor = accent;
        }

        private void LoadSampleJobs()
        {
            JobCard[] cards = new JobCard[2];

            cards[0] = CreateJobCard(
                "Oil Change",
                "[Service]  DHA-1234  \u2022  Toyota Axio",
                "Engine oil and filter replacement.",
                JobStatus.IN_PROGRESS,
                "Mechanic: Rahim  \u2022  Updated today",
                "View Details");

            cards[1] = CreateJobCard(
                "Brake Check",
                "[Service]  CTG-5678  \u2022  Honda Civic",
                "Brake pads and brake fluid inspection.",
                JobStatus.COMPLETED,
                "Total Tk 1,500  \u2022  Payment due",
                "Pay Now");

            flowJobs.Controls.AddRange(cards);
        }

        private JobCard CreateJobCard(string title, string tag, string description, JobStatus status, string progress, string actionText)
        {
            JobCard card = new JobCard();
            card.JobTitle = title;
            card.JobTag = tag;
            card.Description = description;
            card.Status = status;
            card.ProgressText = progress;
            card.ActionText = actionText;
            card.Margin = new Padding(0, 0, 0, 12);
            card.Width = flowJobs.ClientSize.Width;
            return card;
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
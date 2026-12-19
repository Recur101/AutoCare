using System;
using System.Data;
using System.Windows.Forms;
using AutoCare.Data;
using AutoCare.Helpers;
using AutoCare.Models;

namespace AutoCare.Forms
{
    public partial class MechanicForm : Form
    {
        private Panel[] pages;
        private Button[] menu;
        private string[] titles;
        private string[] subtitles;

        private Mechanic currentUser;
        private MechanicData mechanicData;
        private UserData userData = new UserData();

        public MechanicForm(Mechanic mechanic)
        {
            InitializeComponent();
            ThemeHelper.Apply(this);

            currentUser = mechanic;
            mechanicData = new MechanicData(mechanic.UserId);

            pages = new Panel[] { pnlOverview, pnlJobs, pnlHistory, pnlProfile };
            menu = new Button[] { btnMenuOverview, btnMenuJobs, btnMenuHistory, btnMenuProfile };

            titles = new string[]
            {
                "Mechanic Dashboard",
                "My Jobs",
                "Work History",
                "My Profile"
            };

            subtitles = new string[]
            {
                "Your assigned jobs and workload at a glance",
                "Start jobs, add the parts you use and complete repairs",
                "Jobs you have finished",
                "Your account details and availability"
            };

            btnMenuOverview.Click += btnMenuOverview_Click;
            btnMenuJobs.Click += btnMenuJobs_Click;
            btnMenuHistory.Click += btnMenuHistory_Click;
            btnMenuProfile.Click += btnMenuProfile_Click;
            btnQuickStart.Click += btnQuickStart_Click;
            btnQuickJobs.Click += btnQuickJobs_Click;
            btnQuickHistory.Click += btnQuickHistory_Click;
            btnChangePassword.Click += btnChangePassword_Click;
            btnSignOut.Click += btnSignOut_Click;
            flowJobs.Resize += FlowJobs_Resize;

            InitializeJobData();
            InitializeJobsPage();
            InitializeHistoryPage();
            InitializeProfilePage();
            RefreshDashboardStats();
            ShowPage(0);
        }

        private void ReloadJobs()
        {
            mechanicData.LoadJobs(jobTable);
            mechanicData.LoadParts(partTable);
            mechanicData.LoadJobParts(jobPartTable);
            RefreshJobCount();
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

        private void btnMenuJobs_Click(object sender, EventArgs e)
        {
            ShowPage(1);
        }

        private void btnMenuHistory_Click(object sender, EventArgs e)
        {
            ShowPage(2);
        }

        private void btnMenuProfile_Click(object sender, EventArgs e)
        {
            ShowPage(3);
        }

        private void btnQuickStart_Click(object sender, EventArgs e)
        {
            DataView view = new DataView(jobTable);
            view.RowFilter = "Status = 'ASSIGNED'";
            view.Sort = "Assigned ASC, JobID ASC";

            if (view.Count == 0)
            {
                MessageBox.Show(
                    "You have no assigned jobs waiting to be started.",
                    "AutoCare",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            focusJobId = (int)view[0]["JobID"];
            ShowPage(1);
        }

        private void btnQuickJobs_Click(object sender, EventArgs e)
        {
            ShowPage(1);
        }

        private void btnQuickHistory_Click(object sender, EventArgs e)
        {
            ShowPage(2);
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            ShowPage(3);
            txtCurrentPw.Focus();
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
using System;
using System.Data;
using System.Windows.Forms;
using AutoCare.Enums;
using AutoCare.Helpers;

namespace AutoCare.Forms
{
    public partial class AdminForm
    {
        private DataView jobView;
        private string[] jobFilterItems;
        private int[] assignIds = new int[0];
        private int lastJobId = -2;

        private void InitializeJobsPage()
        {
            jobView = new DataView(jobTable);
            jobView.Sort = "Requested DESC, JobID DESC";

            string[] statusNames = Enum.GetNames(typeof(JobStatus));
            jobFilterItems = new string[statusNames.Length + 1];
            jobFilterItems[0] = "All Statuses";
            Array.Copy(statusNames, 0, jobFilterItems, 1, statusNames.Length);

            cmbJobFilter.DataSource = jobFilterItems;
            cmbJobFilter.SelectedIndex = 0;

            dgvJobs.DataSource = jobView;
            dgvJobs.Columns["JobID"].HeaderText = "Job #";
            dgvJobs.Columns["JobID"].FillWeight = 30;
            dgvJobs.Columns["CustomerID"].Visible = false;
            dgvJobs.Columns["Registration"].Visible = false;
            dgvJobs.Columns["MechanicID"].Visible = false;
            dgvJobs.Columns["Total"].Visible = false;
            dgvJobs.Columns["Customer"].FillWeight = 80;
            dgvJobs.Columns["Vehicle"].FillWeight = 80;
            dgvJobs.Columns["Service"].FillWeight = 80;
            dgvJobs.Columns["Mechanic"].FillWeight = 80;
            dgvJobs.Columns["Status"].FillWeight = 75;
            dgvJobs.Columns["Requested"].FillWeight = 65;
            dgvJobs.Columns["Requested"].DefaultCellStyle.Format = "dd MMM yyyy";

            LoadAssignChoices();
            lblJobMessage.Text = "";

            dgvJobs.CellFormatting += dgvJobs_CellFormatting;
            dgvJobs.SelectionChanged += dgvJobs_SelectionChanged;
            btnSearchJob.Click += btnSearchJob_Click;
            btnResetJob.Click += btnResetJob_Click;
            txtJobSearch.KeyDown += txtJobSearch_KeyDown;
            btnAssignJob.Click += btnAssignJob_Click;
            btnCancelJob.Click += btnCancelJob_Click;
            pnlJobs.Resize += pnlJobs_Resize;
            pnlJobs.VisibleChanged += pnlJobs_VisibleChanged;

            LayoutJobsPage();
            RefreshJobCount();
            RefreshJobDetail();
        }

        private void pnlJobs_Resize(object sender, EventArgs e)
        {
            LayoutJobsPage();
        }

        private void pnlJobs_VisibleChanged(object sender, EventArgs e)
        {
            if (!pnlJobs.Visible)
            {
                return;
            }

            LayoutJobsPage();
            LoadAssignChoices();

            if (focusPending)
            {
                focusPending = false;
                txtJobSearch.Clear();
                cmbJobFilter.SelectedIndex = Array.IndexOf(jobFilterItems, "PENDING");
                ApplyJobFilter();

                DataView pending = new DataView(jobTable);
                pending.RowFilter = "Status = 'PENDING'";
                pending.Sort = "Requested ASC, JobID ASC";

                if (pending.Count > 0)
                {
                    SelectGridRow(dgvJobs, "JobID", (int)pending[0]["JobID"]);
                }
            }
            else if (focusJobId >= 0)
            {
                txtJobSearch.Clear();
                cmbJobFilter.SelectedIndex = 0;
                ApplyJobFilter();
                SelectGridRow(dgvJobs, "JobID", focusJobId);
                focusJobId = -1;
            }

            RefreshJobDetail();
        }

        private void LayoutJobsPage()
        {
            int width = pnlJobs.ClientSize.Width;

            if (width < 600 || pnlJobs.ClientSize.Height < 300)
            {
                return;
            }

            pnlJobFilter.SetBounds(24, 20, width - 48, 64);
            LayoutCards(pnlJobs, pnlJobList, pnlJobDetail, 100, 0);

            int buttonTop = pnlJobDetail.Height - 12 - btnAssignJob.Height;
            btnAssignJob.Top = buttonTop;
            btnCancelJob.Top = buttonTop;
            lblJobMessage.Top = buttonTop - 6 - lblJobMessage.Height;
        }

        private void LoadAssignChoices()
        {
            int previousId = -1;

            if (cmbAssignMech.SelectedIndex >= 0 && cmbAssignMech.SelectedIndex < assignIds.Length)
            {
                previousId = assignIds[cmbAssignMech.SelectedIndex];
            }

            int count = 0;

            foreach (DataRow row in mechanicTable.Rows)
            {
                if ((bool)row["IsActive"])
                {
                    count++;
                }
            }

            assignIds = new int[count];
            string[] labels = new string[count];
            int index = 0;
            int restore = -1;

            foreach (DataRow row in mechanicTable.Rows)
            {
                if (!(bool)row["IsActive"])
                {
                    continue;
                }

                int id = (int)row["MechanicID"];
                string note = row["ActiveJobs"] + "/" + MaxActiveJobs + " jobs";

                if (row["Availability"].ToString() == "ON_LEAVE")
                {
                    note += ", on leave";
                }

                assignIds[index] = id;
                labels[index] = row["Name"] + "  (" + note + ")";

                if (id == previousId)
                {
                    restore = index;
                }

                index++;
            }

            cmbAssignMech.DataSource = labels;
            cmbAssignMech.SelectedIndex = restore;
        }

        private DataRow FindJobRow(int id)
        {
            foreach (DataRow row in jobTable.Rows)
            {
                if ((int)row["JobID"] == id)
                {
                    return row;
                }
            }

            return null;
        }

        private void ApplyJobFilter()
        {
            string text = EscapeFilterText(txtJobSearch.Text.Trim());
            string status = cmbJobFilter.SelectedItem.ToString();
            string filter = "";

            if (text.Length > 0)
            {
                filter = "(Customer LIKE '%" + text + "%' OR Registration LIKE '%" + text +
                    "%' OR Vehicle LIKE '%" + text + "%' OR Service LIKE '%" + text +
                    "%' OR Mechanic LIKE '%" + text + "%')";
            }

            if (status != "All Statuses")
            {
                if (filter.Length > 0)
                {
                    filter += " AND ";
                }

                filter += "Status = '" + status + "'";
            }

            jobView.RowFilter = filter;
            RefreshJobCount();
            RefreshJobDetail();
        }

        private void RefreshJobCount()
        {
            int count = jobView.Count;
            lblJobCount.Text = count == 1 ? "1 job" : count + " jobs";
            lblNoJobs.Visible = count == 0;
            lblNoJobs.BringToFront();
        }

        private void btnSearchJob_Click(object sender, EventArgs e)
        {
            ApplyJobFilter();
        }

        private void btnResetJob_Click(object sender, EventArgs e)
        {
            txtJobSearch.Clear();
            cmbJobFilter.SelectedIndex = 0;
            ApplyJobFilter();
        }

        private void txtJobSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ApplyJobFilter();
            }
        }

        private void dgvJobs_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.Value == null)
            {
                return;
            }

            string column = dgvJobs.Columns[e.ColumnIndex].Name;

            if (column == "Status")
            {
                string status = e.Value.ToString();
                e.CellStyle.ForeColor = ThemeHelper.StatusColor((JobStatus)Enum.Parse(typeof(JobStatus), status));
                e.Value = status.Replace("_", " ");
                e.FormattingApplied = true;
            }
            else if (column == "Mechanic" && e.Value.ToString() == "Not assigned")
            {
                e.CellStyle.ForeColor = ThemeHelper.MutedColor;
            }
        }

        private void dgvJobs_SelectionChanged(object sender, EventArgs e)
        {
            int jobId = GetSelectedId(dgvJobs, "JobID");

            if (jobId != lastJobId)
            {
                lastJobId = jobId;
                lblJobMessage.Text = "";
            }

            RefreshJobDetail();
        }

        private string PaymentSummary(int jobId)
        {
            foreach (DataRow row in paymentTable.Rows)
            {
                if ((int)row["JobID"] == jobId)
                {
                    return "Paid " + FormatMoney((decimal)row["Amount"]) + " by " +
                        row["Method"].ToString().Replace("_", " ") + " on " +
                        ((DateTime)row["Date"]).ToString("dd MMM yyyy");
                }
            }

            return "Not paid yet";
        }

        private void RefreshJobDetail()
        {
            int jobId = GetSelectedId(dgvJobs, "JobID");
            DataRow job = jobId < 0 ? null : FindJobRow(jobId);

            if (job == null)
            {
                lblJobName.Text = "No job selected";
                lblJobTag.Text = "";
                lblJobStatusLine.Text = "";
                lblJobInfo.Text = "Select a job from the list.";
                cmbAssignMech.Enabled = false;
                btnAssignJob.Enabled = false;
                btnAssignJob.Text = "Assign Mechanic";
                btnCancelJob.Enabled = false;
                return;
            }

            string status = job["Status"].ToString();
            string payment = status == "CANCELLED" ? "-" : PaymentSummary(jobId);

            lblJobName.Text = "#" + jobId + "  " + job["Service"];
            lblJobTag.Text = job["Registration"] + "  \u2022  " + job["Vehicle"];
            lblJobStatusLine.Text = "\u25CF " + status.Replace("_", " ");
            lblJobStatusLine.ForeColor = ThemeHelper.StatusColor((JobStatus)Enum.Parse(typeof(JobStatus), status));
            lblJobInfo.Text =
                "Customer: " + job["Customer"] + Environment.NewLine +
                "Requested: " + ((DateTime)job["Requested"]).ToString("dd MMM yyyy") + Environment.NewLine +
                "Mechanic: " + job["Mechanic"] + Environment.NewLine +
                "Total: " + FormatMoney((decimal)job["Total"]) + Environment.NewLine +
                "Payment: " + payment;

            bool open = status == "PENDING" || status == "ASSIGNED";
            cmbAssignMech.Enabled = open;
            btnAssignJob.Enabled = open;
            btnAssignJob.Text = status == "ASSIGNED" ? "Reassign Mechanic" : "Assign Mechanic";
            btnCancelJob.Enabled = open;
        }

        private void btnAssignJob_Click(object sender, EventArgs e)
        {
            int jobId = GetSelectedId(dgvJobs, "JobID");
            DataRow job = jobId < 0 ? null : FindJobRow(jobId);

            if (job == null)
            {
                ShowMessage(lblJobMessage, "Select a job from the list.", true);
                return;
            }

            string status = job["Status"].ToString();

            if (status != "PENDING" && status != "ASSIGNED")
            {
                ShowMessage(lblJobMessage, "Only a pending or assigned job can be assigned.", true);
                return;
            }

            if (cmbAssignMech.SelectedIndex < 0 || cmbAssignMech.SelectedIndex >= assignIds.Length)
            {
                cmbAssignMech.Focus();
                ShowMessage(lblJobMessage, "Select a mechanic.", true);
                return;
            }

            int mechId = assignIds[cmbAssignMech.SelectedIndex];
            DataRow mech = FindMechanicRow(mechId);
            string name = mech["Name"].ToString();

            if (!(bool)mech["IsActive"])
            {
                ShowMessage(lblJobMessage, name + " is deactivated.", true);
                return;
            }

            if (mech["Availability"].ToString() == "ON_LEAVE")
            {
                ShowMessage(lblJobMessage, name + " is on leave and cannot take new jobs.", true);
                return;
            }

            if (job["MechanicID"] != DBNull.Value && (int)job["MechanicID"] == mechId)
            {
                ShowMessage(lblJobMessage, "This job is already assigned to " + name + ".", true);
                return;
            }

            if ((int)mech["ActiveJobs"] >= MaxActiveJobs)
            {
                ShowMessage(lblJobMessage, name + " already has " + MaxActiveJobs + " active jobs, which is the limit.", true);
                return;
            }

            bool reassign = status == "ASSIGNED";

            bool assigned;

            try
            {
                assigned = adminData.AssignMechanic(jobId, mechId, adminId, reassign);
            }
            catch (Exception ex)
            {
                ShowMessage(lblJobMessage, "Database error: " + ex.Message, true);
                return;
            }

            if (!assigned)
            {
                ReloadAdminData();
                SelectGridRow(dgvJobs, "JobID", jobId);
                RefreshJobDetail();
                ShowMessage(lblJobMessage, "This job changed or the mechanic is unavailable. The list has been refreshed.", true);
                return;
            }

            job["MechanicID"] = mechId;
            job["Mechanic"] = name;
            job["Status"] = "ASSIGNED";

            RefreshDashboardStats();
            LoadAssignChoices();
            RefreshJobCount();
            SelectGridRow(dgvJobs, "JobID", jobId);
            RefreshJobDetail();
            ShowMessage(lblJobMessage, "Job #" + jobId + (reassign ? " reassigned to " : " assigned to ") + name + ".", false);
        }

        private void btnCancelJob_Click(object sender, EventArgs e)
        {
            int jobId = GetSelectedId(dgvJobs, "JobID");
            DataRow job = jobId < 0 ? null : FindJobRow(jobId);

            if (job == null)
            {
                ShowMessage(lblJobMessage, "Select a job from the list.", true);
                return;
            }

            string status = job["Status"].ToString();

            if (status != "PENDING" && status != "ASSIGNED")
            {
                ShowMessage(lblJobMessage, "Only a pending or assigned job can be cancelled.", true);
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Cancel job #" + jobId + " (" + job["Service"] + " for " + job["Customer"] + ")?",
                "AutoCare",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            bool cancelled;

            try
            {
                cancelled = adminData.CancelJob(jobId, adminId);
            }
            catch (Exception ex)
            {
                ShowMessage(lblJobMessage, "Database error: " + ex.Message, true);
                return;
            }

            if (!cancelled)
            {
                ReloadAdminData();
                SelectGridRow(dgvJobs, "JobID", jobId);
                RefreshJobDetail();
                ShowMessage(lblJobMessage, "This job can no longer be cancelled. The list has been refreshed.", true);
                return;
            }

            job["Status"] = "CANCELLED";

            RefreshDashboardStats();
            LoadAssignChoices();
            RefreshJobCount();
            SelectGridRow(dgvJobs, "JobID", jobId);
            RefreshJobDetail();
            ShowMessage(lblJobMessage, "Job #" + jobId + " cancelled.", false);
        }
    }
}
using System;
using System.Data;
using System.Windows.Forms;
using AutoCare.Enums;
using AutoCare.Helpers;

namespace AutoCare.Forms
{
    public partial class MechanicForm
    {
        private const string ActiveStatusFilter = "(Status = 'ASSIGNED' OR Status = 'IN_PROGRESS')";

        private DataView jobView;
        private DataView jobPartView;
        private int[] partIds = new int[0];
        private int lastJobId = -2;

        private void InitializeJobsPage()
        {
            jobView = new DataView(jobTable);
            jobView.RowFilter = ActiveStatusFilter;
            jobView.Sort = "Status DESC, Assigned ASC";

            string[] filterItems = new string[] { "All Active", "ASSIGNED", "IN_PROGRESS" };
            cmbJobFilter.DataSource = filterItems;
            cmbJobFilter.SelectedIndex = 0;

            dgvJobs.DataSource = jobView;
            dgvJobs.Columns["JobID"].HeaderText = "Job #";
            dgvJobs.Columns["JobID"].FillWeight = 35;
            dgvJobs.Columns["Registration"].Visible = false;
            dgvJobs.Columns["Finished"].Visible = false;
            dgvJobs.Columns["ServicePrice"].Visible = false;
            dgvJobs.Columns["Total"].Visible = false;
            dgvJobs.Columns["Customer"].FillWeight = 85;
            dgvJobs.Columns["Vehicle"].FillWeight = 85;
            dgvJobs.Columns["Service"].FillWeight = 85;
            dgvJobs.Columns["Status"].FillWeight = 80;
            dgvJobs.Columns["Assigned"].FillWeight = 70;
            dgvJobs.Columns["Assigned"].DefaultCellStyle.Format = "dd MMM yyyy";

            dgvJobParts.RowTemplate.Height = 28;
            dgvJobParts.ColumnHeadersHeight = 28;

            jobPartView = new DataView(jobPartTable);
            jobPartView.RowFilter = "JobID = -1";

            dgvJobParts.DataSource = jobPartView;
            dgvJobParts.Columns["JobID"].Visible = false;
            dgvJobParts.Columns["UnitPrice"].Visible = false;
            dgvJobParts.Columns["Part"].FillWeight = 120;
            dgvJobParts.Columns["Quantity"].HeaderText = "Qty";
            dgvJobParts.Columns["Quantity"].FillWeight = 40;
            dgvJobParts.Columns["LineTotal"].HeaderText = "Price (Tk)";
            dgvJobParts.Columns["LineTotal"].FillWeight = 70;
            dgvJobParts.Columns["LineTotal"].DefaultCellStyle.Format = "N0";
            dgvJobParts.Columns["LineTotal"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvJobParts.Columns["LineTotal"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvJobParts.DefaultCellStyle.SelectionBackColor = ThemeHelper.PanelColor;
            dgvJobParts.DefaultCellStyle.SelectionForeColor = ThemeHelper.TextColor;
            dgvJobParts.TabStop = false;

            string[] quantities = new string[10];

            for (int i = 0; i < quantities.Length; i++)
            {
                quantities[i] = (i + 1).ToString();
            }

            cmbQty.DataSource = quantities;
            cmbQty.SelectedIndex = 0;

            LoadPartChoices();
            lblJobMessage.Text = "";

            dgvJobs.CellFormatting += dgvJobs_CellFormatting;
            dgvJobs.SelectionChanged += dgvJobs_SelectionChanged;
            dgvJobs.CellDoubleClick += dgvJobs_CellDoubleClick;
            btnSearchJob.Click += btnSearchJob_Click;
            btnResetJob.Click += btnResetJob_Click;
            txtJobSearch.KeyDown += txtJobSearch_KeyDown;
            btnStartJob.Click += btnStartJob_Click;
            btnCompleteJob.Click += btnCompleteJob_Click;
            btnAddPart.Click += btnAddPart_Click;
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
            LoadPartChoices();

            if (focusJobId >= 0)
            {
                txtJobSearch.Clear();
                cmbJobFilter.SelectedIndex = 0;
                ApplyJobFilter();
                SelectGridRow(dgvJobs, focusJobId);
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

            int buttonTop = pnlJobDetail.Height - 12 - btnStartJob.Height;
            btnStartJob.Top = buttonTop;
            btnCompleteJob.Top = buttonTop;
            lblJobMessage.Top = buttonTop - 6 - lblJobMessage.Height;
        }

        private void LoadPartChoices()
        {
            int previousId = -1;

            if (cmbPart.SelectedIndex >= 0 && cmbPart.SelectedIndex < partIds.Length)
            {
                previousId = partIds[cmbPart.SelectedIndex];
            }

            int count = partTable.Rows.Count;
            partIds = new int[count];
            string[] labels = new string[count];
            int restore = -1;

            for (int i = 0; i < count; i++)
            {
                DataRow row = partTable.Rows[i];
                int stock = (int)row["Stock"];
                partIds[i] = (int)row["PartID"];

                labels[i] = row["Part"] + "  -  Tk " + ((decimal)row["Price"]).ToString("N0") +
                    (stock == 0 ? "  (out of stock)" : "  (stock " + stock + ")");

                if (partIds[i] == previousId)
                {
                    restore = i;
                }
            }

            cmbPart.DataSource = labels;
            cmbPart.SelectedIndex = restore;
        }

        private void ApplyJobFilter()
        {
            string text = EscapeFilterText(txtJobSearch.Text.Trim());
            string status = cmbJobFilter.SelectedItem.ToString();
            string filter = ActiveStatusFilter;

            if (text.Length > 0)
            {
                filter += " AND (Registration LIKE '%" + text + "%' OR Customer LIKE '%" + text +
                    "%' OR Vehicle LIKE '%" + text + "%' OR Service LIKE '%" + text + "%')";
            }

            if (status != "All Active")
            {
                filter += " AND Status = '" + status + "'";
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

            if (dgvJobs.Columns[e.ColumnIndex].Name == "Status")
            {
                string status = e.Value.ToString();
                e.CellStyle.ForeColor = ThemeHelper.StatusColor((JobStatus)Enum.Parse(typeof(JobStatus), status));
                e.Value = status.Replace("_", " ");
                e.FormattingApplied = true;
            }
        }

        private void dgvJobs_SelectionChanged(object sender, EventArgs e)
        {
            int jobId = GetSelectedJobId(dgvJobs);

            if (jobId != lastJobId)
            {
                lastJobId = jobId;
                lblJobMessage.Text = "";

                if (cmbQty.Items.Count > 0)
                {
                    cmbQty.SelectedIndex = 0;
                }
            }

            RefreshJobDetail();
        }

        private void dgvJobs_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int jobId = GetSelectedJobId(dgvJobs);

            if (e.RowIndex < 0 || jobId < 0)
            {
                return;
            }

            string problem = mechanicData.GetProblem(jobId);

            if (problem == "")
            {
                problem = "The customer did not describe a problem.";
            }

            MessageBox.Show(problem, "Job #" + jobId, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void RefreshJobDetail()
        {
            int jobId = GetSelectedJobId(dgvJobs);
            DataRow job = jobId < 0 ? null : FindJobRow(jobId);

            if (job == null)
            {
                lblJobName.Text = "No job selected";
                lblJobTag.Text = "";
                lblJobInfo.Text = "Select a job from the list.";
                jobPartView.RowFilter = "JobID = -1";
                btnStartJob.Enabled = false;
                btnCompleteJob.Enabled = false;
                btnAddPart.Enabled = false;
                cmbPart.Enabled = false;
                cmbQty.Enabled = false;
                return;
            }

            string status = job["Status"].ToString();

            lblJobName.Text = "#" + jobId + "  " + job["Service"];
            lblJobTag.Text = job["Registration"] + "  \u2022  " + job["Vehicle"];
            lblJobInfo.Text =
                "Customer: " + job["Customer"] + Environment.NewLine +
                "Assigned: " + ((DateTime)job["Assigned"]).ToString("dd MMM yyyy") + Environment.NewLine +
                "Total so far: " + FormatMoney((decimal)job["Total"]);

            jobPartView.RowFilter = "JobID = " + jobId;

            bool inProgress = status == "IN_PROGRESS";
            btnStartJob.Enabled = status == "ASSIGNED";
            btnCompleteJob.Enabled = inProgress;
            btnAddPart.Enabled = inProgress;
            cmbPart.Enabled = inProgress;
            cmbQty.Enabled = inProgress;
        }

        private DataRow FindPartRow(int partId)
        {
            foreach (DataRow row in partTable.Rows)
            {
                if ((int)row["PartID"] == partId)
                {
                    return row;
                }
            }

            return null;
        }

        private void btnStartJob_Click(object sender, EventArgs e)
        {
            int jobId = GetSelectedJobId(dgvJobs);
            DataRow job = jobId < 0 ? null : FindJobRow(jobId);

            if (job == null)
            {
                ShowMessage(lblJobMessage, "Select a job from the list.", true);
                return;
            }

            if (job["Status"].ToString() != "ASSIGNED")
            {
                ShowMessage(lblJobMessage, "Only an assigned job can be started.", true);
                return;
            }

            if (currentUser.Availability == "ON_LEAVE")
            {
                ShowMessage(lblJobMessage, "You are set to ON LEAVE. Change your availability on the Profile page first.", true);
                return;
            }

            bool started;

            try
            {
                started = mechanicData.StartJob(jobId);
                ReloadJobs();
                RefreshDashboardStats();
            }
            catch (Exception ex)
            {
                ShowMessage(lblJobMessage, "Database error: " + ex.Message, true);
                return;
            }

            SelectGridRow(dgvJobs, jobId);

            if (!started)
            {
                ShowMessage(lblJobMessage, "This job changed. The list has been refreshed.", true);
                return;
            }

            RefreshJobDetail();
            ShowMessage(lblJobMessage, "Job #" + jobId + " started.", false);
        }

        private void btnCompleteJob_Click(object sender, EventArgs e)
        {
            int jobId = GetSelectedJobId(dgvJobs);
            DataRow job = jobId < 0 ? null : FindJobRow(jobId);

            if (job == null)
            {
                ShowMessage(lblJobMessage, "Select a job from the list.", true);
                return;
            }

            if (job["Status"].ToString() != "IN_PROGRESS")
            {
                ShowMessage(lblJobMessage, "Only a job that is in progress can be completed.", true);
                return;
            }

            decimal total = (decimal)job["Total"];

            DialogResult answer = MessageBox.Show(
                "Mark job #" + jobId + " (" + job["Service"] + ") as completed?\nThe customer will be asked to pay " + FormatMoney(total) + ".",
                "AutoCare",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            bool completed;

            try
            {
                completed = mechanicData.CompleteJob(jobId);
                ReloadJobs();
                RefreshDashboardStats();
            }
            catch (Exception ex)
            {
                ShowMessage(lblJobMessage, "Database error: " + ex.Message, true);
                return;
            }

            RefreshJobDetail();

            if (!completed)
            {
                ShowMessage(lblJobMessage, "This job changed. The list has been refreshed.", true);
                return;
            }

            ShowMessage(lblJobMessage, "Job #" + jobId + " completed. Total " + FormatMoney(total) + ".", false);
        }

        private void btnAddPart_Click(object sender, EventArgs e)
        {
            int jobId = GetSelectedJobId(dgvJobs);
            DataRow job = jobId < 0 ? null : FindJobRow(jobId);

            if (job == null)
            {
                ShowMessage(lblJobMessage, "Select a job from the list.", true);
                return;
            }

            if (job["Status"].ToString() != "IN_PROGRESS")
            {
                ShowMessage(lblJobMessage, "Parts can only be added to a job that is in progress.", true);
                return;
            }

            if (cmbPart.SelectedIndex < 0 || cmbPart.SelectedIndex >= partIds.Length)
            {
                cmbPart.Focus();
                ShowMessage(lblJobMessage, "Select the part you used.", true);
                return;
            }

            if (cmbQty.SelectedIndex < 0)
            {
                cmbQty.Focus();
                ShowMessage(lblJobMessage, "Select the quantity.", true);
                return;
            }

            int quantity = cmbQty.SelectedIndex + 1;
            DataRow part = FindPartRow(partIds[cmbPart.SelectedIndex]);
            int stock = (int)part["Stock"];
            string partName = part["Part"].ToString();

            if (stock == 0)
            {
                ShowMessage(lblJobMessage, partName + " is out of stock.", true);
                return;
            }

            if (quantity > stock)
            {
                ShowMessage(lblJobMessage, "Only " + stock + " of " + partName + " in stock.", true);
                return;
            }

            int partId = partIds[cmbPart.SelectedIndex];
            bool added;

            try
            {
                added = mechanicData.AddPart(jobId, partId, quantity);
                ReloadJobs();
                LoadPartChoices();
                RefreshDashboardStats();
            }
            catch (Exception ex)
            {
                ShowMessage(lblJobMessage, "Database error: " + ex.Message, true);
                return;
            }

            SelectGridRow(dgvJobs, jobId);
            cmbQty.SelectedIndex = 0;
            RefreshJobDetail();

            if (!added)
            {
                ShowMessage(lblJobMessage, "Not enough stock left. The list has been refreshed.", true);
                return;
            }

            int left = (int)FindPartRow(partId)["Stock"];

            string note = "Added " + quantity + " x " + partName + ". Stock left: " + left + ".";

            if (left <= 3)
            {
                note += " Low stock.";
            }

            ShowMessage(lblJobMessage, note, false);
        }
    }
}
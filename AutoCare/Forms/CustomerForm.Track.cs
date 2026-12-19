using System;
using System.Data;
using System.Text;
using System.Windows.Forms;
using AutoCare.Enums;
using AutoCare.Helpers;

namespace AutoCare.Forms
{
    public partial class CustomerForm
    {
        private DataView trackView;
        private int lastTrackJobId = -2;

        private void InitializeTrackPage()
        {
            trackView = new DataView(jobTable);
            trackView.Sort = "Requested DESC, JobID DESC";

            string[] statusNames = Enum.GetNames(typeof(JobStatus));
            string[] filterItems = new string[statusNames.Length + 1];
            filterItems[0] = "All Statuses";
            Array.Copy(statusNames, 0, filterItems, 1, statusNames.Length);

            cmbTrackFilter.DataSource = filterItems;
            cmbTrackFilter.SelectedIndex = 0;

            dgvTrack.DataSource = trackView;
            dgvTrack.Columns["JobID"].HeaderText = "Job #";
            dgvTrack.Columns["JobID"].FillWeight = 35;
            dgvTrack.Columns["Registration"].Visible = false;
            dgvTrack.Columns["Mechanic"].Visible = false;
            dgvTrack.Columns["Total"].Visible = false;
            dgvTrack.Columns["Payment"].Visible = false;
            dgvTrack.Columns["Vehicle"].FillWeight = 90;
            dgvTrack.Columns["Service"].FillWeight = 90;
            dgvTrack.Columns["Status"].FillWeight = 80;
            dgvTrack.Columns["Requested"].FillWeight = 70;
            dgvTrack.Columns["Requested"].DefaultCellStyle.Format = "dd MMM yyyy";

            lblTrackMessage.Text = "";

            dgvTrack.CellFormatting += dgvTrack_CellFormatting;
            dgvTrack.SelectionChanged += dgvTrack_SelectionChanged;
            btnSearchTrack.Click += btnSearchTrack_Click;
            btnResetTrack.Click += btnResetTrack_Click;
            txtTrackSearch.KeyDown += txtTrackSearch_KeyDown;
            btnCancelRequest.Click += btnCancelRequest_Click;
            pnlTrack.Resize += pnlTrack_Resize;
            pnlTrack.VisibleChanged += pnlTrack_VisibleChanged;

            LayoutTrackPage();
            RefreshTrackCount();
            RefreshTrackDetail();
        }

        private void pnlTrack_Resize(object sender, EventArgs e)
        {
            LayoutTrackPage();
        }

        private void pnlTrack_VisibleChanged(object sender, EventArgs e)
        {
            if (!pnlTrack.Visible)
            {
                return;
            }

            LayoutTrackPage();

            if (focusJobId >= 0)
            {
                txtTrackSearch.Clear();
                cmbTrackFilter.SelectedIndex = 0;
                ApplyTrackFilter();
                SelectGridRow(dgvTrack, focusJobId);
                focusJobId = -1;
            }

            RefreshTrackDetail();
        }

        private void LayoutTrackPage()
        {
            int width = pnlTrack.ClientSize.Width;

            if (width < 600 || pnlTrack.ClientSize.Height < 300)
            {
                return;
            }

            pnlTrackFilter.SetBounds(24, 20, width - 48, 64);
            LayoutCards(pnlTrack, pnlTrackList, pnlTrackDetail, 100, 0);

            int buttonTop = pnlTrackDetail.Height - 20 - btnCancelRequest.Height;
            btnCancelRequest.Top = buttonTop;
            lblTrackMessage.Top = buttonTop - 6 - lblTrackMessage.Height;
        }

        private string EscapeTrackText(string text)
        {
            StringBuilder builder = new StringBuilder();

            foreach (char c in text)
            {
                if (c == '\'')
                {
                    builder.Append("''");
                }
                else if (c == '[' || c == ']' || c == '*' || c == '%')
                {
                    builder.Append('[').Append(c).Append(']');
                }
                else
                {
                    builder.Append(c);
                }
            }

            return builder.ToString();
        }

        private void ApplyTrackFilter()
        {
            string text = EscapeTrackText(txtTrackSearch.Text.Trim());
            string status = cmbTrackFilter.SelectedItem.ToString();
            string filter = "";

            if (text.Length > 0)
            {
                filter = "(Registration LIKE '%" + text + "%' OR Vehicle LIKE '%" + text + "%' OR Service LIKE '%" + text + "%')";
            }

            if (status != "All Statuses")
            {
                if (filter.Length > 0)
                {
                    filter += " AND ";
                }

                filter += "Status = '" + status + "'";
            }

            trackView.RowFilter = filter;
            RefreshTrackCount();
            RefreshTrackDetail();
        }

        private void RefreshTrackCount()
        {
            int count = trackView.Count;
            lblTrackCount.Text = count == 1 ? "1 job" : count + " jobs";
            lblNoJobs.Visible = count == 0;
            lblNoJobs.BringToFront();
        }

        private void btnSearchTrack_Click(object sender, EventArgs e)
        {
            ApplyTrackFilter();
        }

        private void btnResetTrack_Click(object sender, EventArgs e)
        {
            txtTrackSearch.Clear();
            cmbTrackFilter.SelectedIndex = 0;
            ApplyTrackFilter();
        }

        private void txtTrackSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ApplyTrackFilter();
            }
        }

        private void dgvTrack_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.Value == null)
            {
                return;
            }

            if (dgvTrack.Columns[e.ColumnIndex].Name == "Status")
            {
                string status = e.Value.ToString();
                e.CellStyle.ForeColor = ThemeHelper.StatusColor((JobStatus)Enum.Parse(typeof(JobStatus), status));
                e.Value = status.Replace("_", " ");
                e.FormattingApplied = true;
            }
        }

        private void dgvTrack_SelectionChanged(object sender, EventArgs e)
        {
            int jobId = GetSelectedJobId(dgvTrack);

            if (jobId != lastTrackJobId)
            {
                lastTrackJobId = jobId;
                lblTrackMessage.Text = "";
            }

            RefreshTrackDetail();
        }

        private int StepFor(string status)
        {
            switch (status)
            {
                case "PENDING":
                    return 0;
                case "ASSIGNED":
                    return 1;
                case "IN_PROGRESS":
                    return 2;
                case "COMPLETED":
                    return 3;
                case "PAID":
                    return 4;
                default:
                    return -1;
            }
        }

        private void RefreshTrackDetail()
        {
            int jobId = GetSelectedJobId(dgvTrack);
            DataRow row = jobId < 0 ? null : FindJobRow(jobId);

            if (row == null)
            {
                lblTrackJobName.Text = "No job selected";
                lblTrackJobTag.Text = "";
                lblTrackInfo.Text = "Select a job from the list to see its progress.";
                statusTracker.CurrentStep = -1;
                statusTracker.Cancelled = false;
                btnCancelRequest.Enabled = false;
                return;
            }

            string status = row["Status"].ToString();

            lblTrackJobName.Text = "#" + jobId + "  " + row["Service"];
            lblTrackJobTag.Text = row["Registration"] + "  \u2022  " + row["Vehicle"];
            lblTrackInfo.Text =
                "Mechanic: " + row["Mechanic"] + Environment.NewLine +
                "Requested: " + ((DateTime)row["Requested"]).ToString("dd MMM yyyy") + Environment.NewLine +
                "Total: " + FormatMoney((decimal)row["Total"]);

            statusTracker.Cancelled = status == "CANCELLED";
            statusTracker.CurrentStep = StepFor(status);
            btnCancelRequest.Enabled = status == "PENDING" || status == "ASSIGNED";
        }

        private void btnCancelRequest_Click(object sender, EventArgs e)
        {
            int jobId = GetSelectedJobId(dgvTrack);
            DataRow row = jobId < 0 ? null : FindJobRow(jobId);

            if (row == null)
            {
                ShowMessage(lblTrackMessage, "Select a job from the list.", true);
                return;
            }

            string status = row["Status"].ToString();

            if (status != "PENDING" && status != "ASSIGNED")
            {
                ShowMessage(lblTrackMessage, "Only pending or assigned requests can be cancelled.", true);
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Cancel request #" + jobId + " (" + row["Service"] + ")?",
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
                cancelled = customerData.CancelJob(jobId);
                ReloadJobs();
            }
            catch (Exception ex)
            {
                ShowMessage(lblTrackMessage, "Database error: " + ex.Message, true);
                return;
            }

            SelectGridRow(dgvTrack, jobId);

            if (!cancelled)
            {
                ShowMessage(lblTrackMessage, "The workshop already started this job, so it cannot be cancelled.", true);
                return;
            }

            RefreshDashboardStats();
            RefreshTrackDetail();
            ShowMessage(lblTrackMessage, "Request #" + jobId + " cancelled.", false);
        }
    }
}
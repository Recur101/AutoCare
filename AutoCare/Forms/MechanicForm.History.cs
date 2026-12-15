using System;
using System.Data;
using System.Windows.Forms;
using AutoCare.Enums;
using AutoCare.Helpers;

namespace AutoCare.Forms
{
    public partial class MechanicForm
    {
        private DataView historyView;
        private DataView historyPartView;

        private void InitializeHistoryPage()
        {
            historyView = new DataView(jobTable);
            historyView.RowFilter = "Status = 'COMPLETED' OR Status = 'PAID'";
            historyView.Sort = "Finished DESC, JobID DESC";

            dgvHistory.DataSource = historyView;
            dgvHistory.Columns["JobID"].HeaderText = "Job #";
            dgvHistory.Columns["JobID"].FillWeight = 35;
            dgvHistory.Columns["Registration"].Visible = false;
            dgvHistory.Columns["Assigned"].Visible = false;
            dgvHistory.Columns["ServicePrice"].Visible = false;
            dgvHistory.Columns["Customer"].FillWeight = 85;
            dgvHistory.Columns["Vehicle"].FillWeight = 85;
            dgvHistory.Columns["Service"].FillWeight = 85;
            dgvHistory.Columns["Status"].FillWeight = 75;
            dgvHistory.Columns["Finished"].FillWeight = 70;
            dgvHistory.Columns["Finished"].DefaultCellStyle.Format = "dd MMM yyyy";
            dgvHistory.Columns["Total"].HeaderText = "Total (Tk)";
            dgvHistory.Columns["Total"].FillWeight = 60;
            dgvHistory.Columns["Total"].DefaultCellStyle.Format = "N0";
            dgvHistory.Columns["Total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvHistory.Columns["Total"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            dgvHistoryParts.RowTemplate.Height = 28;
            dgvHistoryParts.ColumnHeadersHeight = 28;

            historyPartView = new DataView(jobPartTable);
            historyPartView.RowFilter = "JobID = -1";

            dgvHistoryParts.DataSource = historyPartView;
            dgvHistoryParts.Columns["JobID"].Visible = false;
            dgvHistoryParts.Columns["UnitPrice"].Visible = false;
            dgvHistoryParts.Columns["Part"].FillWeight = 120;
            dgvHistoryParts.Columns["Quantity"].HeaderText = "Qty";
            dgvHistoryParts.Columns["Quantity"].FillWeight = 40;
            dgvHistoryParts.Columns["LineTotal"].HeaderText = "Price (Tk)";
            dgvHistoryParts.Columns["LineTotal"].FillWeight = 70;
            dgvHistoryParts.Columns["LineTotal"].DefaultCellStyle.Format = "N0";
            dgvHistoryParts.Columns["LineTotal"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvHistoryParts.Columns["LineTotal"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvHistoryParts.DefaultCellStyle.SelectionBackColor = ThemeHelper.PanelColor;
            dgvHistoryParts.DefaultCellStyle.SelectionForeColor = ThemeHelper.TextColor;
            dgvHistoryParts.TabStop = false;

            dgvHistory.CellFormatting += dgvHistory_CellFormatting;
            dgvHistory.SelectionChanged += dgvHistory_SelectionChanged;
            pnlHistory.Resize += pnlHistory_Resize;
            pnlHistory.VisibleChanged += pnlHistory_VisibleChanged;

            LayoutHistoryPage();
            RefreshHistorySummary();
            RefreshHistoryParts();
        }

        private void pnlHistory_Resize(object sender, EventArgs e)
        {
            LayoutHistoryPage();
        }

        private void pnlHistory_VisibleChanged(object sender, EventArgs e)
        {
            if (!pnlHistory.Visible)
            {
                return;
            }

            LayoutHistoryPage();
            RefreshHistorySummary();
            RefreshHistoryParts();
        }

        private void LayoutHistoryPage()
        {
            LayoutCards(pnlHistory, pnlHistoryList, pnlHistoryDetail, 20, 0);
        }

        private void RefreshHistorySummary()
        {
            int total = 0;
            int paid = 0;
            int awaiting = 0;
            decimal value = 0m;

            foreach (DataRow row in jobTable.Rows)
            {
                string status = row["Status"].ToString();

                if (status == "COMPLETED")
                {
                    total++;
                    awaiting++;
                    value += (decimal)row["Total"];
                }
                else if (status == "PAID")
                {
                    total++;
                    paid++;
                    value += (decimal)row["Total"];
                }
            }

            SetCard(cardHistJobs, "TOTAL JOBS", total.ToString(), "Completed by you", ThemeHelper.GreenStatColor);
            SetCard(cardHistPaid, "PAID JOBS", paid.ToString(), "Customer paid", ThemeHelper.PurpleColor);
            SetCard(cardHistAwaiting, "AWAITING", awaiting.ToString(), "Not yet paid", ThemeHelper.OrangeColor);
            SetCard(cardHistValue, "JOB VALUE", value.ToString("N0"), "Tk, completed jobs", ThemeHelper.CyanColor);

            int count = historyView.Count;
            lblHistoryCount.Text = count == 1 ? "1 job" : count + " jobs";
        }

        private void dgvHistory_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.Value == null)
            {
                return;
            }

            if (dgvHistory.Columns[e.ColumnIndex].Name == "Status")
            {
                string status = e.Value.ToString();
                e.CellStyle.ForeColor = ThemeHelper.StatusColor((JobStatus)Enum.Parse(typeof(JobStatus), status));
                e.Value = status.Replace("_", " ");
                e.FormattingApplied = true;
            }
        }

        private void dgvHistory_SelectionChanged(object sender, EventArgs e)
        {
            RefreshHistoryParts();
        }

        private void RefreshHistoryParts()
        {
            int jobId = GetSelectedJobId(dgvHistory);

            if (jobId < 0)
            {
                lblHistPartsCaption.Text = "PARTS ON SELECTED JOB";
                historyPartView.RowFilter = "JobID = -1";
                return;
            }

            lblHistPartsCaption.Text = "PARTS ON JOB #" + jobId;
            historyPartView.RowFilter = "JobID = " + jobId;
        }
    }
}
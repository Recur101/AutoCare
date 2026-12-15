using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using AutoCare.Enums;
using AutoCare.Helpers;

namespace AutoCare.Forms
{
    public partial class MechanicForm
    {
        private const int MaxActiveJobs = 3;

        private DataTable jobTable;
        private DataTable partTable;
        private DataTable jobPartTable;
        private int focusJobId = -1;

        private void InitializeJobData()
        {
            jobTable = new DataTable();
            jobTable.Columns.Add("JobID", typeof(int));
            jobTable.Columns.Add("Customer", typeof(string));
            jobTable.Columns.Add("Registration", typeof(string));
            jobTable.Columns.Add("Vehicle", typeof(string));
            jobTable.Columns.Add("Service", typeof(string));
            jobTable.Columns.Add("Status", typeof(string));
            jobTable.Columns.Add("Assigned", typeof(DateTime));
            jobTable.Columns.Add("Finished", typeof(DateTime));
            jobTable.Columns.Add("ServicePrice", typeof(decimal));
            jobTable.Columns.Add("Total", typeof(decimal));

            jobTable.Rows.Add(1, "Karim Uddin", "DHA-1234", "Toyota Axio", "Oil Change", "IN_PROGRESS", new DateTime(2026, 12, 8), DBNull.Value, 1200m, 0m);
            jobTable.Rows.Add(2, "Karim Uddin", "CTG-5678", "Honda Civic", "Brake Check", "COMPLETED", new DateTime(2026, 12, 1), new DateTime(2026, 12, 2), 800m, 0m);
            jobTable.Rows.Add(5, "Nadia Rahman", "DHK-4521", "Nissan Sunny", "AC Service", "ASSIGNED", new DateTime(2026, 12, 11), DBNull.Value, 1800m, 0m);
            jobTable.Rows.Add(6, "Tanvir Ahmed", "DHA-3380", "Honda CR-V", "Engine Tune-up", "PAID", new DateTime(2026, 11, 25), new DateTime(2026, 11, 26), 2500m, 0m);
            jobTable.Rows.Add(7, "Imran Hossain", "CTG-7712", "Suzuki Gixxer", "Tire Rotation", "PAID", new DateTime(2026, 11, 18), new DateTime(2026, 11, 18), 600m, 0m);

            partTable = new DataTable();
            partTable.Columns.Add("PartID", typeof(int));
            partTable.Columns.Add("Part", typeof(string));
            partTable.Columns.Add("Price", typeof(decimal));
            partTable.Columns.Add("Stock", typeof(int));

            partTable.Rows.Add(1, "Oil Filter", 300m, 20);
            partTable.Rows.Add(2, "Brake Pad Set", 700m, 8);
            partTable.Rows.Add(3, "Air Filter", 450m, 12);
            partTable.Rows.Add(4, "Spark Plug Set", 650m, 15);
            partTable.Rows.Add(5, "AC Gas Refill", 900m, 6);
            partTable.Rows.Add(6, "Wiper Blade", 350m, 3);

            jobPartTable = new DataTable();
            jobPartTable.Columns.Add("JobID", typeof(int));
            jobPartTable.Columns.Add("Part", typeof(string));
            jobPartTable.Columns.Add("Quantity", typeof(int));
            jobPartTable.Columns.Add("UnitPrice", typeof(decimal));
            jobPartTable.Columns.Add("LineTotal", typeof(decimal), "Quantity * UnitPrice");

            jobPartTable.Rows.Add(1, "Oil Filter", 1, 300m);
            jobPartTable.Rows.Add(2, "Brake Pad Set", 1, 700m);
            jobPartTable.Rows.Add(6, "Air Filter", 1, 450m);

            foreach (DataRow row in jobTable.Rows)
            {
                RecalculateTotal(row);
            }
        }

        private decimal PartsTotal(int jobId)
        {
            object sum = jobPartTable.Compute("SUM(LineTotal)", "JobID = " + jobId);

            if (sum == null || sum == DBNull.Value)
            {
                return 0m;
            }

            return Convert.ToDecimal(sum);
        }

        private int PartsCount(int jobId)
        {
            object sum = jobPartTable.Compute("SUM(Quantity)", "JobID = " + jobId);

            if (sum == null || sum == DBNull.Value)
            {
                return 0;
            }

            return Convert.ToInt32(sum);
        }

        private void RecalculateTotal(DataRow job)
        {
            job["Total"] = (decimal)job["ServicePrice"] + PartsTotal((int)job["JobID"]);
        }

        private int ActiveJobCount()
        {
            int count = 0;

            foreach (DataRow row in jobTable.Rows)
            {
                string status = row["Status"].ToString();

                if (status == "ASSIGNED" || status == "IN_PROGRESS")
                {
                    count++;
                }
            }

            return count;
        }

        private void RefreshDashboardStats()
        {
            if (jobTable == null || jobPartTable == null)
            {
                return;
            }

            int assigned = 0;
            int inProgress = 0;
            int completed = 0;
            int awaiting = 0;

            foreach (DataRow row in jobTable.Rows)
            {
                string status = row["Status"].ToString();

                if (status == "ASSIGNED")
                {
                    assigned++;
                }
                else if (status == "IN_PROGRESS")
                {
                    inProgress++;
                }
                else if (status == "COMPLETED")
                {
                    completed++;
                    awaiting++;
                }
                else if (status == "PAID")
                {
                    completed++;
                }
            }

            object partSum = jobPartTable.Compute("SUM(Quantity)", "");
            int partsUsed = (partSum == null || partSum == DBNull.Value) ? 0 : Convert.ToInt32(partSum);
            int active = assigned + inProgress;

            SetCard(cardAssigned, "ASSIGNED JOBS", assigned.ToString(), "Waiting to be started", ThemeHelper.AmberColor);
            SetCard(cardProgress, "IN PROGRESS", inProgress.ToString(), "Being repaired now", ThemeHelper.BlueStatColor);
            SetCard(cardCompleted, "COMPLETED JOBS", completed.ToString(), "Finished repairs", ThemeHelper.GreenStatColor);
            SetCard(cardAwaiting, "AWAITING PAYMENT", awaiting.ToString(), "Completed, not yet paid", ThemeHelper.OrangeColor);
            SetCard(cardParts, "PARTS USED", partsUsed.ToString(), "Spare parts on your jobs", ThemeHelper.PurpleColor);
            SetCard(cardSlots, "JOB SLOTS", active + " / " + MaxActiveJobs, "Active jobs allowed at once", ThemeHelper.CyanColor);

            RefreshSlotInfo();

            if (historyView != null)
            {
                RefreshHistorySummary();
            }

            RefreshOverviewJobs();
        }

        private void SetCard(StatCard card, string title, string value, string caption, Color accent)
        {
            card.Title = title;
            card.Value = value;
            card.Caption = caption;
            card.AccentLineColor = accent;
        }

        private void RefreshOverviewJobs()
        {
            for (int i = flowJobs.Controls.Count - 1; i >= 0; i--)
            {
                Control old = flowJobs.Controls[i];
                flowJobs.Controls.RemoveAt(i);
                old.Dispose();
            }

            DataView view = new DataView(jobTable);
            view.RowFilter = "Status = 'ASSIGNED' OR Status = 'IN_PROGRESS'";
            view.Sort = "Status DESC, Assigned ASC";

            int count = Math.Min(2, view.Count);
            JobCard[] cards = new JobCard[count];

            for (int i = 0; i < count; i++)
            {
                DataRowView row = view[i];
                string status = row["Status"].ToString();
                int jobId = (int)row["JobID"];

                JobCard card = new JobCard();
                card.JobTitle = row["Service"].ToString();
                card.JobTag = "[" + row["Customer"] + "]  " + row["Registration"] + "  \u2022  " + row["Vehicle"];
                card.Description = StatusDescription(status);
                card.Status = (JobStatus)Enum.Parse(typeof(JobStatus), status);
                card.ProgressText = ProgressLine(row, status, jobId);
                card.ActionText = "Open Job";
                card.ActionButton.Tag = jobId;
                card.ActionButton.Click += OverviewAction_Click;
                card.Margin = new Padding(0, 0, 0, 12);
                card.Width = flowJobs.ClientSize.Width;
                cards[i] = card;
            }

            flowJobs.Controls.AddRange(cards);
        }

        private void OverviewAction_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            focusJobId = (int)button.Tag;
            ShowPage(1);
        }

        private string StatusDescription(string status)
        {
            switch (status)
            {
                case "ASSIGNED":
                    return "Assigned to you. Start the job when the vehicle is ready.";
                case "IN_PROGRESS":
                    return "In progress. Add the parts you use as you go.";
                case "COMPLETED":
                    return "Completed. Waiting for the customer to pay.";
                case "PAID":
                    return "Completed and paid.";
                default:
                    return "";
            }
        }

        private string ProgressLine(DataRowView row, string status, int jobId)
        {
            if (status == "IN_PROGRESS")
            {
                return "Total so far " + FormatMoney((decimal)row["Total"]) + "  \u2022  Parts used: " + PartsCount(jobId);
            }

            return "Assigned " + ((DateTime)row["Assigned"]).ToString("dd MMM yyyy") + "  \u2022  Estimate " + FormatMoney((decimal)row["Total"]);
        }

        private string FormatMoney(decimal amount)
        {
            return "Tk " + amount.ToString("N0");
        }

        private DataRow FindJobRow(int jobId)
        {
            foreach (DataRow row in jobTable.Rows)
            {
                if ((int)row["JobID"] == jobId)
                {
                    return row;
                }
            }

            return null;
        }

        private int GetSelectedJobId(DataGridView grid)
        {
            if (grid.SelectedRows.Count == 0)
            {
                return -1;
            }

            DataRowView view = grid.SelectedRows[0].DataBoundItem as DataRowView;

            if (view == null)
            {
                return -1;
            }

            return (int)view["JobID"];
        }

        private void SelectGridRow(DataGridView grid, int jobId)
        {
            foreach (DataGridViewRow gridRow in grid.Rows)
            {
                DataRowView view = gridRow.DataBoundItem as DataRowView;

                if (view != null && (int)view["JobID"] == jobId)
                {
                    grid.CurrentCell = gridRow.Cells[0];
                    gridRow.Selected = true;
                    return;
                }
            }
        }

        private void ShowMessage(Label label, string text, bool isError)
        {
            label.ForeColor = isError ? ThemeHelper.ErrorTextColor : ThemeHelper.GreenStatColor;
            label.Text = text;
        }

        private string EscapeFilterText(string text)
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

        private void LayoutCards(Panel page, Control left, Control right, int top, int fixedHeight)
        {
            int width = page.ClientSize.Width;
            int height = page.ClientSize.Height;

            if (width < 600 || height < 300)
            {
                return;
            }

            int margin = 24;
            int gap = 16;
            int rightWidth = 336;
            int cardHeight = fixedHeight > 0 ? fixedHeight : height - top - 20;
            int leftWidth = width - margin * 2 - rightWidth - gap;

            left.SetBounds(margin, top, leftWidth, cardHeight);
            right.SetBounds(margin + leftWidth + gap, top, rightWidth, cardHeight);
        }
    }
}
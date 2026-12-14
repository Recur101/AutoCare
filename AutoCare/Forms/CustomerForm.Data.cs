using System;
using System.Data;
using System.Windows.Forms;
using AutoCare.Enums;
using AutoCare.Helpers;

namespace AutoCare.Forms
{
    public partial class CustomerForm
    {
        private DataTable serviceTable;
        private DataTable jobTable;
        private DataTable paymentTable;
        private int nextJobId = 5;
        private int nextPaymentId = 2;
        private int focusJobId = -1;

        private void InitializeJobData()
        {
            serviceTable = new DataTable();
            serviceTable.Columns.Add("ServiceID", typeof(int));
            serviceTable.Columns.Add("Service", typeof(string));
            serviceTable.Columns.Add("Description", typeof(string));
            serviceTable.Columns.Add("Time", typeof(string));
            serviceTable.Columns.Add("Price", typeof(decimal));

            serviceTable.Rows.Add(1, "Oil Change", "Engine oil and filter replacement", "1 hour", 1200m);
            serviceTable.Rows.Add(2, "Brake Check", "Brake pads and brake fluid inspection", "1 hour", 800m);
            serviceTable.Rows.Add(3, "Engine Tune-up", "Spark plugs, filters and engine diagnostics", "3 hours", 2500m);
            serviceTable.Rows.Add(4, "AC Service", "Cooling check, gas refill and filter cleaning", "2 hours", 1800m);
            serviceTable.Rows.Add(5, "Tire Rotation", "Rotate and balance all four tires", "1 hour", 600m);
            serviceTable.Rows.Add(6, "Full Inspection", "Complete 40-point vehicle inspection", "2 hours", 1500m);

            jobTable = new DataTable();
            jobTable.Columns.Add("JobID", typeof(int));
            jobTable.Columns.Add("Registration", typeof(string));
            jobTable.Columns.Add("Vehicle", typeof(string));
            jobTable.Columns.Add("Service", typeof(string));
            jobTable.Columns.Add("Mechanic", typeof(string));
            jobTable.Columns.Add("Status", typeof(string));
            jobTable.Columns.Add("Requested", typeof(DateTime));
            jobTable.Columns.Add("Total", typeof(decimal));
            jobTable.Columns.Add("Payment", typeof(string),
                "IIF(Status = 'PAID', 'PAID', IIF(Status = 'COMPLETED', 'DUE', '-'))");

            jobTable.Rows.Add(1, "DHA-1234", "Toyota Axio", "Oil Change", "Rahim", "IN_PROGRESS", new DateTime(2026, 12, 8), 1200m);
            jobTable.Rows.Add(2, "CTG-5678", "Honda Civic", "Brake Check", "Rahim", "COMPLETED", new DateTime(2026, 12, 1), 1500m);
            jobTable.Rows.Add(3, "DHA-9001", "Yamaha FZ", "Full Inspection", "Not assigned", "PENDING", new DateTime(2026, 12, 10), 1500m);
            jobTable.Rows.Add(4, "DHA-1234", "Toyota Axio", "AC Service", "Sadia", "PAID", new DateTime(2026, 11, 20), 1800m);

            paymentTable = new DataTable();
            paymentTable.Columns.Add("PaymentID", typeof(int));
            paymentTable.Columns.Add("JobID", typeof(int));
            paymentTable.Columns.Add("Amount", typeof(decimal));
            paymentTable.Columns.Add("Method", typeof(string));
            paymentTable.Columns.Add("Date", typeof(DateTime));

            paymentTable.Rows.Add(1, 4, 1800m, "CASH", new DateTime(2026, 11, 22));
        }

        private void RefreshDashboardStats()
        {
            if (vehicleTable == null || jobTable == null)
            {
                return;
            }

            int pending = 0;
            int active = 0;
            int completed = 0;
            decimal due = 0m;
            decimal paid = 0m;

            foreach (DataRow row in jobTable.Rows)
            {
                string status = row["Status"].ToString();
                decimal total = (decimal)row["Total"];

                if (status == "PENDING")
                {
                    pending++;
                }
                else if (status == "ASSIGNED" || status == "IN_PROGRESS")
                {
                    active++;
                }
                else if (status == "COMPLETED")
                {
                    completed++;
                    due += total;
                }
                else if (status == "PAID")
                {
                    completed++;
                    paid += total;
                }
            }

            SetCard(cardVehicles, "MY VEHICLES", vehicleTable.Rows.Count.ToString(), "Registered vehicles", ThemeHelper.CyanColor);
            SetCard(cardPending, "PENDING REQUESTS", pending.ToString(), "Waiting for assignment", ThemeHelper.AmberColor);
            SetCard(cardActive, "ACTIVE JOBS", active.ToString(), "Being repaired now", ThemeHelper.BlueStatColor);
            SetCard(cardCompleted, "COMPLETED JOBS", completed.ToString(), "Finished repairs", ThemeHelper.GreenStatColor);
            SetCard(cardDue, "PAYMENTS DUE", due.ToString("N0"), "Tk waiting for payment", ThemeHelper.OrangeColor);
            SetCard(cardPaid, "TOTAL PAID", paid.ToString("N0"), "Tk paid so far", ThemeHelper.PurpleColor);

            RefreshOverviewJobs();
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
            view.Sort = "Requested DESC, JobID DESC";

            int count = Math.Min(2, view.Count);
            JobCard[] cards = new JobCard[count];

            for (int i = 0; i < count; i++)
            {
                DataRowView row = view[i];
                string status = row["Status"].ToString();

                JobCard card = new JobCard();
                card.JobTitle = row["Service"].ToString();
                card.JobTag = "[Service]  " + row["Registration"] + "  \u2022  " + row["Vehicle"];
                card.Description = StatusDescription(status);
                card.Status = (JobStatus)Enum.Parse(typeof(JobStatus), status);
                card.ProgressText = ProgressLine(row, status);
                card.ActionText = status == "COMPLETED" ? "Pay Now" : "View Details";
                card.ActionButton.Tag = (int)row["JobID"];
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
            int jobId = (int)button.Tag;
            DataRow row = FindJobRow(jobId);

            if (row == null)
            {
                return;
            }

            focusJobId = jobId;
            ShowPage(row["Status"].ToString() == "COMPLETED" ? 4 : 3);
        }

        private string StatusDescription(string status)
        {
            switch (status)
            {
                case "PENDING":
                    return "Waiting for the workshop to assign a mechanic.";
                case "ASSIGNED":
                    return "A mechanic is assigned to your vehicle.";
                case "IN_PROGRESS":
                    return "Your vehicle is being repaired.";
                case "COMPLETED":
                    return "Repair finished. Payment is due.";
                case "PAID":
                    return "Repair finished and paid.";
                default:
                    return "This request was cancelled.";
            }
        }

        private string ProgressLine(DataRowView row, string status)
        {
            decimal total = (decimal)row["Total"];

            switch (status)
            {
                case "PENDING":
                    return "Requested " + ((DateTime)row["Requested"]).ToString("dd MMM yyyy");
                case "COMPLETED":
                    return "Total " + FormatMoney(total) + "  \u2022  Payment due";
                case "PAID":
                    return "Total " + FormatMoney(total) + "  \u2022  Paid";
                case "CANCELLED":
                    return "Request cancelled";
                default:
                    return "Mechanic: " + row["Mechanic"];
            }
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

        private bool VehicleHasJobs(string registration)
        {
            foreach (DataRow row in jobTable.Rows)
            {
                if (string.Equals(row["Registration"].ToString(), registration, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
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
using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using AutoCare.Data;
using AutoCare.Enums;
using AutoCare.Helpers;

namespace AutoCare.Forms
{
    public partial class AdminForm
    {
        private const int MaxActiveJobs = 3;

        private readonly AdminData adminData = new AdminData();
        private readonly UserData userData = new UserData();

        private DataTable mechanicTable;
        private DataTable customerTable;
        private DataTable vehicleTable;
        private DataTable serviceTable;
        private DataTable partTable;
        private DataTable jobTable;
        private DataTable paymentTable;
        private DataTable jobPartTable;

        private int focusJobId = -1;
        private bool focusPending = false;

        private int adminId = 1;
        private string adminName = "Administrator";
        private string adminEmail = "admin@autocare.com";
        private string adminPhone = "01700000000";

        private void InitializeAdminData()
        {
            if (currentUser != null)
            {
                adminId = currentUser.UserId;
                adminName = currentUser.FullName;
                adminEmail = currentUser.Email;
                adminPhone = currentUser.Phone;
            }

            mechanicTable = adminData.LoadMechanics();
            customerTable = adminData.LoadCustomers();
            vehicleTable = adminData.LoadVehicles();
            serviceTable = adminData.LoadServices();
            partTable = adminData.LoadParts();
            jobTable = adminData.LoadJobs();
            paymentTable = adminData.LoadPayments();
            jobPartTable = adminData.LoadJobParts();

            SetKey(mechanicTable, "MechanicID");
            SetKey(customerTable, "CustomerID");
            SetKey(vehicleTable, "VehicleID");
            SetKey(serviceTable, "ServiceID");
            SetKey(partTable, "PartID");
            SetKey(jobTable, "JobID");
            SetKey(paymentTable, "PaymentID");
        }

        private void SetKey(DataTable table, string column)
        {
            table.PrimaryKey = new DataColumn[] { table.Columns[column] };
        }

        private void ReloadAdminData()
        {
            try
            {
                SyncTable(mechanicTable, adminData.LoadMechanics(), "ActiveJobs");
                SyncTable(customerTable, adminData.LoadCustomers(), "Vehicles", "Jobs");
                SyncTable(vehicleTable, adminData.LoadVehicles());
                SyncTable(serviceTable, adminData.LoadServices());
                SyncTable(partTable, adminData.LoadParts());
                SyncTable(jobTable, adminData.LoadJobs());
                SyncTable(paymentTable, adminData.LoadPayments());
                ReplaceRows(jobPartTable, adminData.LoadJobParts());
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Refresh failed: " + ex.Message;
                return;
            }

            ApplyUserHeader();
            RefreshDashboardStats();
            LoadAssignChoices();
            RefreshMechanicCount();
            RefreshCustomerCount();
            RefreshServiceCount();
            RefreshPartCount();
            RefreshJobCount();
            RefreshCustomerDetail();
            RefreshJobDetail();
        }

        private void SyncTable(DataTable target, DataTable fresh, params string[] skipColumns)
        {
            string keyName = target.PrimaryKey[0].ColumnName;
            fresh.PrimaryKey = new DataColumn[] { fresh.Columns[keyName] };

            for (int i = target.Rows.Count - 1; i >= 0; i--)
            {
                if (fresh.Rows.Find(target.Rows[i][keyName]) == null)
                {
                    target.Rows.RemoveAt(i);
                }
            }

            foreach (DataRow source in fresh.Rows)
            {
                DataRow existing = target.Rows.Find(source[keyName]);

                if (existing == null)
                {
                    object[] values = new object[target.Columns.Count];

                    for (int c = 0; c < target.Columns.Count; c++)
                    {
                        if (target.Columns[c].Expression.Length == 0)
                        {
                            values[c] = source[target.Columns[c].ColumnName];
                        }
                    }

                    target.Rows.Add(values);
                    continue;
                }

                foreach (DataColumn column in target.Columns)
                {
                    if (column.Expression.Length > 0 || Array.IndexOf(skipColumns, column.ColumnName) >= 0)
                    {
                        continue;
                    }

                    object newValue = source[column.ColumnName];

                    if (!object.Equals(existing[column], newValue))
                    {
                        existing[column] = newValue;
                    }
                }
            }
        }

        private void ReplaceRows(DataTable target, DataTable fresh)
        {
            target.Clear();

            foreach (DataRow source in fresh.Rows)
            {
                target.Rows.Add(source.ItemArray);
            }
        }

        private void ApplyUserHeader()
        {
            lblUserName.Text = adminName;
            lblUserEmail.Text = adminEmail;
            lblStatus.Text = "User: " + adminName + "  |  Role: Admin  |  Database: AutoCareDB";
        }

        private void RefreshWorkloads()
        {
            foreach (DataRow mech in mechanicTable.Rows)
            {
                int id = (int)mech["MechanicID"];
                int active = 0;

                foreach (DataRow job in jobTable.Rows)
                {
                    if (job["MechanicID"] != DBNull.Value && (int)job["MechanicID"] == id)
                    {
                        string status = job["Status"].ToString();
                        if (status == "ASSIGNED" || status == "IN_PROGRESS")
                        {
                            active++;
                        }
                    }
                }

                if ((int)mech["ActiveJobs"] != active)
                {
                    mech["ActiveJobs"] = active;
                }
            }

            foreach (DataRow customer in customerTable.Rows)
            {
                int id = (int)customer["CustomerID"];
                int vehicles = 0;
                int jobs = 0;

                foreach (DataRow vehicle in vehicleTable.Rows)
                {
                    if ((int)vehicle["OwnerID"] == id)
                    {
                        vehicles++;
                    }
                }

                foreach (DataRow job in jobTable.Rows)
                {
                    if ((int)job["CustomerID"] == id)
                    {
                        jobs++;
                    }
                }

                if ((int)customer["Vehicles"] != vehicles)
                {
                    customer["Vehicles"] = vehicles;
                }

                if ((int)customer["Jobs"] != jobs)
                {
                    customer["Jobs"] = jobs;
                }
            }
        }

        private void RefreshDashboardStats()
        {
            if (mechanicTable == null || customerTable == null || jobTable == null || partTable == null)
            {
                return;
            }

            RefreshWorkloads();

            int customers = 0;
            int mechanics = 0;
            int available = 0;
            int pending = 0;
            int active = 0;
            int lowStock = 0;
            decimal revenue = 0m;

            foreach (DataRow row in customerTable.Rows)
            {
                if ((bool)row["IsActive"]) customers++;
            }

            foreach (DataRow row in mechanicTable.Rows)
            {
                if ((bool)row["IsActive"])
                {
                    mechanics++;
                    if (row["Availability"].ToString() == "AVAILABLE") available++;
                }
            }

            foreach (DataRow row in jobTable.Rows)
            {
                string status = row["Status"].ToString();
                if (status == "PENDING") pending++;
                else if (status == "ASSIGNED" || status == "IN_PROGRESS") active++;
                else if (status == "PAID") revenue += (decimal)row["Total"];
            }

            foreach (DataRow row in partTable.Rows)
            {
                if ((int)row["Stock"] <= (int)row["ReorderLevel"]) lowStock++;
            }

            SetCard(cardCustomers, "TOTAL CUSTOMERS", customers.ToString(), "Active accounts", ThemeHelper.CyanColor);
            SetCard(cardMechanics, "MECHANICS", mechanics.ToString(), available + " available now", ThemeHelper.BlueStatColor);
            SetCard(cardPending, "PENDING REQUESTS", pending.ToString(), "Need a mechanic", ThemeHelper.AmberColor);
            SetCard(cardActive, "ACTIVE JOBS", active.ToString(), "Assigned or in progress", ThemeHelper.GreenStatColor);
            SetCard(cardRevenue, "REVENUE", revenue.ToString("N0"), "Tk from paid jobs", ThemeHelper.PurpleColor);
            SetCard(cardLowStock, "LOW STOCK PARTS", lowStock.ToString(), "At or below reorder level", ThemeHelper.OrangeColor);

            RefreshOverviewPending();
        }

        private void SetCard(StatCard card, string title, string value, string caption, Color accent)
        {
            card.Title = title;
            card.Value = value;
            card.Caption = caption;
            card.AccentLineColor = accent;
        }

        private void RefreshOverviewPending()
        {
            for (int i = flowJobs.Controls.Count - 1; i >= 0; i--)
            {
                Control old = flowJobs.Controls[i];
                flowJobs.Controls.RemoveAt(i);
                old.Dispose();
            }

            DataView view = new DataView(jobTable);
            view.RowFilter = "Status = 'PENDING'";
            view.Sort = "Requested ASC, JobID ASC";

            int count = Math.Min(2, view.Count);
            JobCard[] cards = new JobCard[count];

            for (int i = 0; i < count; i++)
            {
                DataRowView row = view[i];

                JobCard card = new JobCard();
                card.JobTitle = row["Service"].ToString();
                card.JobTag = "[" + row["Customer"] + "]  " + row["Registration"] + "  \u2022  " + row["Vehicle"];
                card.Description = "Waiting for a mechanic to be assigned.";
                card.Status = JobStatus.PENDING;
                card.ProgressText = "Requested " + ((DateTime)row["Requested"]).ToString("dd MMM yyyy") +
                    "  \u2022  Estimate " + FormatMoney((decimal)row["Total"]);
                card.ActionText = "Assign Mechanic";
                card.ActionButton.Tag = (int)row["JobID"];
                card.ActionButton.Click += OverviewAction_Click;
                card.Margin = new Padding(0, 0, 0, 12);
                card.Width = flowJobs.ClientSize.Width;
                cards[i] = card;
            }

            flowJobs.Controls.AddRange(cards);
            lblNoPending.Visible = view.Count == 0;
            lblNoPending.BringToFront();
        }

        private void OverviewAction_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            focusJobId = (int)button.Tag;
            ShowPage(5);
        }

        private string FormatMoney(decimal amount)
        {
            return "Tk " + amount.ToString("N0");
        }

        private int GetSelectedId(DataGridView grid, string column)
        {
            if (grid.SelectedRows.Count == 0) return -1;
            DataRowView view = grid.SelectedRows[0].DataBoundItem as DataRowView;
            return view == null ? -1 : (int)view[column];
        }

        private void SelectGridRow(DataGridView grid, string column, int id)
        {
            foreach (DataGridViewRow gridRow in grid.Rows)
            {
                DataRowView view = gridRow.DataBoundItem as DataRowView;
                if (view != null && (int)view[column] == id)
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
                if (c == '\'') builder.Append("''");
                else if (c == '[' || c == ']' || c == '*' || c == '%') builder.Append('[').Append(c).Append(']');
                else builder.Append(c);
            }
            return builder.ToString();
        }

        private bool EmailInUse(string email, int ignoreMechanicId)
        {
            return userData.EmailExists(email, ignoreMechanicId);
        }

        private void StyleSmallGrid(DataGridView grid)
        {
            grid.RowTemplate.Height = 28;
            grid.ColumnHeadersHeight = 28;
            grid.DefaultCellStyle.SelectionBackColor = ThemeHelper.PanelColor;
            grid.DefaultCellStyle.SelectionForeColor = ThemeHelper.TextColor;
            grid.TabStop = false;
        }

        private void LayoutCards(Panel page, Control left, Control right, int top, int fixedHeight)
        {
            int width = page.ClientSize.Width;
            int height = page.ClientSize.Height;
            if (width < 600 || height < 300) return;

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
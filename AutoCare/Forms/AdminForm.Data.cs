using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using AutoCare.Enums;
using AutoCare.Helpers;

namespace AutoCare.Forms
{
    public partial class AdminForm
    {
        private const int MaxActiveJobs = 3;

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

        private string adminName = "Administrator";
        private string adminEmail = "admin@autocare.com";
        private string adminPhone = "01700000000";
        private string adminPassword = "admin1234";

        private void InitializeAdminData()
        {
            mechanicTable = new DataTable();
            mechanicTable.Columns.Add("MechanicID", typeof(int));
            mechanicTable.Columns.Add("Name", typeof(string));
            mechanicTable.Columns.Add("Email", typeof(string));
            mechanicTable.Columns.Add("Phone", typeof(string));
            mechanicTable.Columns.Add("Specialization", typeof(string));
            mechanicTable.Columns.Add("Experience", typeof(int));
            mechanicTable.Columns.Add("Availability", typeof(string));
            mechanicTable.Columns.Add("IsActive", typeof(bool));
            mechanicTable.Columns.Add("ActiveJobs", typeof(int));
            mechanicTable.Columns.Add("Account", typeof(string), "IIF(IsActive = true, 'Active', 'Inactive')");

            mechanicTable.Rows.Add(2, "Rahim Khan", "rahim@autocare.com", "01811223344", "Engine and Brakes", 6, "AVAILABLE", true, 0);
            mechanicTable.Rows.Add(3, "Sadia Akter", "sadia@autocare.com", "01922334455", "Air Conditioning", 4, "BUSY", true, 0);
            mechanicTable.Rows.Add(4, "Imran Ali", "imran@autocare.com", "01733445566", "Tires and Suspension", 3, "ON_LEAVE", true, 0);
            mechanicTable.Rows.Add(5, "Faisal Haque", "faisal@autocare.com", "01644556677", "Electrical Systems", 8, "AVAILABLE", false, 0);

            customerTable = new DataTable();
            customerTable.Columns.Add("CustomerID", typeof(int));
            customerTable.Columns.Add("Name", typeof(string));
            customerTable.Columns.Add("Email", typeof(string));
            customerTable.Columns.Add("Phone", typeof(string));
            customerTable.Columns.Add("Address", typeof(string));
            customerTable.Columns.Add("Registered", typeof(DateTime));
            customerTable.Columns.Add("IsActive", typeof(bool));
            customerTable.Columns.Add("Vehicles", typeof(int));
            customerTable.Columns.Add("Jobs", typeof(int));
            customerTable.Columns.Add("Account", typeof(string), "IIF(IsActive = true, 'Active', 'Inactive')");

            customerTable.Rows.Add(6, "Karim Uddin", "karim@mail.com", "01712345678", "House 12, Road 5, Dhanmondi, Dhaka", new DateTime(2026, 9, 15), true, 0, 0);
            customerTable.Rows.Add(7, "Nadia Rahman", "nadia@mail.com", "01855667788", "Flat 4B, Sector 7, Uttara, Dhaka", new DateTime(2026, 10, 2), true, 0, 0);
            customerTable.Rows.Add(8, "Tanvir Ahmed", "tanvir@mail.com", "01566778899", "Agrabad C/A, Chattogram", new DateTime(2026, 10, 18), true, 0, 0);
            customerTable.Rows.Add(9, "Imran Hossain", "imran.h@mail.com", "01977889900", "Zindabazar, Sylhet", new DateTime(2026, 11, 5), true, 0, 0);
            customerTable.Rows.Add(10, "Farhana Islam", "farhana@mail.com", "01688990011", "Sector 11, Mirpur, Dhaka", new DateTime(2026, 8, 20), false, 0, 0);

            vehicleTable = new DataTable();
            vehicleTable.Columns.Add("VehicleID", typeof(int));
            vehicleTable.Columns.Add("OwnerID", typeof(int));
            vehicleTable.Columns.Add("Registration", typeof(string));
            vehicleTable.Columns.Add("Brand", typeof(string));
            vehicleTable.Columns.Add("Model", typeof(string));

            vehicleTable.Rows.Add(1, 6, "DHA-1234", "Toyota", "Axio");
            vehicleTable.Rows.Add(2, 6, "CTG-5678", "Honda", "Civic");
            vehicleTable.Rows.Add(3, 6, "DHA-9001", "Yamaha", "FZ");
            vehicleTable.Rows.Add(4, 7, "DHK-4521", "Nissan", "Sunny");
            vehicleTable.Rows.Add(5, 8, "DHA-3380", "Honda", "CR-V");
            vehicleTable.Rows.Add(6, 9, "CTG-7712", "Suzuki", "Gixxer");
            vehicleTable.Rows.Add(7, 10, "DHA-4410", "Toyota", "Premio");

            serviceTable = new DataTable();
            serviceTable.Columns.Add("ServiceID", typeof(int));
            serviceTable.Columns.Add("Service", typeof(string));
            serviceTable.Columns.Add("Description", typeof(string));
            serviceTable.Columns.Add("Hours", typeof(decimal));
            serviceTable.Columns.Add("Price", typeof(decimal));
            serviceTable.Columns.Add("IsAvailable", typeof(bool));
            serviceTable.Columns.Add("Status", typeof(string), "IIF(IsAvailable = true, 'Available', 'Unavailable')");

            serviceTable.Rows.Add(1, "Oil Change", "Engine oil and filter replacement", 1m, 1200m, true);
            serviceTable.Rows.Add(2, "Brake Check", "Brake pads and brake fluid inspection", 1m, 800m, true);
            serviceTable.Rows.Add(3, "Engine Tune-up", "Spark plugs, filters and engine diagnostics", 3m, 2500m, true);
            serviceTable.Rows.Add(4, "AC Service", "Cooling check, gas refill and filter cleaning", 2m, 1800m, true);
            serviceTable.Rows.Add(5, "Tire Rotation", "Rotate and balance all four tires", 1m, 600m, true);
            serviceTable.Rows.Add(6, "Full Inspection", "Complete 40-point vehicle inspection", 2m, 1500m, true);
            serviceTable.Rows.Add(7, "Wheel Alignment", "Computerized alignment of all wheels", 1.5m, 1400m, false);

            partTable = new DataTable();
            partTable.Columns.Add("PartID", typeof(int));
            partTable.Columns.Add("Part", typeof(string));
            partTable.Columns.Add("Description", typeof(string));
            partTable.Columns.Add("Price", typeof(decimal));
            partTable.Columns.Add("Stock", typeof(int));
            partTable.Columns.Add("ReorderLevel", typeof(int));
            partTable.Columns.Add("StockState", typeof(string), "IIF(Stock <= ReorderLevel, 'LOW', 'OK')");

            partTable.Rows.Add(1, "Oil Filter", "Standard spin-on oil filter", 300m, 20, 5);
            partTable.Rows.Add(2, "Brake Pad Set", "Front brake pads, ceramic", 700m, 8, 5);
            partTable.Rows.Add(3, "Air Filter", "Engine air filter element", 450m, 12, 5);
            partTable.Rows.Add(4, "Spark Plug Set", "Set of four iridium spark plugs", 650m, 15, 5);
            partTable.Rows.Add(5, "AC Gas Refill", "Refrigerant gas, one refill", 900m, 6, 5);
            partTable.Rows.Add(6, "Wiper Blade", "Universal wiper blade, each", 350m, 3, 5);
            partTable.Rows.Add(7, "Battery 12V", "12 volt car battery, 65Ah", 6500m, 2, 3);

            jobTable = new DataTable();
            jobTable.Columns.Add("JobID", typeof(int));
            jobTable.Columns.Add("CustomerID", typeof(int));
            jobTable.Columns.Add("Customer", typeof(string));
            jobTable.Columns.Add("Registration", typeof(string));
            jobTable.Columns.Add("Vehicle", typeof(string));
            jobTable.Columns.Add("Service", typeof(string));
            jobTable.Columns.Add("MechanicID", typeof(int));
            jobTable.Columns.Add("Mechanic", typeof(string));
            jobTable.Columns.Add("Status", typeof(string));
            jobTable.Columns.Add("Requested", typeof(DateTime));
            jobTable.Columns.Add("Total", typeof(decimal));

            jobTable.Rows.Add(1, 6, "Karim Uddin", "DHA-1234", "Toyota Axio", "Oil Change", 2, "Rahim Khan", "IN_PROGRESS", new DateTime(2026, 12, 8), 1500m);
            jobTable.Rows.Add(2, 6, "Karim Uddin", "CTG-5678", "Honda Civic", "Brake Check", 2, "Rahim Khan", "COMPLETED", new DateTime(2026, 12, 1), 1500m);
            jobTable.Rows.Add(3, 6, "Karim Uddin", "DHA-9001", "Yamaha FZ", "Full Inspection", DBNull.Value, "Not assigned", "PENDING", new DateTime(2026, 12, 10), 1500m);
            jobTable.Rows.Add(4, 6, "Karim Uddin", "DHA-1234", "Toyota Axio", "AC Service", 3, "Sadia Akter", "PAID", new DateTime(2026, 11, 20), 1800m);
            jobTable.Rows.Add(5, 7, "Nadia Rahman", "DHK-4521", "Nissan Sunny", "AC Service", 2, "Rahim Khan", "ASSIGNED", new DateTime(2026, 12, 11), 1800m);
            jobTable.Rows.Add(6, 8, "Tanvir Ahmed", "DHA-3380", "Honda CR-V", "Engine Tune-up", 2, "Rahim Khan", "PAID", new DateTime(2026, 11, 25), 2950m);
            jobTable.Rows.Add(7, 9, "Imran Hossain", "CTG-7712", "Suzuki Gixxer", "Tire Rotation", 2, "Rahim Khan", "PAID", new DateTime(2026, 11, 18), 600m);
            jobTable.Rows.Add(8, 7, "Nadia Rahman", "DHK-4521", "Nissan Sunny", "Tire Rotation", DBNull.Value, "Not assigned", "PENDING", new DateTime(2026, 12, 12), 600m);
            jobTable.Rows.Add(9, 8, "Tanvir Ahmed", "DHA-3380", "Honda CR-V", "Oil Change", DBNull.Value, "Not assigned", "PENDING", new DateTime(2026, 12, 13), 1200m);
            jobTable.Rows.Add(10, 6, "Karim Uddin", "DHA-1234", "Toyota Axio", "Oil Change", 2, "Rahim Khan", "PAID", new DateTime(2026, 10, 2), 1500m);
            jobTable.Rows.Add(11, 8, "Tanvir Ahmed", "DHA-3380", "Honda CR-V", "Brake Check", 3, "Sadia Akter", "PAID", new DateTime(2026, 10, 21), 1500m);
            jobTable.Rows.Add(12, 9, "Imran Hossain", "CTG-7712", "Suzuki Gixxer", "Full Inspection", 4, "Imran Ali", "PAID", new DateTime(2026, 9, 9), 1500m);

            paymentTable = new DataTable();
            paymentTable.Columns.Add("PaymentID", typeof(int));
            paymentTable.Columns.Add("JobID", typeof(int));
            paymentTable.Columns.Add("Amount", typeof(decimal));
            paymentTable.Columns.Add("Method", typeof(string));
            paymentTable.Columns.Add("Date", typeof(DateTime));

            paymentTable.Rows.Add(1, 4, 1800m, "CASH", new DateTime(2026, 11, 22));
            paymentTable.Rows.Add(2, 6, 2950m, "CARD", new DateTime(2026, 11, 26));
            paymentTable.Rows.Add(3, 7, 600m, "CASH", new DateTime(2026, 11, 18));
            paymentTable.Rows.Add(4, 10, 1500m, "MOBILE_BANKING", new DateTime(2026, 10, 3));
            paymentTable.Rows.Add(5, 11, 1500m, "CARD", new DateTime(2026, 10, 22));
            paymentTable.Rows.Add(6, 12, 1500m, "CASH", new DateTime(2026, 9, 10));

            jobPartTable = new DataTable();
            jobPartTable.Columns.Add("JobID", typeof(int));
            jobPartTable.Columns.Add("Part", typeof(string));
            jobPartTable.Columns.Add("Quantity", typeof(int));
            jobPartTable.Columns.Add("UnitPrice", typeof(decimal));

            jobPartTable.Rows.Add(1, "Oil Filter", 1, 300m);
            jobPartTable.Rows.Add(2, "Brake Pad Set", 1, 700m);
            jobPartTable.Rows.Add(6, "Air Filter", 1, 450m);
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
                if ((bool)row["IsActive"])
                {
                    customers++;
                }
            }

            foreach (DataRow row in mechanicTable.Rows)
            {
                if ((bool)row["IsActive"])
                {
                    mechanics++;

                    if (row["Availability"].ToString() == "AVAILABLE")
                    {
                        available++;
                    }
                }
            }

            foreach (DataRow row in jobTable.Rows)
            {
                string status = row["Status"].ToString();

                if (status == "PENDING")
                {
                    pending++;
                }
                else if (status == "ASSIGNED" || status == "IN_PROGRESS")
                {
                    active++;
                }
                else if (status == "PAID")
                {
                    revenue += (decimal)row["Total"];
                }
            }

            foreach (DataRow row in partTable.Rows)
            {
                if ((int)row["Stock"] <= (int)row["ReorderLevel"])
                {
                    lowStock++;
                }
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
            if (grid.SelectedRows.Count == 0)
            {
                return -1;
            }

            DataRowView view = grid.SelectedRows[0].DataBoundItem as DataRowView;

            if (view == null)
            {
                return -1;
            }

            return (int)view[column];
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

        private bool EmailInUse(string email, int ignoreMechanicId)
        {
            if (string.Equals(adminEmail, email, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            foreach (DataRow row in mechanicTable.Rows)
            {
                if ((int)row["MechanicID"] != ignoreMechanicId &&
                    string.Equals(row["Email"].ToString(), email, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            foreach (DataRow row in customerTable.Rows)
            {
                if (string.Equals(row["Email"].ToString(), email, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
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
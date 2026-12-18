using System;
using System.Data;
using System.Windows.Forms;
using AutoCare.Helpers;

namespace AutoCare.Forms
{
    public partial class AdminForm
    {
        private DataView custView;
        private DataView custVehicleView;
        private int lastCustId = -2;

        private void InitializeCustomersPage()
        {
            custView = new DataView(customerTable);
            custView.Sort = "Name ASC";

            string[] filterItems = new string[] { "All Customers", "Active", "Inactive" };
            cmbCustFilter.DataSource = filterItems;
            cmbCustFilter.SelectedIndex = 0;

            dgvCustomers.DataSource = custView;
            dgvCustomers.Columns["CustomerID"].HeaderText = "ID";
            dgvCustomers.Columns["CustomerID"].FillWeight = 28;
            dgvCustomers.Columns["Address"].Visible = false;
            dgvCustomers.Columns["Registered"].Visible = false;
            dgvCustomers.Columns["IsActive"].Visible = false;
            dgvCustomers.Columns["Name"].FillWeight = 90;
            dgvCustomers.Columns["Email"].FillWeight = 110;
            dgvCustomers.Columns["Phone"].FillWeight = 85;
            dgvCustomers.Columns["Vehicles"].HeaderText = "Veh.";
            dgvCustomers.Columns["Vehicles"].FillWeight = 32;
            dgvCustomers.Columns["Jobs"].FillWeight = 32;
            dgvCustomers.Columns["Account"].FillWeight = 60;

            StyleSmallGrid(dgvCustVehicles);

            custVehicleView = new DataView(vehicleTable);
            custVehicleView.RowFilter = "OwnerID = -1";

            dgvCustVehicles.DataSource = custVehicleView;
            dgvCustVehicles.Columns["VehicleID"].Visible = false;
            dgvCustVehicles.Columns["OwnerID"].Visible = false;
            dgvCustVehicles.Columns["Registration"].FillWeight = 90;
            dgvCustVehicles.Columns["Brand"].FillWeight = 70;
            dgvCustVehicles.Columns["Model"].FillWeight = 70;

            lblCustMessage.Text = "";

            dgvCustomers.CellFormatting += dgvCustomers_CellFormatting;
            dgvCustomers.SelectionChanged += dgvCustomers_SelectionChanged;
            dgvCustVehicles.CellFormatting += dgvCustVehicles_CellFormatting;
            btnSearchCust.Click += btnSearchCust_Click;
            btnResetCust.Click += btnResetCust_Click;
            txtCustSearch.KeyDown += txtCustSearch_KeyDown;
            btnToggleCust.Click += btnToggleCust_Click;
            pnlCustomers.Resize += pnlCustomers_Resize;
            pnlCustomers.VisibleChanged += pnlCustomers_VisibleChanged;

            LayoutCustomersPage();
            RefreshCustomerCount();
            RefreshCustomerDetail();
        }

        private void pnlCustomers_Resize(object sender, EventArgs e)
        {
            LayoutCustomersPage();
        }

        private void pnlCustomers_VisibleChanged(object sender, EventArgs e)
        {
            if (pnlCustomers.Visible)
            {
                LayoutCustomersPage();
                RefreshCustomerDetail();
            }
        }

        private void LayoutCustomersPage()
        {
            int width = pnlCustomers.ClientSize.Width;

            if (width < 600 || pnlCustomers.ClientSize.Height < 300)
            {
                return;
            }

            pnlCustFilter.SetBounds(24, 20, width - 48, 64);
            LayoutCards(pnlCustomers, pnlCustList, pnlCustDetail, 100, 0);

            int buttonTop = pnlCustDetail.Height - 12 - btnToggleCust.Height;
            btnToggleCust.Top = buttonTop;
            lblCustMessage.Top = buttonTop - 6 - lblCustMessage.Height;
        }

        private void RefreshCustomerCount()
        {
            int count = custView.Count;
            lblCustCount.Text = count == 1 ? "1 customer" : count + " customers";
            lblNoCustomers.Visible = count == 0;
            lblNoCustomers.BringToFront();
        }

        private void ApplyCustomerFilter()
        {
            string text = EscapeFilterText(txtCustSearch.Text.Trim());
            string account = cmbCustFilter.SelectedItem.ToString();
            string filter = "";

            if (text.Length > 0)
            {
                filter = "(Name LIKE '%" + text + "%' OR Email LIKE '%" + text + "%' OR Phone LIKE '%" + text + "%')";
            }

            if (account != "All Customers")
            {
                if (filter.Length > 0)
                {
                    filter += " AND ";
                }

                filter += account == "Active" ? "IsActive = true" : "IsActive = false";
            }

            custView.RowFilter = filter;
            RefreshCustomerCount();
            RefreshCustomerDetail();
        }

        private void btnSearchCust_Click(object sender, EventArgs e)
        {
            ApplyCustomerFilter();
        }

        private void btnResetCust_Click(object sender, EventArgs e)
        {
            txtCustSearch.Clear();
            cmbCustFilter.SelectedIndex = 0;
            ApplyCustomerFilter();
        }

        private void txtCustSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ApplyCustomerFilter();
            }
        }

        private void dgvCustomers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.Value == null)
            {
                return;
            }

            if (dgvCustomers.Columns[e.ColumnIndex].Name == "Account" && e.Value.ToString() == "Inactive")
            {
                e.CellStyle.ForeColor = ThemeHelper.ErrorTextColor;
            }
        }

        private void dgvCustVehicles_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex >= 0 && dgvCustVehicles.Columns[e.ColumnIndex].Name == "Registration")
            {
                e.CellStyle.ForeColor = ThemeHelper.CyanColor;
            }
        }

        private void dgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            int id = GetSelectedId(dgvCustomers, "CustomerID");

            if (id != lastCustId)
            {
                lastCustId = id;
                lblCustMessage.Text = "";
            }

            RefreshCustomerDetail();
        }

        private DataRow FindCustomerRow(int id)
        {
            foreach (DataRow row in customerTable.Rows)
            {
                if ((int)row["CustomerID"] == id)
                {
                    return row;
                }
            }

            return null;
        }

        private int OpenJobCount(int customerId)
        {
            int count = 0;

            foreach (DataRow row in jobTable.Rows)
            {
                if ((int)row["CustomerID"] == customerId)
                {
                    string status = row["Status"].ToString();

                    if (status == "PENDING" || status == "ASSIGNED" || status == "IN_PROGRESS" || status == "COMPLETED")
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        private void RefreshCustomerDetail()
        {
            int id = GetSelectedId(dgvCustomers, "CustomerID");
            DataRow row = id < 0 ? null : FindCustomerRow(id);

            if (row == null)
            {
                lblCustName.Text = "No customer selected";
                lblCustTag.Text = "";
                lblCustInfo.Text = "Select a customer from the list.";
                custVehicleView.RowFilter = "OwnerID = -1";
                btnToggleCust.Enabled = false;
                btnToggleCust.Text = "Deactivate Account";
                return;
            }

            bool active = (bool)row["IsActive"];
            object paid = jobTable.Compute("SUM(Total)", "CustomerID = " + id + " AND Status = 'PAID'");
            decimal paidTotal = (paid == null || paid == DBNull.Value) ? 0m : Convert.ToDecimal(paid);

            lblCustName.Text = row["Name"].ToString();
            lblCustTag.Text = row["Email"] + (active ? "" : "  \u2022  INACTIVE");
            lblCustInfo.Text =
                "Phone: " + row["Phone"] + Environment.NewLine +
                "Address: " + row["Address"] + Environment.NewLine +
                "Registered: " + ((DateTime)row["Registered"]).ToString("dd MMM yyyy") + Environment.NewLine +
                "Vehicles: " + row["Vehicles"] + "  \u2022  Jobs: " + row["Jobs"] + "  \u2022  Paid: " + FormatMoney(paidTotal);

            custVehicleView.RowFilter = "OwnerID = " + id;
            btnToggleCust.Enabled = true;
            btnToggleCust.Text = active ? "Deactivate Account" : "Activate Account";
        }

        private void btnToggleCust_Click(object sender, EventArgs e)
        {
            int id = GetSelectedId(dgvCustomers, "CustomerID");
            DataRow row = id < 0 ? null : FindCustomerRow(id);

            if (row == null)
            {
                ShowMessage(lblCustMessage, "Select a customer from the list.", true);
                return;
            }

            bool active = (bool)row["IsActive"];
            string name = row["Name"].ToString();

            if (active)
            {
                int open = OpenJobCount(id);

                if (open > 0)
                {
                    ShowMessage(lblCustMessage, name + " has " + open + " open job(s). They must be finished and paid first.", true);
                    return;
                }

                DialogResult answer = MessageBox.Show(
                    "Deactivate the account of " + name + "? The customer will not be able to log in.",
                    "AutoCare",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (answer != DialogResult.Yes)
                {
                    return;
                }
            }

            try
            {
                adminData.SetUserActive(id, !active);
            }
            catch (Exception ex)
            {
                ShowMessage(lblCustMessage, "Database error: " + ex.Message, true);
                return;
            }

            row["IsActive"] = !active;
            RefreshDashboardStats();
            RefreshCustomerCount();
            RefreshCustomerDetail();
            ShowMessage(lblCustMessage, name + (active ? " deactivated." : " activated."), false);
        }
    }
}
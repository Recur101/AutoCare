using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using AutoCare.Helpers;

namespace AutoCare.Forms
{
    public partial class AdminForm
    {
        private DataView svcView;
        private int selectedSvcId = -1;

        private void InitializeServicesPage()
        {
            svcView = new DataView(serviceTable);
            svcView.Sort = "Service ASC";

            string[] filterItems = new string[] { "All Services", "Available", "Unavailable" };
            cmbSvcFilter.DataSource = filterItems;
            cmbSvcFilter.SelectedIndex = 0;

            string[] hours = new string[16];

            for (int i = 0; i < hours.Length; i++)
            {
                decimal value = (i + 1) * 0.5m;
                hours[i] = value.ToString("0.#", CultureInfo.InvariantCulture);
            }

            cmbSvcHours.DataSource = hours;
            cmbSvcHours.SelectedIndex = -1;

            dgvServices.DataSource = svcView;
            dgvServices.Columns["ServiceID"].HeaderText = "ID";
            dgvServices.Columns["ServiceID"].FillWeight = 28;
            dgvServices.Columns["Service"].FillWeight = 90;
            dgvServices.Columns["Description"].FillWeight = 150;
            dgvServices.Columns["Hours"].HeaderText = "Hrs";
            dgvServices.Columns["Hours"].FillWeight = 30;
            dgvServices.Columns["Hours"].DefaultCellStyle.Format = "0.#";
            dgvServices.Columns["Price"].HeaderText = "Price (Tk)";
            dgvServices.Columns["Price"].FillWeight = 55;
            dgvServices.Columns["Price"].DefaultCellStyle.Format = "N0";
            dgvServices.Columns["Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvServices.Columns["Price"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvServices.Columns["IsAvailable"].Visible = false;
            dgvServices.Columns["Status"].FillWeight = 65;

            lblSvcMessage.Text = "";

            dgvServices.CellClick += dgvServices_CellClick;
            dgvServices.CellFormatting += dgvServices_CellFormatting;
            dgvServices.VisibleChanged += dgvServices_VisibleChanged;
            btnSearchSvc.Click += btnSearchSvc_Click;
            btnResetSvc.Click += btnResetSvc_Click;
            txtSvcSearch.KeyDown += txtSvcSearch_KeyDown;
            txtSvcPrice.KeyPress += PriceKeyPress;
            btnAddSvc.Click += btnAddSvc_Click;
            btnUpdateSvc.Click += btnUpdateSvc_Click;
            btnDeleteSvc.Click += btnDeleteSvc_Click;
            btnClearSvc.Click += btnClearSvc_Click;
            pnlServices.Resize += pnlServices_Resize;

            LayoutServicesPage();
            RefreshServiceCount();
        }

        private void PriceKeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox box = (TextBox)sender;

            if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar))
            {
                return;
            }

            if (e.KeyChar == '.' && box.Text.IndexOf('.') < 0)
            {
                return;
            }

            e.Handled = true;
        }

        private void DigitsKeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private bool TryParsePrice(string text, out decimal price)
        {
            price = 0m;

            if (!decimal.TryParse(text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out price))
            {
                return false;
            }

            return price > 0m && price <= 1000000m;
        }

        private void pnlServices_Resize(object sender, EventArgs e)
        {
            LayoutServicesPage();
        }

        private void LayoutServicesPage()
        {
            int width = pnlServices.ClientSize.Width;

            if (width < 600 || pnlServices.ClientSize.Height < 300)
            {
                return;
            }

            pnlSvcFilter.SetBounds(24, 20, width - 48, 64);
            LayoutCards(pnlServices, pnlSvcList, pnlSvcForm, 100, 0);

            int row2 = pnlSvcForm.Height - 20 - btnDeleteSvc.Height;
            int row1 = row2 - 6 - btnAddSvc.Height;

            btnDeleteSvc.Top = row2;
            btnClearSvc.Top = row2;
            btnAddSvc.Top = row1;
            btnUpdateSvc.Top = row1;
            lblSvcMessage.Top = row1 - 4 - lblSvcMessage.Height;
        }

        private void dgvServices_VisibleChanged(object sender, EventArgs e)
        {
            if (dgvServices.Visible && selectedSvcId < 0 && IsHandleCreated)
            {
                BeginInvoke(new MethodInvoker(ClearSvcSelection));
            }
        }

        private void ClearSvcSelection()
        {
            dgvServices.CurrentCell = null;
            dgvServices.ClearSelection();
        }

        private void RefreshServiceCount()
        {
            int count = svcView.Count;
            lblSvcCount.Text = count == 1 ? "1 service" : count + " services";
            lblNoServices.Visible = count == 0;
            lblNoServices.BringToFront();
        }

        private void ApplyServiceFilter()
        {
            string text = EscapeFilterText(txtSvcSearch.Text.Trim());
            string status = cmbSvcFilter.SelectedItem.ToString();
            string filter = "";

            if (text.Length > 0)
            {
                filter = "(Service LIKE '%" + text + "%' OR Description LIKE '%" + text + "%')";
            }

            if (status != "All Services")
            {
                if (filter.Length > 0)
                {
                    filter += " AND ";
                }

                filter += status == "Available" ? "IsAvailable = true" : "IsAvailable = false";
            }

            svcView.RowFilter = filter;
            ClearServiceForm();
            RefreshServiceCount();
        }

        private void btnSearchSvc_Click(object sender, EventArgs e)
        {
            ApplyServiceFilter();
        }

        private void btnResetSvc_Click(object sender, EventArgs e)
        {
            txtSvcSearch.Clear();
            cmbSvcFilter.SelectedIndex = 0;
            ApplyServiceFilter();
        }

        private void txtSvcSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ApplyServiceFilter();
            }
        }

        private void dgvServices_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.Value == null)
            {
                return;
            }

            if (dgvServices.Columns[e.ColumnIndex].Name == "Status")
            {
                e.CellStyle.ForeColor = e.Value.ToString() == "Available"
                    ? ThemeHelper.GreenStatColor
                    : ThemeHelper.MutedColor;
            }
        }

        private DataRow FindServiceRow(int id)
        {
            foreach (DataRow row in serviceTable.Rows)
            {
                if ((int)row["ServiceID"] == id)
                {
                    return row;
                }
            }

            return null;
        }

        private bool ServiceNameExists(string name, int ignoreId)
        {
            foreach (DataRow row in serviceTable.Rows)
            {
                if ((int)row["ServiceID"] != ignoreId &&
                    string.Equals(row["Service"].ToString(), name, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private int ServiceUsageCount(string serviceName)
        {
            int count = 0;

            foreach (DataRow row in jobTable.Rows)
            {
                if (row["Service"].ToString() == serviceName)
                {
                    count++;
                }
            }

            return count;
        }

        private void dgvServices_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataRowView view = (DataRowView)dgvServices.Rows[e.RowIndex].DataBoundItem;

            selectedSvcId = (int)view["ServiceID"];
            txtSvcName.Text = view["Service"].ToString();
            txtSvcDesc.Text = view["Description"].ToString();
            txtSvcPrice.Text = ((decimal)view["Price"]).ToString("0.##", CultureInfo.InvariantCulture);
            cmbSvcHours.SelectedItem = ((decimal)view["Hours"]).ToString("0.#", CultureInfo.InvariantCulture);
            chkSvcAvailable.Checked = (bool)view["IsAvailable"];
            lblSvcFormHint.Text = "Editing " + view["Service"];
            lblSvcMessage.Text = "";
        }

        private void ClearServiceForm()
        {
            selectedSvcId = -1;
            txtSvcName.Clear();
            txtSvcDesc.Clear();
            txtSvcPrice.Clear();
            cmbSvcHours.SelectedIndex = -1;
            chkSvcAvailable.Checked = true;
            lblSvcFormHint.Text = "Select a row to edit, or fill the form to add";
            lblSvcMessage.Text = "";
            ClearSvcSelection();
        }

        private void btnClearSvc_Click(object sender, EventArgs e)
        {
            ClearServiceForm();
        }

        private string ValidateServiceForm(int ignoreId)
        {
            string name = txtSvcName.Text.Trim();
            string desc = txtSvcDesc.Text.Trim();
            decimal price;

            if (Validator.IsEmpty(name))
            {
                txtSvcName.Focus();
                return "Enter the service name.";
            }

            if (name.Length < 3)
            {
                txtSvcName.Focus();
                return "The service name needs at least 3 characters.";
            }

            if (ServiceNameExists(name, ignoreId))
            {
                txtSvcName.Focus();
                return "A service with this name already exists.";
            }

            if (desc.Length < 5)
            {
                txtSvcDesc.Focus();
                return "Enter a description (at least 5 characters).";
            }

            if (!TryParsePrice(txtSvcPrice.Text, out price))
            {
                txtSvcPrice.Focus();
                return "Price must be a number between 1 and 1,000,000.";
            }

            if (cmbSvcHours.SelectedIndex < 0)
            {
                cmbSvcHours.Focus();
                return "Select the estimated hours.";
            }

            return "";
        }

        private void btnAddSvc_Click(object sender, EventArgs e)
        {
            if (selectedSvcId >= 0)
            {
                ShowMessage(lblSvcMessage, "A service is selected. Click Clear to add a new one.", true);
                return;
            }

            string error = ValidateServiceForm(-1);

            if (error.Length > 0)
            {
                ShowMessage(lblSvcMessage, error, true);
                return;
            }

            decimal price;
            TryParsePrice(txtSvcPrice.Text, out price);
            decimal hours = decimal.Parse(cmbSvcHours.SelectedItem.ToString(), CultureInfo.InvariantCulture);
            string name = txtSvcName.Text.Trim();
            string desc = txtSvcDesc.Text.Trim();
            int newId;

            try
            {
                newId = adminData.AddService(name, desc, hours, price, chkSvcAvailable.Checked);
            }
            catch (Exception ex)
            {
                ShowMessage(lblSvcMessage, "Database error: " + ex.Message, true);
                return;
            }

            serviceTable.Rows.Add(newId, name, desc, hours, price, chkSvcAvailable.Checked);
            ClearServiceForm();
            RefreshServiceCount();
            ShowMessage(lblSvcMessage, name + " added to the catalog.", false);
        }

        private void btnUpdateSvc_Click(object sender, EventArgs e)
        {
            if (selectedSvcId < 0)
            {
                ShowMessage(lblSvcMessage, "Select a service from the list first.", true);
                return;
            }

            string error = ValidateServiceForm(selectedSvcId);

            if (error.Length > 0)
            {
                ShowMessage(lblSvcMessage, error, true);
                return;
            }

            decimal price;
            TryParsePrice(txtSvcPrice.Text, out price);
            decimal hours = decimal.Parse(cmbSvcHours.SelectedItem.ToString(), CultureInfo.InvariantCulture);
            string newName = txtSvcName.Text.Trim();

            string desc = txtSvcDesc.Text.Trim();
            try
            {
                adminData.UpdateService(selectedSvcId, newName, desc, hours, price, chkSvcAvailable.Checked);
            }
            catch (Exception ex)
            {
                ShowMessage(lblSvcMessage, "Database error: " + ex.Message, true);
                return;
            }

            DataRow row = FindServiceRow(selectedSvcId);
            string oldName = row["Service"].ToString();

            row["Service"] = newName;
            row["Description"] = desc;
            row["Hours"] = hours;
            row["Price"] = price;
            row["IsAvailable"] = chkSvcAvailable.Checked;

            if (oldName != newName)
            {
                foreach (DataRow job in jobTable.Rows)
                {
                    if (job["Service"].ToString() == oldName)
                    {
                        job["Service"] = newName;
                    }
                }
            }

            RefreshDashboardStats();
            ShowMessage(lblSvcMessage, "Service updated.", false);
        }

        private void btnDeleteSvc_Click(object sender, EventArgs e)
        {
            if (selectedSvcId < 0)
            {
                ShowMessage(lblSvcMessage, "Select a service from the list first.", true);
                return;
            }

            DataRow row = FindServiceRow(selectedSvcId);
            string name = row["Service"].ToString();
            int usage = ServiceUsageCount(name);

            if (usage > 0)
            {
                ShowMessage(lblSvcMessage, name + " is used by " + usage + " job(s). Mark it unavailable instead.", true);
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Delete the service " + name + "?",
                "AutoCare",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                adminData.DeleteService(selectedSvcId);
            }
            catch (Exception ex)
            {
                ShowMessage(lblSvcMessage, "Database error: " + ex.Message, true);
                return;
            }

            serviceTable.Rows.Remove(row);
            ClearServiceForm();
            RefreshServiceCount();
            ShowMessage(lblSvcMessage, name + " deleted.", false);
        }
    }
}
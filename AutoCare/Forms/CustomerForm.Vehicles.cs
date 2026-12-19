using System;
using System.Data;
using System.Text;
using System.Windows.Forms;
using AutoCare.Enums;
using AutoCare.Helpers;
using AutoCare.Models;

namespace AutoCare.Forms
{
    public partial class CustomerForm
    {
        private DataTable vehicleTable;
        private int selectedVehicleId = -1;

        private void InitializeVehiclesPage()
        {
            vehicleTable = new DataTable();
            vehicleTable.Columns.Add("ID", typeof(int));
            vehicleTable.Columns.Add("Registration", typeof(string));
            vehicleTable.Columns.Add("Type", typeof(string));
            vehicleTable.Columns.Add("Brand", typeof(string));
            vehicleTable.Columns.Add("Model", typeof(string));
            vehicleTable.Columns.Add("Year", typeof(int));

            customerData.LoadVehicles(vehicleTable);

            string[] typeNames = Enum.GetNames(typeof(VehicleType));

            cmbType.DataSource = typeNames;
            cmbType.SelectedIndex = -1;

            string[] filterItems = new string[typeNames.Length + 1];
            filterItems[0] = "All Types";
            Array.Copy(typeNames, 0, filterItems, 1, typeNames.Length);

            cmbVehicleFilter.DataSource = filterItems;
            cmbVehicleFilter.SelectedIndex = 0;

            int firstYear = 1980;
            int lastYear = DateTime.Now.Year + 1;
            string[] years = new string[lastYear - firstYear + 1];

            for (int i = 0; i < years.Length; i++)
            {
                years[i] = (lastYear - i).ToString();
            }

            cmbYear.DataSource = years;
            cmbYear.SelectedIndex = -1;

            dgvVehicles.DataSource = vehicleTable.DefaultView;
            dgvVehicles.Columns["ID"].Visible = false;
            dgvVehicles.Columns["Year"].FillWeight = 60;

            pnlVehicleFilter.Dock = DockStyle.None;
            pnlVehicleList.Dock = DockStyle.None;
            pnlVehicleForm.Dock = DockStyle.None;
            pnlVehicleFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            pnlVehicleList.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            pnlVehicleForm.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            pnlVehicles.Resize += pnlVehicles_Resize;
            dgvVehicles.VisibleChanged += dgvVehicles_VisibleChanged;
            dgvVehicles.KeyUp += dgvVehicles_KeyUp;

            LayoutVehiclesPage();

            lblNoVehicles.BringToFront();
            lblVehicleMessage.Text = "";
            RefreshVehicleCount();
        }

        private void pnlVehicles_Resize(object sender, EventArgs e)
        {
            LayoutVehiclesPage();
        }

        private void LayoutVehiclesPage()
        {
            int width = pnlVehicles.ClientSize.Width;
            int height = pnlVehicles.ClientSize.Height;

            if (width < 600 || height < 300)
            {
                return;
            }

            int margin = 24;
            int top = 20;
            int gap = 16;
            int filterHeight = 64;
            int formWidth = 336;
            int cardTop = top + filterHeight + gap;
            int cardHeight = height - cardTop - top;
            int listWidth = width - margin * 2 - formWidth - gap;

            pnlVehicleFilter.SetBounds(margin, top, width - margin * 2, filterHeight);
            pnlVehicleList.SetBounds(margin, cardTop, listWidth, cardHeight);
            pnlVehicleForm.SetBounds(margin + listWidth + gap, cardTop, formWidth, cardHeight);

            int lastRow = pnlVehicleForm.Height - 20 - btnDeleteVehicle.Height;
            btnDeleteVehicle.Top = lastRow;
            btnClearVehicle.Top = lastRow;
            btnAddVehicle.Top = lastRow - btnAddVehicle.Height - 8;
            btnUpdateVehicle.Top = lastRow - btnUpdateVehicle.Height - 8;
            lblVehicleMessage.Top = btnAddVehicle.Top - lblVehicleMessage.Height - 8;
        }

        private void dgvVehicles_VisibleChanged(object sender, EventArgs e)
        {
            if (dgvVehicles.Visible && selectedVehicleId < 0 && IsHandleCreated)
            {
                BeginInvoke(new MethodInvoker(ClearVehicleSelection));
            }
        }

        private void ClearVehicleSelection()
        {
            dgvVehicles.CurrentCell = null;
            dgvVehicles.ClearSelection();
        }

        private void RefreshVehicleCount()
        {
            int count = vehicleTable.DefaultView.Count;
            lblVehicleCount.Text = count == 1 ? "1 vehicle" : count + " vehicles";
            lblNoVehicles.Visible = count == 0;
            RefreshDashboardStats();
        }

        private void ApplyVehicleFilter()
        {
            string text = EscapeFilterText(txtVehicleSearch.Text.Trim());
            string type = cmbVehicleFilter.SelectedItem.ToString();
            string filter = "";

            if (text.Length > 0)
            {
                filter = "(Registration LIKE '%" + text + "%' OR Brand LIKE '%" + text + "%' OR Model LIKE '%" + text + "%')";
            }

            if (type != "All Types")
            {
                if (filter.Length > 0)
                {
                    filter += " AND ";
                }

                filter += "Type = '" + type + "'";
            }

            vehicleTable.DefaultView.RowFilter = filter;
            ClearVehicleForm();
            RefreshVehicleCount();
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

        private void btnSearchVehicle_Click(object sender, EventArgs e)
        {
            ApplyVehicleFilter();
        }

        private void btnResetVehicle_Click(object sender, EventArgs e)
        {
            txtVehicleSearch.Clear();
            cmbVehicleFilter.SelectedIndex = 0;
            ApplyVehicleFilter();
        }

        private void txtVehicleSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ApplyVehicleFilter();
            }
        }

        private void dgvVehicles_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataRowView view = (DataRowView)dgvVehicles.Rows[e.RowIndex].DataBoundItem;

            selectedVehicleId = (int)view["ID"];
            txtReg.Text = view["Registration"].ToString();
            cmbType.SelectedItem = view["Type"].ToString();
            txtBrand.Text = view["Brand"].ToString();
            txtModel.Text = view["Model"].ToString();
            cmbYear.SelectedItem = view["Year"].ToString();
            lblVehicleFormHint.Text = "Editing " + view["Registration"].ToString();
            lblVehicleMessage.Text = "";
        }

        private void dgvVehicles_KeyUp(object sender, KeyEventArgs e)
        {
            bool arrow = e.KeyCode == Keys.Up || e.KeyCode == Keys.Down;

            if (arrow && dgvVehicles.CurrentRow != null)
            {
                dgvVehicles_CellClick(dgvVehicles, new DataGridViewCellEventArgs(0, dgvVehicles.CurrentRow.Index));
            }
        }

        private Vehicle ReadVehicleForm()
        {
            Vehicle vehicle = new Vehicle();
            vehicle.VehicleId = selectedVehicleId;
            vehicle.Registration = txtReg.Text.Trim().ToUpper();
            vehicle.VehicleType = cmbType.SelectedItem.ToString();
            vehicle.Brand = txtBrand.Text.Trim();
            vehicle.Model = txtModel.Text.Trim();
            vehicle.VehicleYear = int.Parse(cmbYear.SelectedItem.ToString());
            return vehicle;
        }

        private void dgvVehicles_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex >= 0 && dgvVehicles.Columns[e.ColumnIndex].Name == "Registration")
            {
                e.CellStyle.ForeColor = ThemeHelper.CyanColor;
            }
        }

        private void btnAddVehicle_Click(object sender, EventArgs e)
        {
            string error;

            try
            {
                error = ValidateVehicleForm(-1);
            }
            catch (Exception ex)
            {
                ShowVehicleMessage("Database error: " + ex.Message, true);
                return;
            }

            if (error.Length > 0)
            {
                ShowVehicleMessage(error, true);
                return;
            }

            try
            {
                customerData.AddVehicle(ReadVehicleForm());
                customerData.LoadVehicles(vehicleTable);
            }
            catch (Exception ex)
            {
                ShowVehicleMessage("Database error: " + ex.Message, true);
                return;
            }

            ClearVehicleForm();
            RefreshVehicleCount();
            ShowVehicleMessage("Vehicle added.", false);
        }

        private void btnUpdateVehicle_Click(object sender, EventArgs e)
        {
            if (selectedVehicleId < 0)
            {
                ShowVehicleMessage("Select a vehicle from the list first.", true);
                return;
            }

            string error;

            try
            {
                error = ValidateVehicleForm(selectedVehicleId);
            }
            catch (Exception ex)
            {
                ShowVehicleMessage("Database error: " + ex.Message, true);
                return;
            }

            if (error.Length > 0)
            {
                ShowVehicleMessage(error, true);
                return;
            }

            try
            {
                customerData.UpdateVehicle(ReadVehicleForm());
            }
            catch (Exception ex)
            {
                ShowVehicleMessage("Database error: " + ex.Message, true);
                return;
            }

            DataRow row = FindVehicleRow(selectedVehicleId);

            row["Registration"] = txtReg.Text.Trim().ToUpper();
            row["Type"] = cmbType.SelectedItem.ToString();
            row["Brand"] = txtBrand.Text.Trim();
            row["Model"] = txtModel.Text.Trim();
            row["Year"] = int.Parse(cmbYear.SelectedItem.ToString());

            RefreshVehicleCount();
            ShowVehicleMessage("Vehicle updated.", false);
        }

        private void btnDeleteVehicle_Click(object sender, EventArgs e)
        {
            if (selectedVehicleId < 0)
            {
                ShowVehicleMessage("Select a vehicle from the list first.", true);
                return;
            }

            bool hasJobs;

            try
            {
                hasJobs = customerData.VehicleHasJobs(selectedVehicleId);
            }
            catch (Exception ex)
            {
                ShowVehicleMessage("Database error: " + ex.Message, true);
                return;
            }

            if (hasJobs)
            {
                ShowVehicleMessage("This vehicle has repair jobs and cannot be deleted.", true);
                return;
            }

            DataRow row = FindVehicleRow(selectedVehicleId);

            DialogResult answer = MessageBox.Show(
                "Delete vehicle " + row["Registration"] + "?",
                "AutoCare",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                customerData.DeleteVehicle(selectedVehicleId);
            }
            catch (Exception ex)
            {
                ShowVehicleMessage("Database error: " + ex.Message, true);
                return;
            }

            vehicleTable.Rows.Remove(row);

            ClearVehicleForm();
            RefreshVehicleCount();
            ShowVehicleMessage("Vehicle deleted.", false);
        }

        private void btnClearVehicle_Click(object sender, EventArgs e)
        {
            ClearVehicleForm();
        }

        private void ClearVehicleForm()
        {
            selectedVehicleId = -1;
            txtReg.Clear();
            cmbType.SelectedIndex = -1;
            txtBrand.Clear();
            txtModel.Clear();
            cmbYear.SelectedIndex = -1;
            lblVehicleFormHint.Text = "Select a row to edit, or fill the form to add";
            lblVehicleMessage.Text = "";
            ClearVehicleSelection();
        }

        private string ValidateVehicleForm(int ignoreId)
        {
            string reg = txtReg.Text.Trim();
            string brand = txtBrand.Text.Trim();
            string model = txtModel.Text.Trim();

            if (Validator.IsEmpty(reg))
            {
                txtReg.Focus();
                return "Enter the registration number.";
            }

            if (!Validator.IsValidRegistration(reg))
            {
                txtReg.Focus();
                return "Registration number: 4 to 20 letters, digits, spaces or hyphens.";
            }

            if (cmbType.SelectedIndex < 0)
            {
                cmbType.Focus();
                return "Select the vehicle type.";
            }

            if (!Validator.IsValidBrandOrModel(brand))
            {
                txtBrand.Focus();
                return "Brand must be 2 to 50 characters.";
            }

            if (!Validator.IsValidBrandOrModel(model))
            {
                txtModel.Focus();
                return "Model must be 2 to 50 characters.";
            }

            if (cmbYear.SelectedIndex < 0)
            {
                cmbYear.Focus();
                return "Select the model year.";
            }

            if (customerData.RegistrationExists(reg.ToUpper(), ignoreId))
            {
                txtReg.Focus();
                return "This registration number is already registered.";
            }

            return "";
        }

        private DataRow FindVehicleRow(int id)
        {
            foreach (DataRow row in vehicleTable.Rows)
            {
                if ((int)row["ID"] == id)
                {
                    return row;
                }
            }

            return null;
        }

        private void ShowVehicleMessage(string text, bool isError)
        {
            lblVehicleMessage.ForeColor = isError ? ThemeHelper.ErrorTextColor : ThemeHelper.GreenStatColor;
            lblVehicleMessage.Text = text;
        }
    }
}
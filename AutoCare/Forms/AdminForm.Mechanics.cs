using System;
using System.Data;
using System.Windows.Forms;
using AutoCare.Helpers;

namespace AutoCare.Forms
{
    public partial class AdminForm
    {
        private DataView mechView;
        private int selectedMechId = -1;

        private void InitializeMechanicsPage()
        {
            mechView = new DataView(mechanicTable);
            mechView.Sort = "Name ASC";

            string[] filterItems = new string[] { "All Mechanics", "AVAILABLE", "BUSY", "ON_LEAVE", "INACTIVE" };
            cmbMechFilter.DataSource = filterItems;
            cmbMechFilter.SelectedIndex = 0;

            string[] years = new string[41];

            for (int i = 0; i < years.Length; i++)
            {
                years[i] = i.ToString();
            }

            cmbMechExp.DataSource = years;
            cmbMechExp.SelectedIndex = -1;

            dgvMechanics.DataSource = mechView;
            dgvMechanics.Columns["MechanicID"].HeaderText = "ID";
            dgvMechanics.Columns["MechanicID"].FillWeight = 28;
            dgvMechanics.Columns["Email"].Visible = false;
            dgvMechanics.Columns["Phone"].Visible = false;
            dgvMechanics.Columns["IsActive"].Visible = false;
            dgvMechanics.Columns["Name"].FillWeight = 90;
            dgvMechanics.Columns["Specialization"].FillWeight = 110;
            dgvMechanics.Columns["Experience"].HeaderText = "Exp";
            dgvMechanics.Columns["Experience"].FillWeight = 32;
            dgvMechanics.Columns["Availability"].FillWeight = 75;
            dgvMechanics.Columns["ActiveJobs"].HeaderText = "Jobs";
            dgvMechanics.Columns["ActiveJobs"].FillWeight = 32;
            dgvMechanics.Columns["Account"].FillWeight = 60;

            lblMechMessage.Text = "";

            dgvMechanics.CellClick += dgvMechanics_CellClick;
            dgvMechanics.CellFormatting += dgvMechanics_CellFormatting;
            dgvMechanics.VisibleChanged += dgvMechanics_VisibleChanged;
            btnSearchMech.Click += btnSearchMech_Click;
            btnResetMech.Click += btnResetMech_Click;
            txtMechSearch.KeyDown += txtMechSearch_KeyDown;
            txtMechPhone.KeyPress += txtMechPhone_KeyPress;
            btnAddMech.Click += btnAddMech_Click;
            btnUpdateMech.Click += btnUpdateMech_Click;
            btnToggleMech.Click += btnToggleMech_Click;
            btnClearMech.Click += btnClearMech_Click;
            pnlMechanics.Resize += pnlMechanics_Resize;

            LayoutMechanicsPage();
            RefreshMechanicCount();
        }

        private void pnlMechanics_Resize(object sender, EventArgs e)
        {
            LayoutMechanicsPage();
        }

        private void LayoutMechanicsPage()
        {
            int width = pnlMechanics.ClientSize.Width;

            if (width < 600 || pnlMechanics.ClientSize.Height < 300)
            {
                return;
            }

            pnlMechFilter.SetBounds(24, 20, width - 48, 64);
            LayoutCards(pnlMechanics, pnlMechList, pnlMechForm, 100, 0);

            int row2 = pnlMechForm.Height - 20 - btnToggleMech.Height;
            int row1 = row2 - 6 - btnAddMech.Height;

            btnToggleMech.Top = row2;
            btnClearMech.Top = row2;
            btnAddMech.Top = row1;
            btnUpdateMech.Top = row1;
            lblMechMessage.Top = row1 - 4 - lblMechMessage.Height;
        }

        private void dgvMechanics_VisibleChanged(object sender, EventArgs e)
        {
            if (dgvMechanics.Visible && selectedMechId < 0 && IsHandleCreated)
            {
                BeginInvoke(new MethodInvoker(ClearMechSelection));
            }
        }

        private void ClearMechSelection()
        {
            dgvMechanics.CurrentCell = null;
            dgvMechanics.ClearSelection();
        }

        private void RefreshMechanicCount()
        {
            int count = mechView.Count;
            lblMechCount.Text = count == 1 ? "1 mechanic" : count + " mechanics";
            lblNoMechanics.Visible = count == 0;
            lblNoMechanics.BringToFront();
        }

        private void ApplyMechanicFilter()
        {
            string text = EscapeFilterText(txtMechSearch.Text.Trim());
            string status = cmbMechFilter.SelectedItem.ToString();
            string filter = "";

            if (text.Length > 0)
            {
                filter = "(Name LIKE '%" + text + "%' OR Specialization LIKE '%" + text + "%' OR Email LIKE '%" + text + "%')";
            }

            if (status != "All Mechanics")
            {
                if (filter.Length > 0)
                {
                    filter += " AND ";
                }

                if (status == "INACTIVE")
                {
                    filter += "IsActive = false";
                }
                else
                {
                    filter += "IsActive = true AND Availability = '" + status + "'";
                }
            }

            mechView.RowFilter = filter;
            ClearMechanicForm();
            RefreshMechanicCount();
        }

        private void btnSearchMech_Click(object sender, EventArgs e)
        {
            ApplyMechanicFilter();
        }

        private void btnResetMech_Click(object sender, EventArgs e)
        {
            txtMechSearch.Clear();
            cmbMechFilter.SelectedIndex = 0;
            ApplyMechanicFilter();
        }

        private void txtMechSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ApplyMechanicFilter();
            }
        }

        private void txtMechPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void dgvMechanics_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.Value == null)
            {
                return;
            }

            string column = dgvMechanics.Columns[e.ColumnIndex].Name;

            if (column == "Availability")
            {
                string value = e.Value.ToString();

                if (value == "AVAILABLE")
                {
                    e.CellStyle.ForeColor = ThemeHelper.GreenStatColor;
                }
                else if (value == "BUSY")
                {
                    e.CellStyle.ForeColor = ThemeHelper.AmberColor;
                }
                else
                {
                    e.CellStyle.ForeColor = ThemeHelper.MutedColor;
                }

                e.Value = value.Replace("_", " ");
                e.FormattingApplied = true;
            }
            else if (column == "Account" && e.Value.ToString() == "Inactive")
            {
                e.CellStyle.ForeColor = ThemeHelper.ErrorTextColor;
            }
        }

        private DataRow FindMechanicRow(int id)
        {
            foreach (DataRow row in mechanicTable.Rows)
            {
                if ((int)row["MechanicID"] == id)
                {
                    return row;
                }
            }

            return null;
        }

        private void dgvMechanics_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataRowView view = (DataRowView)dgvMechanics.Rows[e.RowIndex].DataBoundItem;

            selectedMechId = (int)view["MechanicID"];
            txtMechName.Text = view["Name"].ToString();
            txtMechEmail.Text = view["Email"].ToString();
            txtMechEmail.ReadOnly = true;
            txtMechPhone.Text = view["Phone"].ToString();
            txtMechSpec.Text = view["Specialization"].ToString();
            cmbMechExp.SelectedItem = view["Experience"].ToString();
            txtMechPw.Clear();
            txtMechPw.ReadOnly = true;
            btnToggleMech.Text = (bool)view["IsActive"] ? "Deactivate" : "Activate";
            lblMechFormHint.Text = "Editing " + view["Name"];
            lblMechMessage.Text = "";
        }

        private void ClearMechanicForm()
        {
            selectedMechId = -1;
            txtMechName.Clear();
            txtMechEmail.Clear();
            txtMechEmail.ReadOnly = false;
            txtMechPhone.Clear();
            txtMechSpec.Clear();
            cmbMechExp.SelectedIndex = -1;
            txtMechPw.Clear();
            txtMechPw.ReadOnly = false;
            btnToggleMech.Text = "Deactivate";
            lblMechFormHint.Text = "Select a row to edit, or fill the form to add";
            lblMechMessage.Text = "";
            ClearMechSelection();
        }

        private void btnClearMech_Click(object sender, EventArgs e)
        {
            ClearMechanicForm();
        }

        private string ValidateMechanicForm(bool adding)
        {
            string name = txtMechName.Text.Trim();
            string email = txtMechEmail.Text.Trim();
            string phone = txtMechPhone.Text.Trim();
            string spec = txtMechSpec.Text.Trim();

            if (Validator.IsEmpty(name))
            {
                txtMechName.Focus();
                return "Enter the mechanic's full name.";
            }

            if (!Validator.IsValidName(name))
            {
                txtMechName.Focus();
                return "Name must be at least 3 letters. Digits and symbols are not allowed.";
            }

            if (adding)
            {
                if (Validator.IsEmpty(email))
                {
                    txtMechEmail.Focus();
                    return "Enter the email address.";
                }

                if (!Validator.IsValidEmail(email))
                {
                    txtMechEmail.Focus();
                    return "Enter a valid email address.";
                }

                if (EmailInUse(email, -1))
                {
                    txtMechEmail.Focus();
                    return "This email is already used by another account.";
                }
            }

            if (Validator.IsEmpty(phone))
            {
                txtMechPhone.Focus();
                return "Enter the phone number.";
            }

            if (!Validator.IsValidPhone(phone))
            {
                txtMechPhone.Focus();
                return "Phone must be 11 digits and start with 01.";
            }

            if (spec.Length < 3)
            {
                txtMechSpec.Focus();
                return "Enter the specialization (at least 3 characters).";
            }

            if (cmbMechExp.SelectedIndex < 0)
            {
                cmbMechExp.Focus();
                return "Select the years of experience.";
            }

            if (adding && !Validator.IsStrongPassword(txtMechPw.Text))
            {
                txtMechPw.Focus();
                return "Password needs at least 8 characters, with a letter and a digit.";
            }

            return "";
        }

        private void btnAddMech_Click(object sender, EventArgs e)
        {
            if (selectedMechId >= 0)
            {
                ShowMessage(lblMechMessage, "A mechanic is selected. Click Clear to add a new one.", true);
                return;
            }

            string error = ValidateMechanicForm(true);

            if (error.Length > 0)
            {
                ShowMessage(lblMechMessage, error, true);
                return;
            }

            string name = txtMechName.Text.Trim();
            string email = txtMechEmail.Text.Trim();
            string phone = txtMechPhone.Text.Trim();
            string spec = txtMechSpec.Text.Trim();
            int exp = int.Parse(cmbMechExp.SelectedItem.ToString());
            int newId;

            try
            {
                newId = adminData.AddMechanic(name, email, phone, spec, exp, txtMechPw.Text);
            }
            catch (Exception ex)
            {
                ShowMessage(lblMechMessage, "Database error: " + ex.Message, true);
                return;
            }

            mechanicTable.Rows.Add(newId, name, email, phone, spec, exp, "AVAILABLE", true, 0);
            ClearMechanicForm();
            RefreshDashboardStats();
            RefreshMechanicCount();
            ShowMessage(lblMechMessage, name + " added. The mechanic can log in with the initial password.", false);
        }

        private void btnUpdateMech_Click(object sender, EventArgs e)
        {
            if (selectedMechId < 0)
            {
                ShowMessage(lblMechMessage, "Select a mechanic from the list first.", true);
                return;
            }

            string error = ValidateMechanicForm(false);

            if (error.Length > 0)
            {
                ShowMessage(lblMechMessage, error, true);
                return;
            }

            string name = txtMechName.Text.Trim();
            string phone = txtMechPhone.Text.Trim();
            string spec = txtMechSpec.Text.Trim();
            int exp = int.Parse(cmbMechExp.SelectedItem.ToString());

            try
            {
                adminData.UpdateMechanic(selectedMechId, name, phone, spec, exp);
            }
            catch (Exception ex)
            {
                ShowMessage(lblMechMessage, "Database error: " + ex.Message, true);
                return;
            }

            DataRow row = FindMechanicRow(selectedMechId);
            row["Name"] = name;
            row["Phone"] = phone;
            row["Specialization"] = spec;
            row["Experience"] = exp;

            RefreshDashboardStats();
            ShowMessage(lblMechMessage, "Mechanic updated.", false);
        }

        private void btnToggleMech_Click(object sender, EventArgs e)
        {
            if (selectedMechId < 0)
            {
                ShowMessage(lblMechMessage, "Select a mechanic from the list first.", true);
                return;
            }

            DataRow row = FindMechanicRow(selectedMechId);
            bool isActive = (bool)row["IsActive"];
            string name = row["Name"].ToString();

            if (isActive)
            {
                int activeJobs = (int)row["ActiveJobs"];

                if (activeJobs > 0)
                {
                    ShowMessage(lblMechMessage, name + " has " + activeJobs + " active job(s). They must be finished first.", true);
                    return;
                }

                DialogResult answer = MessageBox.Show(
                    "Deactivate " + name + "? The mechanic will not be able to log in.",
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
                adminData.SetUserActive(selectedMechId, !isActive);
            }
            catch (Exception ex)
            {
                ShowMessage(lblMechMessage, "Database error: " + ex.Message, true);
                return;
            }

            row["IsActive"] = !isActive;
            ClearMechanicForm();
            RefreshDashboardStats();
            RefreshMechanicCount();
            ShowMessage(lblMechMessage, name + (isActive ? " deactivated." : " activated."), false);
        }
    }
}
using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using AutoCare.Helpers;

namespace AutoCare.Forms
{
    public partial class AdminForm
    {
        private DataView partView;
        private int selectedPartId = -1;

        private void InitializePartsPage()
        {
            partView = new DataView(partTable);
            partView.Sort = "Part ASC";

            string[] filterItems = new string[] { "All Parts", "Low Stock", "Stock OK" };
            cmbPartFilter.DataSource = filterItems;
            cmbPartFilter.SelectedIndex = 0;

            dgvParts.DataSource = partView;
            dgvParts.Columns["PartID"].HeaderText = "ID";
            dgvParts.Columns["PartID"].FillWeight = 28;
            dgvParts.Columns["Part"].FillWeight = 90;
            dgvParts.Columns["Description"].FillWeight = 130;
            dgvParts.Columns["Price"].HeaderText = "Price (Tk)";
            dgvParts.Columns["Price"].FillWeight = 55;
            dgvParts.Columns["Price"].DefaultCellStyle.Format = "N0";
            dgvParts.Columns["Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvParts.Columns["Price"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvParts.Columns["Stock"].FillWeight = 38;
            dgvParts.Columns["Stock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvParts.Columns["Stock"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvParts.Columns["ReorderLevel"].HeaderText = "Reorder";
            dgvParts.Columns["ReorderLevel"].FillWeight = 42;
            dgvParts.Columns["ReorderLevel"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvParts.Columns["ReorderLevel"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvParts.Columns["StockState"].HeaderText = "State";
            dgvParts.Columns["StockState"].FillWeight = 42;

            lblPartMessage.Text = "";

            dgvParts.CellClick += dgvParts_CellClick;
            dgvParts.CellFormatting += dgvParts_CellFormatting;
            dgvParts.VisibleChanged += dgvParts_VisibleChanged;
            btnSearchPart.Click += btnSearchPart_Click;
            btnResetPart.Click += btnResetPart_Click;
            txtPartSearch.KeyDown += txtPartSearch_KeyDown;
            txtPartPrice.KeyPress += PriceKeyPress;
            txtPartStock.KeyPress += DigitsKeyPress;
            txtPartReorder.KeyPress += DigitsKeyPress;
            txtPartRestock.KeyPress += DigitsKeyPress;
            btnAddPart.Click += btnAddPart_Click;
            btnUpdatePart.Click += btnUpdatePart_Click;
            btnRestockPart.Click += btnRestockPart_Click;
            btnDeletePart.Click += btnDeletePart_Click;
            btnClearPart.Click += btnClearPart_Click;
            pnlParts.Resize += pnlParts_Resize;

            LayoutPartsPage();
            RefreshPartCount();
        }

        private void pnlParts_Resize(object sender, EventArgs e)
        {
            LayoutPartsPage();
        }

        private void LayoutPartsPage()
        {
            int width = pnlParts.ClientSize.Width;

            if (width < 600 || pnlParts.ClientSize.Height < 300)
            {
                return;
            }

            pnlPartFilter.SetBounds(24, 20, width - 48, 64);
            LayoutCards(pnlParts, pnlPartList, pnlPartForm, 100, 0);

            int row3 = pnlPartForm.Height - 20 - btnClearPart.Height;
            int row2 = row3 - 6 - btnRestockPart.Height;
            int row1 = row2 - 6 - btnAddPart.Height;

            btnClearPart.Top = row3;
            btnRestockPart.Top = row2;
            btnDeletePart.Top = row2;
            btnAddPart.Top = row1;
            btnUpdatePart.Top = row1;
            lblPartMessage.Top = row1 - 4 - lblPartMessage.Height;
        }

        private void dgvParts_VisibleChanged(object sender, EventArgs e)
        {
            if (dgvParts.Visible && selectedPartId < 0 && IsHandleCreated)
            {
                BeginInvoke(new MethodInvoker(ClearPartSelection));
            }
        }

        private void ClearPartSelection()
        {
            dgvParts.CurrentCell = null;
            dgvParts.ClearSelection();
        }

        private void RefreshPartCount()
        {
            int count = partView.Count;
            lblPartCount.Text = count == 1 ? "1 part" : count + " parts";
            lblNoParts.Visible = count == 0;
            lblNoParts.BringToFront();
        }

        private void ApplyPartFilter()
        {
            string text = EscapeFilterText(txtPartSearch.Text.Trim());
            string state = cmbPartFilter.SelectedItem.ToString();
            string filter = "";

            if (text.Length > 0)
            {
                filter = "(Part LIKE '%" + text + "%' OR Description LIKE '%" + text + "%')";
            }

            if (state != "All Parts")
            {
                if (filter.Length > 0)
                {
                    filter += " AND ";
                }

                filter += state == "Low Stock" ? "StockState = 'LOW'" : "StockState = 'OK'";
            }

            partView.RowFilter = filter;
            ClearPartForm();
            RefreshPartCount();
        }

        private void btnSearchPart_Click(object sender, EventArgs e)
        {
            ApplyPartFilter();
        }

        private void btnResetPart_Click(object sender, EventArgs e)
        {
            txtPartSearch.Clear();
            cmbPartFilter.SelectedIndex = 0;
            ApplyPartFilter();
        }

        private void txtPartSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ApplyPartFilter();
            }
        }

        private void dgvParts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            string column = dgvParts.Columns[e.ColumnIndex].Name;

            if (column == "Stock" || column == "StockState")
            {
                DataRowView view = dgvParts.Rows[e.RowIndex].DataBoundItem as DataRowView;

                if (view != null && view["StockState"].ToString() == "LOW")
                {
                    e.CellStyle.ForeColor = ThemeHelper.AmberColor;
                }
            }
        }

        private DataRow FindPartRow(int id)
        {
            foreach (DataRow row in partTable.Rows)
            {
                if ((int)row["PartID"] == id)
                {
                    return row;
                }
            }

            return null;
        }

        private bool PartNameExists(string name, int ignoreId)
        {
            foreach (DataRow row in partTable.Rows)
            {
                if ((int)row["PartID"] != ignoreId &&
                    string.Equals(row["Part"].ToString(), name, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private int PartUsageCount(string partName)
        {
            int count = 0;

            foreach (DataRow row in jobPartTable.Rows)
            {
                if (row["Part"].ToString() == partName)
                {
                    count++;
                }
            }

            return count;
        }

        private void dgvParts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataRowView view = (DataRowView)dgvParts.Rows[e.RowIndex].DataBoundItem;

            selectedPartId = (int)view["PartID"];
            txtPartName.Text = view["Part"].ToString();
            txtPartDesc.Text = view["Description"].ToString();
            txtPartPrice.Text = ((decimal)view["Price"]).ToString("0.##", CultureInfo.InvariantCulture);
            txtPartStock.Text = view["Stock"].ToString();
            txtPartStock.ReadOnly = true;
            txtPartReorder.Text = view["ReorderLevel"].ToString();
            txtPartRestock.Clear();
            lblPartFormHint.Text = "Editing " + view["Part"];
            lblPartMessage.Text = "";
        }

        private void ClearPartForm()
        {
            selectedPartId = -1;
            txtPartName.Clear();
            txtPartDesc.Clear();
            txtPartPrice.Clear();
            txtPartStock.Clear();
            txtPartStock.ReadOnly = false;
            txtPartReorder.Clear();
            txtPartRestock.Clear();
            lblPartFormHint.Text = "Select a row to edit, or fill the form to add";
            lblPartMessage.Text = "";
            ClearPartSelection();
        }

        private void btnClearPart_Click(object sender, EventArgs e)
        {
            ClearPartForm();
        }

        private string ValidatePartForm(bool adding, int ignoreId)
        {
            string name = txtPartName.Text.Trim();
            string desc = txtPartDesc.Text.Trim();
            decimal price;
            int stock;
            int reorder;

            if (Validator.IsEmpty(name))
            {
                txtPartName.Focus();
                return "Enter the part name.";
            }

            if (name.Length < 3)
            {
                txtPartName.Focus();
                return "The part name needs at least 3 characters.";
            }

            if (PartNameExists(name, ignoreId))
            {
                txtPartName.Focus();
                return "A part with this name already exists.";
            }

            if (desc.Length > 0 && desc.Length < 5)
            {
                txtPartDesc.Focus();
                return "The description needs at least 5 characters, or leave it empty.";
            }

            if (!TryParsePrice(txtPartPrice.Text, out price))
            {
                txtPartPrice.Focus();
                return "Price must be a number between 1 and 1,000,000.";
            }

            if (adding)
            {
                if (!int.TryParse(txtPartStock.Text.Trim(), out stock) || stock < 0 || stock > 10000)
                {
                    txtPartStock.Focus();
                    return "Opening stock must be a whole number from 0 to 10,000.";
                }
            }

            if (!int.TryParse(txtPartReorder.Text.Trim(), out reorder) || reorder < 0 || reorder > 1000)
            {
                txtPartReorder.Focus();
                return "Reorder level must be a whole number from 0 to 1,000.";
            }

            return "";
        }

        private void btnAddPart_Click(object sender, EventArgs e)
        {
            if (selectedPartId >= 0)
            {
                ShowMessage(lblPartMessage, "A part is selected. Click Clear to add a new one.", true);
                return;
            }

            string error = ValidatePartForm(true, -1);

            if (error.Length > 0)
            {
                ShowMessage(lblPartMessage, error, true);
                return;
            }

            decimal price;
            TryParsePrice(txtPartPrice.Text, out price);
            string name = txtPartName.Text.Trim();
            string desc = txtPartDesc.Text.Trim();
            int stock = int.Parse(txtPartStock.Text.Trim());
            int reorder = int.Parse(txtPartReorder.Text.Trim());
            int newId;

            try
            {
                newId = adminData.AddPart(name, desc, price, stock, reorder, adminId);
            }
            catch (Exception ex)
            {
                ShowMessage(lblPartMessage, "Database error: " + ex.Message, true);
                return;
            }

            partTable.Rows.Add(newId, name, desc, price, stock, reorder);
            ClearPartForm();
            RefreshDashboardStats();
            RefreshPartCount();
            ShowMessage(lblPartMessage, name + " added to the inventory.", false);
        }

        private void btnUpdatePart_Click(object sender, EventArgs e)
        {
            if (selectedPartId < 0)
            {
                ShowMessage(lblPartMessage, "Select a part from the list first.", true);
                return;
            }

            string error = ValidatePartForm(false, selectedPartId);

            if (error.Length > 0)
            {
                ShowMessage(lblPartMessage, error, true);
                return;
            }

            decimal price;
            TryParsePrice(txtPartPrice.Text, out price);
            string newName = txtPartName.Text.Trim();

            string desc = txtPartDesc.Text.Trim();
            int reorder = int.Parse(txtPartReorder.Text.Trim());

            try
            {
                adminData.UpdatePart(selectedPartId, newName, desc, price, reorder);
            }
            catch (Exception ex)
            {
                ShowMessage(lblPartMessage, "Database error: " + ex.Message, true);
                return;
            }

            DataRow row = FindPartRow(selectedPartId);
            string oldName = row["Part"].ToString();

            row["Part"] = newName;
            row["Description"] = desc;
            row["Price"] = price;
            row["ReorderLevel"] = reorder;

            if (oldName != newName)
            {
                foreach (DataRow line in jobPartTable.Rows)
                {
                    if (line["Part"].ToString() == oldName)
                    {
                        line["Part"] = newName;
                    }
                }
            }

            RefreshDashboardStats();
            ShowMessage(lblPartMessage, "Part updated.", false);
        }

        private void btnRestockPart_Click(object sender, EventArgs e)
        {
            if (selectedPartId < 0)
            {
                ShowMessage(lblPartMessage, "Select a part from the list first.", true);
                return;
            }

            string text = txtPartRestock.Text.Trim();
            int quantity;

            if (text.Length == 0)
            {
                txtPartRestock.Focus();
                ShowMessage(lblPartMessage, "Enter the quantity to add.", true);
                return;
            }

            if (!int.TryParse(text, out quantity) || quantity < 1 || quantity > 10000)
            {
                txtPartRestock.Focus();
                ShowMessage(lblPartMessage, "Quantity must be between 1 and 10,000.", true);
                return;
            }

            int newStock;
            try
            {
                newStock = adminData.RestockPart(selectedPartId, quantity, adminId);
            }
            catch (Exception ex)
            {
                ShowMessage(lblPartMessage, "Database error: " + ex.Message, true);
                return;
            }

            DataRow row = FindPartRow(selectedPartId);
            row["Stock"] = newStock;

            txtPartStock.Text = newStock.ToString();
            txtPartRestock.Clear();
            RefreshDashboardStats();
            ShowMessage(lblPartMessage, "Added " + quantity + " to " + row["Part"] + ". Stock is now " + newStock + ".", false);
        }

        private void btnDeletePart_Click(object sender, EventArgs e)
        {
            if (selectedPartId < 0)
            {
                ShowMessage(lblPartMessage, "Select a part from the list first.", true);
                return;
            }

            DataRow row = FindPartRow(selectedPartId);
            string name = row["Part"].ToString();
            int usage = PartUsageCount(name);

            if (usage > 0)
            {
                ShowMessage(lblPartMessage, name + " is used on " + usage + " job(s) and cannot be deleted.", true);
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Delete the part " + name + "?",
                "AutoCare",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                adminData.DeletePart(selectedPartId);
            }
            catch (Exception ex)
            {
                ShowMessage(lblPartMessage, "Database error: " + ex.Message, true);
                return;
            }

            partTable.Rows.Remove(row);
            ClearPartForm();
            RefreshDashboardStats();
            RefreshPartCount();
            ShowMessage(lblPartMessage, name + " deleted.", false);
        }
    }
}
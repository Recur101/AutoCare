using System;
using System.Data;
using System.Windows.Forms;
using AutoCare.Helpers;

namespace AutoCare.Forms
{
    public partial class CustomerForm
    {
        private string[] requestVehicleRegs = new string[0];
        private string[] requestVehicleNames = new string[0];

        private void InitializeRequestPage()
        {
            dgvServices.DataSource = serviceTable.DefaultView;
            dgvServices.Columns["ServiceID"].Visible = false;
            dgvServices.Columns["Description"].FillWeight = 170;
            dgvServices.Columns["Time"].FillWeight = 50;
            dgvServices.Columns["Price"].FillWeight = 50;
            dgvServices.Columns["Price"].HeaderText = "Price (Tk)";
            dgvServices.Columns["Price"].DefaultCellStyle.Format = "N0";
            dgvServices.Columns["Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvServices.Columns["Price"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            lblServiceCount.Text = serviceTable.Rows.Count + " services";
            lblRequestMessage.Text = "";

            dgvServices.SelectionChanged += dgvServices_SelectionChanged;
            btnSubmitRequest.Click += btnSubmitRequest_Click;
            btnClearRequest.Click += btnClearRequest_Click;
            pnlRequest.Resize += pnlRequest_Resize;
            pnlRequest.VisibleChanged += pnlRequest_VisibleChanged;

            LayoutRequestPage();
            LoadRequestVehicles();
            UpdateSelectedService();
        }

        private void pnlRequest_Resize(object sender, EventArgs e)
        {
            LayoutRequestPage();
        }

        private void pnlRequest_VisibleChanged(object sender, EventArgs e)
        {
            if (pnlRequest.Visible)
            {
                LayoutRequestPage();
                LoadRequestVehicles();
            }
        }

        private void LayoutRequestPage()
        {
            LayoutCards(pnlRequest, pnlServiceList, pnlRequestForm, 20, 0);

            int buttonTop = pnlRequestForm.Height - 20 - btnSubmitRequest.Height;
            btnSubmitRequest.Top = buttonTop;
            btnClearRequest.Top = buttonTop;
            lblRequestMessage.Top = buttonTop - 8 - lblRequestMessage.Height;
        }

        private void LoadRequestVehicles()
        {
            string previous = "";

            if (cmbRequestVehicle.SelectedIndex >= 0 && cmbRequestVehicle.SelectedIndex < requestVehicleRegs.Length)
            {
                previous = requestVehicleRegs[cmbRequestVehicle.SelectedIndex];
            }

            int count = vehicleTable.Rows.Count;
            requestVehicleRegs = new string[count];
            requestVehicleNames = new string[count];
            string[] labels = new string[count];
            int restore = -1;

            for (int i = 0; i < count; i++)
            {
                DataRow row = vehicleTable.Rows[i];
                requestVehicleRegs[i] = row["Registration"].ToString();
                requestVehicleNames[i] = row["Brand"] + " " + row["Model"];
                labels[i] = requestVehicleRegs[i] + "  -  " + requestVehicleNames[i];

                if (requestVehicleRegs[i] == previous)
                {
                    restore = i;
                }
            }

            cmbRequestVehicle.DataSource = labels;
            cmbRequestVehicle.SelectedIndex = restore;
        }

        private DataRowView GetSelectedServiceRow()
        {
            if (dgvServices.SelectedRows.Count == 0)
            {
                return null;
            }

            return dgvServices.SelectedRows[0].DataBoundItem as DataRowView;
        }

        private void dgvServices_SelectionChanged(object sender, EventArgs e)
        {
            UpdateSelectedService();
        }

        private void UpdateSelectedService()
        {
            DataRowView service = GetSelectedServiceRow();

            if (service == null)
            {
                lblSelectedService.Text = "No service selected";
                lblSelectedPrice.Text = "Estimated time: -";
                lblEstimate.Text = "Tk 0";
                return;
            }

            lblSelectedService.Text = service["Service"].ToString();
            lblSelectedPrice.Text = "Estimated time: " + service["Time"];
            lblEstimate.Text = FormatMoney((decimal)service["Price"]);
        }

        private bool HasActiveJob(string registration, string serviceName)
        {
            foreach (DataRow row in jobTable.Rows)
            {
                string status = row["Status"].ToString();
                bool active = status == "PENDING" || status == "ASSIGNED" || status == "IN_PROGRESS";

                if (active &&
                    string.Equals(row["Registration"].ToString(), registration, StringComparison.OrdinalIgnoreCase) &&
                    row["Service"].ToString() == serviceName)
                {
                    return true;
                }
            }

            return false;
        }

        private void btnSubmitRequest_Click(object sender, EventArgs e)
        {
            DataRowView service = GetSelectedServiceRow();

            if (service == null)
            {
                ShowMessage(lblRequestMessage, "Select a service from the list.", true);
                return;
            }

            if (requestVehicleRegs.Length == 0)
            {
                ShowMessage(lblRequestMessage, "Add a vehicle on the My Vehicles page first.", true);
                return;
            }

            if (cmbRequestVehicle.SelectedIndex < 0)
            {
                cmbRequestVehicle.Focus();
                ShowMessage(lblRequestMessage, "Select the vehicle for this service.", true);
                return;
            }

            string problem = txtProblem.Text.Trim();

            if (problem.Length > 0 && problem.Length < 5)
            {
                txtProblem.Focus();
                ShowMessage(lblRequestMessage, "Describe the problem in at least 5 characters, or leave it empty.", true);
                return;
            }

            string registration = requestVehicleRegs[cmbRequestVehicle.SelectedIndex];
            string vehicleName = requestVehicleNames[cmbRequestVehicle.SelectedIndex];
            string serviceName = service["Service"].ToString();

            if (HasActiveJob(registration, serviceName))
            {
                ShowMessage(lblRequestMessage, "This vehicle already has an active request for this service.", true);
                return;
            }

            int jobId = nextJobId;

            jobTable.Rows.Add(
                jobId,
                registration,
                vehicleName,
                serviceName,
                "Not assigned",
                "PENDING",
                DateTime.Now,
                (decimal)service["Price"]);

            nextJobId++;
            txtProblem.Clear();
            cmbRequestVehicle.SelectedIndex = -1;
            RefreshDashboardStats();
            ShowMessage(lblRequestMessage, "Request #" + jobId + " submitted. Status: PENDING.", false);
        }

        private void btnClearRequest_Click(object sender, EventArgs e)
        {
            cmbRequestVehicle.SelectedIndex = -1;
            txtProblem.Clear();
            lblRequestMessage.Text = "";
        }
    }
}
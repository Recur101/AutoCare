using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using AutoCare.Enums;
using AutoCare.Helpers;

namespace AutoCare.Forms
{
    public partial class CustomerForm
    {
        private DataView invoiceView;
        private DataView paymentView;
        private string[] payMethodNames;
        private int lastInvoiceJobId = -2;

        private void InitializeHistoryPage()
        {
            payMethodNames = Enum.GetNames(typeof(PaymentMethod));
            string[] methodLabels = new string[payMethodNames.Length];

            for (int i = 0; i < payMethodNames.Length; i++)
            {
                methodLabels[i] = payMethodNames[i].Replace("_", " ");
            }

            cmbPayMethod.DataSource = methodLabels;
            cmbPayMethod.SelectedIndex = -1;

            invoiceView = new DataView(jobTable);
            invoiceView.RowFilter = "Status = 'COMPLETED' OR Status = 'PAID'";
            invoiceView.Sort = "Requested DESC, JobID DESC";

            paymentView = new DataView(paymentTable);
            paymentView.Sort = "[Date] DESC, PaymentID DESC";

            dgvInvoices.DataSource = invoiceView;
            dgvInvoices.Columns["JobID"].HeaderText = "Job #";
            dgvInvoices.Columns["JobID"].FillWeight = 35;
            dgvInvoices.Columns["Registration"].Visible = false;
            dgvInvoices.Columns["Mechanic"].Visible = false;
            dgvInvoices.Columns["Status"].Visible = false;
            dgvInvoices.Columns["Vehicle"].FillWeight = 90;
            dgvInvoices.Columns["Service"].FillWeight = 90;
            dgvInvoices.Columns["Requested"].FillWeight = 75;
            dgvInvoices.Columns["Requested"].DefaultCellStyle.Format = "dd MMM yyyy";
            dgvInvoices.Columns["Total"].HeaderText = "Total (Tk)";
            dgvInvoices.Columns["Total"].FillWeight = 60;
            dgvInvoices.Columns["Total"].DefaultCellStyle.Format = "N0";
            dgvInvoices.Columns["Total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvInvoices.Columns["Total"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvInvoices.Columns["Payment"].FillWeight = 50;

            dgvPayments.DataSource = paymentView;
            dgvPayments.Columns["PaymentID"].HeaderText = "Receipt #";
            dgvPayments.Columns["JobID"].HeaderText = "Job #";
            dgvPayments.Columns["Amount"].HeaderText = "Amount (Tk)";
            dgvPayments.Columns["PaymentID"].DisplayIndex = 0;
            dgvPayments.Columns["JobID"].DisplayIndex = 1;
            dgvPayments.Columns["Date"].DisplayIndex = 2;
            dgvPayments.Columns["Method"].DisplayIndex = 3;
            dgvPayments.Columns["Amount"].DisplayIndex = 4;
            dgvPayments.Columns["PaymentID"].FillWeight = 50;
            dgvPayments.Columns["JobID"].FillWeight = 40;
            dgvPayments.Columns["Date"].FillWeight = 70;
            dgvPayments.Columns["Date"].DefaultCellStyle.Format = "dd MMM yyyy";
            dgvPayments.Columns["Method"].FillWeight = 80;
            dgvPayments.Columns["Amount"].FillWeight = 60;
            dgvPayments.Columns["Amount"].DefaultCellStyle.Format = "N0";
            dgvPayments.Columns["Amount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvPayments.Columns["Amount"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            lblPayMessage.Text = "";
            txtPayRef.ReadOnly = true;

            dgvInvoices.SelectionChanged += dgvInvoices_SelectionChanged;
            dgvInvoices.CellFormatting += dgvInvoices_CellFormatting;
            dgvPayments.CellFormatting += dgvPayments_CellFormatting;
            cmbPayMethod.SelectedIndexChanged += cmbPayMethod_SelectedIndexChanged;
            btnPayNow.Click += btnPayNow_Click;
            pnlHistory.Resize += pnlHistory_Resize;
            pnlHistory.VisibleChanged += pnlHistory_VisibleChanged;

            LayoutHistoryPage();
            RefreshInvoiceCount();
            UpdatePayForm();
        }

        private void pnlHistory_Resize(object sender, EventArgs e)
        {
            LayoutHistoryPage();
        }

        private void pnlHistory_VisibleChanged(object sender, EventArgs e)
        {
            if (!pnlHistory.Visible)
            {
                return;
            }

            LayoutHistoryPage();

            if (focusJobId >= 0)
            {
                SelectGridRow(dgvInvoices, focusJobId);
                focusJobId = -1;
            }

            dgvPayments.CurrentCell = null;
            dgvPayments.ClearSelection();
            RefreshInvoiceCount();
            UpdatePayForm();
        }

        private void LayoutHistoryPage()
        {
            LayoutCards(pnlHistory, pnlHistoryList, pnlPayForm, 20, 0);

            int buttonTop = pnlPayForm.Height - 20 - btnPayNow.Height;
            btnPayNow.Top = buttonTop;
            lblPayMessage.Top = buttonTop - 8 - lblPayMessage.Height;
        }

        private void RefreshInvoiceCount()
        {
            int count = invoiceView.Count;
            lblInvoiceCount.Text = count == 1 ? "1 invoice" : count + " invoices";
        }

        private void dgvInvoices_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.Value == null)
            {
                return;
            }

            if (dgvInvoices.Columns[e.ColumnIndex].Name == "Payment")
            {
                string value = e.Value.ToString();

                if (value == "PAID")
                {
                    e.CellStyle.ForeColor = ThemeHelper.GreenStatColor;
                }
                else if (value == "DUE")
                {
                    e.CellStyle.ForeColor = ThemeHelper.AmberColor;
                }
                else
                {
                    e.CellStyle.ForeColor = ThemeHelper.MutedColor;
                }
            }
        }

        private void dgvPayments_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.Value == null)
            {
                return;
            }

            if (dgvPayments.Columns[e.ColumnIndex].Name == "Method")
            {
                e.Value = e.Value.ToString().Replace("_", " ");
                e.FormattingApplied = true;
            }
        }

        private void dgvInvoices_SelectionChanged(object sender, EventArgs e)
        {
            int jobId = GetSelectedJobId(dgvInvoices);

            if (jobId != lastInvoiceJobId)
            {
                lastInvoiceJobId = jobId;
                lblPayMessage.Text = "";
                cmbPayMethod.SelectedIndex = -1;
                txtPayRef.Clear();
            }

            UpdatePayForm();
        }

        private void cmbPayMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateReferenceBox();
        }

        private void UpdateReferenceBox()
        {
            bool needsReference =
                cmbPayMethod.Enabled &&
                cmbPayMethod.SelectedIndex >= 0 &&
                payMethodNames[cmbPayMethod.SelectedIndex] != "CASH";

            txtPayRef.ReadOnly = !needsReference;

            if (!needsReference)
            {
                txtPayRef.Clear();
            }
        }

        private decimal PaidTotal(int jobId)
        {
            decimal sum = 0m;

            foreach (DataRow row in paymentTable.Rows)
            {
                if ((int)row["JobID"] == jobId)
                {
                    sum += (decimal)row["Amount"];
                }
            }

            return sum;
        }

        private string PaymentSummary(int jobId)
        {
            foreach (DataRow row in paymentTable.Rows)
            {
                if ((int)row["JobID"] == jobId)
                {
                    return ((DateTime)row["Date"]).ToString("dd MMM yyyy") + " by " + row["Method"].ToString().Replace("_", " ");
                }
            }

            return "";
        }

        private void UpdatePayForm()
        {
            int jobId = GetSelectedJobId(dgvInvoices);
            DataRow job = jobId < 0 ? null : FindJobRow(jobId);

            if (job == null)
            {
                lblPayJob.Text = "No job selected";
                lblPayVehicle.Text = "";
                lblAmountDue.Text = FormatMoney(0m);
                lblPayStatus.Text = "";
                cmbPayMethod.Enabled = false;
                btnPayNow.Enabled = false;
                UpdateReferenceBox();
                return;
            }

            string status = job["Status"].ToString();
            decimal total = (decimal)job["Total"];
            decimal remaining = total - PaidTotal(jobId);
            bool canPay = status == "COMPLETED" && remaining > 0m;

            lblPayJob.Text = "#" + jobId + "  " + job["Service"];
            lblPayVehicle.Text = job["Registration"] + "  \u2022  " + job["Vehicle"];

            if (status == "PAID")
            {
                lblAmountDue.Text = FormatMoney(total);
                lblPayStatus.Text = "PAID  \u2022  " + PaymentSummary(jobId);
                lblPayStatus.ForeColor = ThemeHelper.GreenStatColor;
            }
            else
            {
                lblAmountDue.Text = FormatMoney(remaining);
                lblPayStatus.Text = "PAYMENT DUE";
                lblPayStatus.ForeColor = ThemeHelper.AmberColor;
            }

            cmbPayMethod.Enabled = canPay;
            btnPayNow.Enabled = canPay;
            UpdateReferenceBox();
        }

        private bool IsValidReference(string text)
        {
            return Regex.IsMatch(text, @"^[A-Za-z0-9\-]{6,30}$");
        }

        private void btnPayNow_Click(object sender, EventArgs e)
        {
            int jobId = GetSelectedJobId(dgvInvoices);
            DataRow job = jobId < 0 ? null : FindJobRow(jobId);

            if (job == null)
            {
                ShowMessage(lblPayMessage, "Select a job from the list.", true);
                return;
            }

            string status = job["Status"].ToString();
            decimal remaining = (decimal)job["Total"] - PaidTotal(jobId);

            if (status == "PAID" || remaining <= 0m)
            {
                ShowMessage(lblPayMessage, "This job is already paid.", true);
                return;
            }

            if (status != "COMPLETED")
            {
                ShowMessage(lblPayMessage, "Only completed jobs can be paid.", true);
                return;
            }

            if (cmbPayMethod.SelectedIndex < 0)
            {
                cmbPayMethod.Focus();
                ShowMessage(lblPayMessage, "Select a payment method.", true);
                return;
            }

            string method = payMethodNames[cmbPayMethod.SelectedIndex];
            string reference = txtPayRef.Text.Trim();

            if (method != "CASH")
            {
                if (reference.Length == 0)
                {
                    txtPayRef.Focus();
                    ShowMessage(lblPayMessage, "Enter the transaction reference.", true);
                    return;
                }

                if (!IsValidReference(reference))
                {
                    txtPayRef.Focus();
                    ShowMessage(lblPayMessage, "Reference: 6 to 30 letters, digits or hyphens.", true);
                    return;
                }
            }

            DialogResult answer = MessageBox.Show(
                "Pay " + FormatMoney(remaining) + " for job #" + jobId + " by " + method.Replace("_", " ") + "?",
                "AutoCare",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            int receipt;

            try
            {
                receipt = customerData.PayJob(jobId, method, reference);
                ReloadJobs();
            }
            catch (Exception ex)
            {
                ShowMessage(lblPayMessage, "Database error: " + ex.Message, true);
                return;
            }

            if (receipt == 0)
            {
                ShowMessage(lblPayMessage, "This job cannot be paid any more. The list has been refreshed.", true);
                return;
            }

            RefreshDashboardStats();
            SelectGridRow(dgvInvoices, jobId);

            cmbPayMethod.SelectedIndex = -1;
            txtPayRef.Clear();
            UpdatePayForm();

            dgvPayments.CurrentCell = null;
            dgvPayments.ClearSelection();

            ShowMessage(lblPayMessage, "Payment received. Receipt #" + receipt + ".", false);
        }
    }
}
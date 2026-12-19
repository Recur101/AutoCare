using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using AutoCare.Enums;
using AutoCare.Helpers;

namespace AutoCare.Forms
{
    public partial class AdminForm
    {
        private DataTable reportTable;
        private DataView reportView;

        private string[] reportNames = new string[]
        {
            "Revenue by Month",
            "Jobs by Status",
            "Mechanic Performance",
            "Popular Services",
            "Low Stock Parts"
        };

        private string[] reportNotes = new string[]
        {
            "Payments received, grouped by the month of payment.",
            "Every job in the period, grouped by its current status.",
            "Finished and paid work per mechanic, ranked by revenue.",
            "Services ranked by how often they were requested (cancelled jobs excluded).",
            "Parts at or below their reorder level, with a suggested order quantity."
        };

        private string[] periodNames = new string[]
        {
            "All Time",
            "Last 30 Days",
            "Last 90 Days",
            "This Year"
        };

        private void InitializeReportsPage()
        {
            cmbReportType.DataSource = reportNames;
            cmbReportType.SelectedIndex = 0;
            cmbReportPeriod.DataSource = periodNames;
            cmbReportPeriod.SelectedIndex = 0;

            cmbReportType.SelectedIndexChanged += cmbReport_SelectedIndexChanged;
            cmbReportPeriod.SelectedIndexChanged += cmbReport_SelectedIndexChanged;
            btnRefreshReport.Click += btnRefreshReport_Click;
            btnExportReport.Click += btnExportReport_Click;
            pnlReports.Resize += pnlReports_Resize;
            pnlReports.VisibleChanged += pnlReports_VisibleChanged;

            LayoutReportsPage();
            RunReport();
        }

        private void pnlReports_Resize(object sender, EventArgs e)
        {
            LayoutReportsPage();
        }

        private void pnlReports_VisibleChanged(object sender, EventArgs e)
        {
            if (pnlReports.Visible)
            {
                LayoutReportsPage();
                RunReport();
            }
        }

        private void LayoutReportsPage()
        {
            int width = pnlReports.ClientSize.Width;
            int height = pnlReports.ClientSize.Height;

            if (width < 600 || height < 300)
            {
                return;
            }

            pnlReportFilter.SetBounds(24, 20, width - 48, 64);
            pnlReportCard.SetBounds(24, 100, width - 48, height - 120);
        }

        private void cmbReport_SelectedIndexChanged(object sender, EventArgs e)
        {
            RunReport();
        }

        private void btnRefreshReport_Click(object sender, EventArgs e)
        {
            ReloadAdminData();
            RunReport();
        }

        private DateTime PeriodStart()
        {
            switch (cmbReportPeriod.SelectedIndex)
            {
                case 1:
                    return DateTime.Today.AddDays(-30);
                case 2:
                    return DateTime.Today.AddDays(-90);
                case 3:
                    return new DateTime(DateTime.Today.Year, 1, 1);
                default:
                    return DateTime.MinValue;
            }
        }

        private void RunReport()
        {
            if (cmbReportType.SelectedIndex < 0 || cmbReportPeriod.SelectedIndex < 0)
            {
                return;
            }

            int type = cmbReportType.SelectedIndex;
            DateTime start = PeriodStart();
            string summary = "";

            cmbReportPeriod.Enabled = type != 4;

            switch (type)
            {
                case 0:
                    reportTable = BuildRevenueReport(start, out summary);
                    break;
                case 1:
                    reportTable = BuildStatusReport(start, out summary);
                    break;
                case 2:
                    reportTable = BuildMechanicReport(start, out summary);
                    break;
                case 3:
                    reportTable = BuildServiceReport(start, out summary);
                    break;
                default:
                    reportTable = BuildLowStockReport(out summary);
                    break;
            }

            reportView = new DataView(reportTable);

            switch (type)
            {
                case 0:
                    reportView.Sort = "Key DESC";
                    break;
                case 2:
                    reportView.Sort = "Revenue DESC, JobsDone DESC";
                    break;
                case 3:
                    reportView.Sort = "Requests DESC, Revenue DESC";
                    break;
                case 4:
                    reportView.Sort = "Stock ASC";
                    break;
            }

            dgvReport.DataSource = reportView;

            foreach (DataGridViewColumn column in dgvReport.Columns)
            {
                if (column.Name == "Key")
                {
                    column.Visible = false;
                    continue;
                }

                if (column.ValueType == typeof(int) || column.ValueType == typeof(decimal))
                {
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

                    if (column.ValueType == typeof(decimal))
                    {
                        column.DefaultCellStyle.Format = "N0";
                    }
                }
            }

            SetReportHeaders(type);

            lblReportTitle.Text = reportNames[type];
            lblReportNote.Text = reportNotes[type];
            lblReportSummary.Text = summary;
            lblNoReport.Visible = reportView.Count == 0;
            lblNoReport.BringToFront();
        }

        private void SetReportHeaders(int type)
        {
            switch (type)
            {
                case 0:
                    dgvReport.Columns["Revenue"].HeaderText = "Revenue (Tk)";
                    break;
                case 1:
                    dgvReport.Columns["Value"].HeaderText = "Value (Tk)";
                    break;
                case 2:
                    dgvReport.Columns["JobsDone"].HeaderText = "Jobs Done";
                    dgvReport.Columns["ActiveNow"].HeaderText = "Active Now";
                    dgvReport.Columns["Revenue"].HeaderText = "Revenue (Tk)";
                    break;
                case 3:
                    dgvReport.Columns["Revenue"].HeaderText = "Revenue (Tk)";
                    break;
                case 4:
                    dgvReport.Columns["ReorderLevel"].HeaderText = "Reorder Level";
                    dgvReport.Columns["Suggested"].HeaderText = "Suggested Order";
                    break;
            }
        }

        private DataRow FindReportRow(DataTable table, string column, string value)
        {
            foreach (DataRow row in table.Rows)
            {
                if (row[column].ToString() == value)
                {
                    return row;
                }
            }

            return null;
        }

        private DataTable BuildRevenueReport(DateTime start, out string summary)
        {
            DataTable table = new DataTable();
            table.Columns.Add("Key", typeof(string));
            table.Columns.Add("Month", typeof(string));
            table.Columns.Add("Payments", typeof(int));
            table.Columns.Add("Revenue", typeof(decimal));

            decimal total = 0m;

            foreach (DataRow payment in paymentTable.Rows)
            {
                DateTime date = (DateTime)payment["Date"];

                if (date < start)
                {
                    continue;
                }

                decimal amount = (decimal)payment["Amount"];
                string key = date.ToString("yyyy-MM", CultureInfo.InvariantCulture);
                DataRow row = FindReportRow(table, "Key", key);

                if (row == null)
                {
                    table.Rows.Add(key, date.ToString("MMM yyyy", CultureInfo.InvariantCulture), 1, amount);
                }
                else
                {
                    row["Payments"] = (int)row["Payments"] + 1;
                    row["Revenue"] = (decimal)row["Revenue"] + amount;
                }

                total += amount;
            }

            summary = "Total revenue: " + FormatMoney(total);
            return table;
        }

        private DataTable BuildStatusReport(DateTime start, out string summary)
        {
            DataTable table = new DataTable();
            table.Columns.Add("Status", typeof(string));
            table.Columns.Add("Jobs", typeof(int));
            table.Columns.Add("Value", typeof(decimal));

            string[] statuses = Enum.GetNames(typeof(JobStatus));
            int allJobs = 0;
            decimal allValue = 0m;

            for (int i = 0; i < statuses.Length; i++)
            {
                int jobs = 0;
                decimal value = 0m;

                foreach (DataRow job in jobTable.Rows)
                {
                    if (job["Status"].ToString() == statuses[i] && (DateTime)job["Requested"] >= start)
                    {
                        jobs++;
                        value += (decimal)job["Total"];
                    }
                }

                table.Rows.Add(statuses[i].Replace("_", " "), jobs, value);
                allJobs += jobs;
                allValue += value;
            }

            summary = allJobs + " jobs  \u2022  " + FormatMoney(allValue);
            return table;
        }

        private DataTable BuildMechanicReport(DateTime start, out string summary)
        {
            DataTable table = new DataTable();
            table.Columns.Add("Mechanic", typeof(string));
            table.Columns.Add("Specialization", typeof(string));
            table.Columns.Add("JobsDone", typeof(int));
            table.Columns.Add("ActiveNow", typeof(int));
            table.Columns.Add("Revenue", typeof(decimal));

            string topName = "";
            decimal topRevenue = 0m;

            foreach (DataRow mech in mechanicTable.Rows)
            {
                int id = (int)mech["MechanicID"];
                int done = 0;
                decimal revenue = 0m;

                foreach (DataRow job in jobTable.Rows)
                {
                    if (job["MechanicID"] == DBNull.Value || (int)job["MechanicID"] != id)
                    {
                        continue;
                    }

                    if ((DateTime)job["Requested"] < start)
                    {
                        continue;
                    }

                    string status = job["Status"].ToString();

                    if (status == "COMPLETED" || status == "PAID")
                    {
                        done++;
                    }

                    if (status == "PAID")
                    {
                        revenue += (decimal)job["Total"];
                    }
                }

                table.Rows.Add(mech["Name"], mech["Specialization"], done, mech["ActiveJobs"], revenue);

                if (revenue > topRevenue)
                {
                    topRevenue = revenue;
                    topName = mech["Name"].ToString();
                }
            }

            summary = topName.Length == 0
                ? "No paid jobs in this period"
                : "Top earner: " + topName + " (" + FormatMoney(topRevenue) + ")";

            return table;
        }

        private DataTable BuildServiceReport(DateTime start, out string summary)
        {
            DataTable table = new DataTable();
            table.Columns.Add("Service", typeof(string));
            table.Columns.Add("Requests", typeof(int));
            table.Columns.Add("Revenue", typeof(decimal));

            string topName = "";
            int topRequests = 0;

            foreach (DataRow service in serviceTable.Rows)
            {
                string name = service["Service"].ToString();
                int requests = 0;
                decimal revenue = 0m;

                foreach (DataRow job in jobTable.Rows)
                {
                    if (job["Service"].ToString() != name || (DateTime)job["Requested"] < start)
                    {
                        continue;
                    }

                    string status = job["Status"].ToString();

                    if (status != "CANCELLED")
                    {
                        requests++;
                    }

                    if (status == "PAID")
                    {
                        revenue += (decimal)job["Total"];
                    }
                }

                table.Rows.Add(name, requests, revenue);

                if (requests > topRequests)
                {
                    topRequests = requests;
                    topName = name;
                }
            }

            summary = topName.Length == 0
                ? "No requests in this period"
                : "Most requested: " + topName + " (" + topRequests + ")";

            return table;
        }

        private DataTable BuildLowStockReport(out string summary)
        {
            DataTable table = new DataTable();
            table.Columns.Add("Part", typeof(string));
            table.Columns.Add("Stock", typeof(int));
            table.Columns.Add("ReorderLevel", typeof(int));
            table.Columns.Add("Suggested", typeof(int));

            int parts = 0;
            decimal orderValue = 0m;

            foreach (DataRow part in partTable.Rows)
            {
                int stock = (int)part["Stock"];
                int reorder = (int)part["ReorderLevel"];

                if (stock > reorder)
                {
                    continue;
                }

                int suggested = Math.Max(0, reorder * 2 - stock);
                table.Rows.Add(part["Part"], stock, reorder, suggested);
                parts++;
                orderValue += suggested * (decimal)part["Price"];
            }

            summary = parts + " part(s) to restock  \u2022  Order value " + FormatMoney(orderValue);
            return table;
        }

        private string CsvText(string text)
        {
            if (text == null)
            {
                return "\"\"";
            }

            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }

        private void WriteCsv(string path)
        {
            using (StreamWriter writer = new StreamWriter(path, false, new UTF8Encoding(true)))
            {
                StringBuilder line = new StringBuilder();
                bool first = true;

                foreach (DataGridViewColumn column in dgvReport.Columns)
                {
                    if (!column.Visible)
                    {
                        continue;
                    }

                    if (!first)
                    {
                        line.Append(',');
                    }

                    line.Append(CsvText(column.HeaderText));
                    first = false;
                }

                writer.WriteLine(line.ToString());

                foreach (DataGridViewRow gridRow in dgvReport.Rows)
                {
                    line.Clear();
                    first = true;

                    foreach (DataGridViewColumn column in dgvReport.Columns)
                    {
                        if (!column.Visible)
                        {
                            continue;
                        }

                        if (!first)
                        {
                            line.Append(',');
                        }

                        object value = gridRow.Cells[column.Index].Value;
                        line.Append(CsvText(Convert.ToString(value, CultureInfo.InvariantCulture)));
                        first = false;
                    }

                    writer.WriteLine(line.ToString());
                }
            }
        }

        private void btnExportReport_Click(object sender, EventArgs e)
        {
            if (reportView == null || reportView.Count == 0)
            {
                MessageBox.Show(
                    "There is no data to export.",
                    "AutoCare",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV file (*.csv)|*.csv";
                dialog.FileName = cmbReportType.SelectedItem.ToString().Replace(" ", "_") + "_" + DateTime.Now.ToString("yyyyMMdd");

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    WriteCsv(dialog.FileName);

                    MessageBox.Show(
                        "Report exported.",
                        "AutoCare",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (IOException)
                {
                    MessageBox.Show(
                        "The file could not be written. Close it if it is open in another program, then try again.",
                        "AutoCare",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                catch (UnauthorizedAccessException)
                {
                    MessageBox.Show(
                        "You do not have permission to save in that folder. Choose another folder.",
                        "AutoCare",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }
    }
}
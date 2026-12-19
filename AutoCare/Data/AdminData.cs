using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace AutoCare.Data
{
    public class AdminData : Database
    {
        private DataTable FillTable(string query)
        {
            DataTable table = new DataTable();
            using (SqlConnection con = GetConnection())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(table);
                }
            }
            return table;
        }

        public DataTable LoadMechanics()
        {
            DataTable table = new DataTable();
            table.Columns.Add("MechanicID", typeof(int));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Email", typeof(string));
            table.Columns.Add("Phone", typeof(string));
            table.Columns.Add("Specialization", typeof(string));
            table.Columns.Add("Experience", typeof(int));
            table.Columns.Add("Availability", typeof(string));
            table.Columns.Add("IsActive", typeof(bool));
            table.Columns.Add("ActiveJobs", typeof(int));
            table.Columns.Add("Account", typeof(string), "IIF(IsActive = true, 'Active', 'Inactive')");

            const string query = @"
                SELECT UserID, FullName, Email, Phone,
                       ISNULL(Specialization, '') AS Specialization,
                       ISNULL(Experience, '0') AS Experience,
                       Availability, IsActive
                FROM dbo.Users
                WHERE Role = 'MECHANIC'";

            DataTable raw = FillTable(query);
            foreach (DataRow r in raw.Rows)
            {
                int exp = 0;
                string expText = r["Experience"].ToString().Trim();
                int spaceIdx = expText.IndexOf(' ');
                if (spaceIdx > 0) expText = expText.Substring(0, spaceIdx);
                int.TryParse(expText, out exp);

                table.Rows.Add(
                    Convert.ToInt32(r["UserID"]),
                    r["FullName"].ToString(),
                    r["Email"].ToString(),
                    r["Phone"].ToString(),
                    r["Specialization"].ToString(),
                    exp,
                    r["Availability"].ToString(),
                    Convert.ToBoolean(r["IsActive"]),
                    0
                );
            }

            return table;
        }

        public DataTable LoadCustomers()
        {
            DataTable table = new DataTable();
            table.Columns.Add("CustomerID", typeof(int));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Email", typeof(string));
            table.Columns.Add("Phone", typeof(string));
            table.Columns.Add("Address", typeof(string));
            table.Columns.Add("Registered", typeof(DateTime));
            table.Columns.Add("IsActive", typeof(bool));
            table.Columns.Add("Vehicles", typeof(int));
            table.Columns.Add("Jobs", typeof(int));
            table.Columns.Add("Account", typeof(string), "IIF(IsActive = true, 'Active', 'Inactive')");

            const string query = @"
                SELECT UserID, FullName, Email, Phone, Address, CreatedAt, IsActive
                FROM dbo.Users
                WHERE Role = 'CUSTOMER'";

            DataTable raw = FillTable(query);
            foreach (DataRow r in raw.Rows)
            {
                table.Rows.Add(
                    Convert.ToInt32(r["UserID"]),
                    r["FullName"].ToString(),
                    r["Email"].ToString(),
                    r["Phone"].ToString(),
                    r["Address"].ToString(),
                    Convert.ToDateTime(r["CreatedAt"]),
                    Convert.ToBoolean(r["IsActive"]),
                    0,
                    0
                );
            }

            return table;
        }

        public DataTable LoadVehicles()
        {
            DataTable table = new DataTable();
            table.Columns.Add("VehicleID", typeof(int));
            table.Columns.Add("OwnerID", typeof(int));
            table.Columns.Add("Registration", typeof(string));
            table.Columns.Add("Brand", typeof(string));
            table.Columns.Add("Model", typeof(string));

            const string query = "SELECT VehicleID, CustomerID, Registration, Brand, Model FROM dbo.Vehicles";
            DataTable raw = FillTable(query);
            foreach (DataRow r in raw.Rows)
            {
                table.Rows.Add(
                    Convert.ToInt32(r["VehicleID"]),
                    Convert.ToInt32(r["CustomerID"]),
                    r["Registration"].ToString(),
                    r["Brand"].ToString(),
                    r["Model"].ToString()
                );
            }

            return table;
        }

        public DataTable LoadServices()
        {
            DataTable table = new DataTable();
            table.Columns.Add("ServiceID", typeof(int));
            table.Columns.Add("Service", typeof(string));
            table.Columns.Add("Description", typeof(string));
            table.Columns.Add("Hours", typeof(decimal));
            table.Columns.Add("Price", typeof(decimal));
            table.Columns.Add("IsAvailable", typeof(bool));
            table.Columns.Add("Status", typeof(string), "IIF(IsAvailable = true, 'Available', 'Unavailable')");

            const string query = "SELECT ServiceID, ServiceName, ISNULL(Description, '') AS Description, ISNULL(EstimatedTime, '1') AS EstimatedTime, Price, IsActive FROM dbo.Services";
            DataTable raw = FillTable(query);
            foreach (DataRow r in raw.Rows)
            {
                decimal hours = 1m;
                string timeText = r["EstimatedTime"].ToString().Trim();
                int spaceIdx = timeText.IndexOf(' ');
                if (spaceIdx > 0) timeText = timeText.Substring(0, spaceIdx);
                decimal.TryParse(timeText, NumberStyles.Number, CultureInfo.InvariantCulture, out hours);

                table.Rows.Add(
                    Convert.ToInt32(r["ServiceID"]),
                    r["ServiceName"].ToString(),
                    r["Description"].ToString(),
                    hours,
                    Convert.ToDecimal(r["Price"]),
                    Convert.ToBoolean(r["IsActive"])
                );
            }

            return table;
        }

        public DataTable LoadParts()
        {
            DataTable table = new DataTable();
            table.Columns.Add("PartID", typeof(int));
            table.Columns.Add("Part", typeof(string));
            table.Columns.Add("Description", typeof(string));
            table.Columns.Add("Price", typeof(decimal));
            table.Columns.Add("Stock", typeof(int));
            table.Columns.Add("ReorderLevel", typeof(int));
            table.Columns.Add("StockState", typeof(string), "IIF(Stock <= ReorderLevel, 'LOW', 'OK')");

            const string query = "SELECT PartID, PartName, ISNULL(Description, '') AS Description, UnitPrice, Stock, ReorderLevel FROM dbo.Parts";
            DataTable raw = FillTable(query);
            foreach (DataRow r in raw.Rows)
            {
                table.Rows.Add(
                    Convert.ToInt32(r["PartID"]),
                    r["PartName"].ToString(),
                    r["Description"].ToString(),
                    Convert.ToDecimal(r["UnitPrice"]),
                    Convert.ToInt32(r["Stock"]),
                    Convert.ToInt32(r["ReorderLevel"])
                );
            }

            return table;
        }

        public DataTable LoadJobs()
        {
            DataTable table = new DataTable();
            table.Columns.Add("JobID", typeof(int));
            table.Columns.Add("CustomerID", typeof(int));
            table.Columns.Add("Customer", typeof(string));
            table.Columns.Add("Registration", typeof(string));
            table.Columns.Add("Vehicle", typeof(string));
            table.Columns.Add("Service", typeof(string));
            table.Columns.Add("MechanicID", typeof(int));
            table.Columns.Add("Mechanic", typeof(string));
            table.Columns.Add("Status", typeof(string));
            table.Columns.Add("Requested", typeof(DateTime));
            table.Columns.Add("Total", typeof(decimal));

            const string query = @"
                SELECT JobID, CustomerID,
                       ISNULL(CustomerName, '') AS CustomerName,
                       ISNULL(RegistrationNumber, '') AS RegistrationNumber,
                       RTRIM(LTRIM(ISNULL(Make, '') + ' ' + ISNULL(Model, ''))) AS Vehicle,
                       ISNULL(ServiceName, '') AS ServiceName,
                       MechanicID,
                       ISNULL(MechanicName, 'Not assigned') AS MechanicName,
                       Status, CreatedAt, TotalAmount
                FROM dbo.vw_AutoCareJobReport";

            DataTable raw = FillTable(query);
            foreach (DataRow r in raw.Rows)
            {
                object mechId = r["MechanicID"] == DBNull.Value ? (object)DBNull.Value : Convert.ToInt32(r["MechanicID"]);
                table.Rows.Add(
                    Convert.ToInt32(r["JobID"]),
                    Convert.ToInt32(r["CustomerID"]),
                    r["CustomerName"].ToString(),
                    r["RegistrationNumber"].ToString(),
                    r["Vehicle"].ToString(),
                    r["ServiceName"].ToString(),
                    mechId,
                    r["MechanicName"].ToString(),
                    r["Status"].ToString(),
                    Convert.ToDateTime(r["CreatedAt"]),
                    Convert.ToDecimal(r["TotalAmount"])
                );
            }

            return table;
        }

        public DataTable LoadPayments()
        {
            DataTable table = new DataTable();
            table.Columns.Add("PaymentID", typeof(int));
            table.Columns.Add("JobID", typeof(int));
            table.Columns.Add("Amount", typeof(decimal));
            table.Columns.Add("Method", typeof(string));
            table.Columns.Add("Date", typeof(DateTime));

            const string query = "SELECT PaymentID, JobID, Amount, PaymentMethod, PaidAt FROM dbo.Payments";
            DataTable raw = FillTable(query);
            foreach (DataRow r in raw.Rows)
            {
                table.Rows.Add(
                    Convert.ToInt32(r["PaymentID"]),
                    Convert.ToInt32(r["JobID"]),
                    Convert.ToDecimal(r["Amount"]),
                    r["PaymentMethod"].ToString(),
                    Convert.ToDateTime(r["PaidAt"])
                );
            }

            return table;
        }

        public DataTable LoadJobParts()
        {
            DataTable table = new DataTable();
            table.Columns.Add("JobID", typeof(int));
            table.Columns.Add("Part", typeof(string));
            table.Columns.Add("Quantity", typeof(int));
            table.Columns.Add("UnitPrice", typeof(decimal));

            const string query = @"
                SELECT jp.JobID, p.PartName, jp.Quantity, jp.UnitPrice
                FROM dbo.JobParts jp
                INNER JOIN dbo.Parts p ON p.PartID = jp.PartID";

            DataTable raw = FillTable(query);
            foreach (DataRow r in raw.Rows)
            {
                table.Rows.Add(
                    Convert.ToInt32(r["JobID"]),
                    r["PartName"].ToString(),
                    Convert.ToInt32(r["Quantity"]),
                    Convert.ToDecimal(r["UnitPrice"])
                );
            }

            return table;
        }

        public int AddMechanic(string name, string email, string phone, string specialization, int experienceYears, string password)
        {
            string hash = BCrypt.Net.BCrypt.HashPassword(password);
            const string query = @"
                INSERT INTO dbo.Users (FullName, Email, Phone, Address, PasswordHash, Role, Specialization, Experience, Availability, IsActive)
                VALUES (@Name, @Email, @Phone, N'Dhaka', @Hash, 'MECHANIC', @Spec, @Exp, 'AVAILABLE', 1);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Hash", hash);
                    cmd.Parameters.AddWithValue("@Spec", specialization);
                    cmd.Parameters.AddWithValue("@Exp", experienceYears.ToString(CultureInfo.InvariantCulture));
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public void UpdateMechanic(int mechanicId, string name, string phone, string specialization, int experienceYears)
        {
            const string query = @"
                UPDATE dbo.Users
                SET FullName = @Name, Phone = @Phone, Specialization = @Spec, Experience = @Exp
                WHERE UserID = @ID AND Role = 'MECHANIC'";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", mechanicId);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Spec", specialization);
                    cmd.Parameters.AddWithValue("@Exp", experienceYears.ToString(CultureInfo.InvariantCulture));
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void SetUserActive(int userId, bool isActive)
        {
            const string query = "UPDATE dbo.Users SET IsActive = @Active WHERE UserID = @ID";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", userId);
                    cmd.Parameters.AddWithValue("@Active", isActive);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public int AddService(string name, string description, decimal hours, decimal price, bool isAvailable)
        {
            const string query = @"
                INSERT INTO dbo.Services (ServiceName, Description, EstimatedTime, Price, IsActive)
                VALUES (@Name, @Desc, @Hours, @Price, @Active);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Desc", description);
                    cmd.Parameters.AddWithValue("@Hours", hours.ToString("0.#", CultureInfo.InvariantCulture));
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@Active", isAvailable);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public void UpdateService(int serviceId, string name, string description, decimal hours, decimal price, bool isAvailable)
        {
            const string query = @"
                UPDATE dbo.Services
                SET ServiceName = @Name, Description = @Desc, EstimatedTime = @Hours, Price = @Price, IsActive = @Active
                WHERE ServiceID = @ID";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", serviceId);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Desc", description);
                    cmd.Parameters.AddWithValue("@Hours", hours.ToString("0.#", CultureInfo.InvariantCulture));
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@Active", isAvailable);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteService(int serviceId)
        {
            const string query = "DELETE FROM dbo.Services WHERE ServiceID = @ID";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", serviceId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public int AddPart(string name, string description, decimal price, int stock, int reorderLevel, int adminId)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    const string insertPart = @"
                        INSERT INTO dbo.Parts (PartName, Description, UnitPrice, Stock, ReorderLevel)
                        VALUES (@Name, @Desc, @Price, @Stock, @Reorder);
                        SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    int partId;
                    using (SqlCommand cmd = new SqlCommand(insertPart, con, tx))
                    {
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Desc", string.IsNullOrEmpty(description) ? (object)DBNull.Value : description);
                        cmd.Parameters.AddWithValue("@Price", price);
                        cmd.Parameters.AddWithValue("@Stock", stock);
                        cmd.Parameters.AddWithValue("@Reorder", reorderLevel);
                        partId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    if (stock > 0)
                    {
                        const string insertLog = @"
                            INSERT INTO dbo.StockMovements (PartID, ChangedBy, QuantityChange, Reason)
                            VALUES (@PartID, @ChangedBy, @Qty, N'Opening stock')";

                        using (SqlCommand cmd = new SqlCommand(insertLog, con, tx))
                        {
                            cmd.Parameters.AddWithValue("@PartID", partId);
                            cmd.Parameters.AddWithValue("@ChangedBy", adminId > 0 ? (object)adminId : DBNull.Value);
                            cmd.Parameters.AddWithValue("@Qty", stock);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    tx.Commit();
                    return partId;
                }
            }
        }

        public void UpdatePart(int partId, string name, string description, decimal price, int reorderLevel)
        {
            const string query = @"
                UPDATE dbo.Parts
                SET PartName = @Name, Description = @Desc, UnitPrice = @Price, ReorderLevel = @Reorder
                WHERE PartID = @ID";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", partId);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Desc", string.IsNullOrEmpty(description) ? (object)DBNull.Value : description);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@Reorder", reorderLevel);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public int RestockPart(int partId, int quantity, int adminId)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    const string updateStock = @"
                        UPDATE dbo.Parts SET Stock = Stock + @Qty WHERE PartID = @ID;
                        SELECT Stock FROM dbo.Parts WHERE PartID = @ID;";

                    int newStock;
                    using (SqlCommand cmd = new SqlCommand(updateStock, con, tx))
                    {
                        cmd.Parameters.AddWithValue("@ID", partId);
                        cmd.Parameters.AddWithValue("@Qty", quantity);
                        newStock = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    const string insertLog = @"
                        INSERT INTO dbo.StockMovements (PartID, ChangedBy, QuantityChange, Reason)
                        VALUES (@PartID, @ChangedBy, @Qty, N'Admin restock')";

                    using (SqlCommand cmd = new SqlCommand(insertLog, con, tx))
                    {
                        cmd.Parameters.AddWithValue("@PartID", partId);
                        cmd.Parameters.AddWithValue("@ChangedBy", adminId > 0 ? (object)adminId : DBNull.Value);
                        cmd.Parameters.AddWithValue("@Qty", quantity);
                        cmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                    return newStock;
                }
            }
        }

        public void DeletePart(int partId)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.StockMovements WHERE PartID = @ID", con, tx))
                    {
                        cmd.Parameters.AddWithValue("@ID", partId);
                        cmd.ExecuteNonQuery();
                    }

                    using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.Parts WHERE PartID = @ID", con, tx))
                    {
                        cmd.Parameters.AddWithValue("@ID", partId);
                        cmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                }
            }
        }

        public bool AssignMechanic(int jobId, int mechanicId, int adminId, bool isReassign)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    const string updateJob = @"
                        UPDATE dbo.Jobs
                        SET MechanicID = @MechID, Status = 'ASSIGNED', AssignedAt = SYSDATETIME()
                        WHERE JobID = @JobID AND Status IN ('PENDING', 'ASSIGNED')
                          AND EXISTS (SELECT 1 FROM dbo.Users
                                      WHERE UserID = @MechID AND Role = 'MECHANIC' AND IsActive = 1)";

                    int rows;

                    using (SqlCommand cmd = new SqlCommand(updateJob, con, tx))
                    {
                        cmd.Parameters.AddWithValue("@JobID", jobId);
                        cmd.Parameters.AddWithValue("@MechID", mechanicId);
                        rows = cmd.ExecuteNonQuery();
                    }

                    if (rows == 0)
                    {
                        tx.Rollback();
                        return false;
                    }

                    const string insertLog = @"
                        INSERT INTO dbo.JobStatusLog (JobID, ChangedBy, Status, Note)
                        VALUES (@JobID, @ChangedBy, 'ASSIGNED', @Note)";

                    using (SqlCommand cmd = new SqlCommand(insertLog, con, tx))
                    {
                        cmd.Parameters.AddWithValue("@JobID", jobId);
                        cmd.Parameters.AddWithValue("@ChangedBy", adminId > 0 ? (object)adminId : DBNull.Value);
                        cmd.Parameters.AddWithValue("@Note", isReassign ? "Mechanic reassigned by admin" : "Mechanic assigned by admin");
                        cmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                    return true;
                }
            }
        }

        public bool CancelJob(int jobId, int adminId)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    const string updateJob = @"
                        UPDATE dbo.Jobs
                        SET Status = 'CANCELLED'
                        WHERE JobID = @JobID AND Status IN ('PENDING', 'ASSIGNED')";

                    int rows;

                    using (SqlCommand cmd = new SqlCommand(updateJob, con, tx))
                    {
                        cmd.Parameters.AddWithValue("@JobID", jobId);
                        rows = cmd.ExecuteNonQuery();
                    }

                    if (rows == 0)
                    {
                        tx.Rollback();
                        return false;
                    }

                    const string insertLog = @"
                        INSERT INTO dbo.JobStatusLog (JobID, ChangedBy, Status, Note)
                        VALUES (@JobID, @ChangedBy, 'CANCELLED', N'Cancelled by admin')";

                    using (SqlCommand cmd = new SqlCommand(insertLog, con, tx))
                    {
                        cmd.Parameters.AddWithValue("@JobID", jobId);
                        cmd.Parameters.AddWithValue("@ChangedBy", adminId > 0 ? (object)adminId : DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                    return true;
                }
            }
        }
    }
}
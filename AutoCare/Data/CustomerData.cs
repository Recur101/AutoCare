using System;
using System.Data;
using System.Data.SqlClient;
using AutoCare.Models;

namespace AutoCare.Data
{
    public class CustomerData : Database
    {
        private int customerId;

        public CustomerData(int customerId)
        {
            this.customerId = customerId;
        }

        public void LoadVehicles(DataTable table)
        {
            string query = "SELECT VehicleID AS ID, Registration, VehicleType AS [Type], Brand, Model, VehicleYear AS [Year] " +
                           "FROM Vehicles WHERE CustomerID = @CustomerID";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                table.Clear();
                adapter.Fill(table);
            }
        }

        public bool RegistrationExists(string registration, int vehicleId)
        {
            string query = "SELECT COUNT(*) FROM Vehicles " +
                           "WHERE Registration = @Registration AND VehicleID != @VehicleID";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Registration", registration);
                cmd.Parameters.AddWithValue("@VehicleID", vehicleId);

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        public void AddVehicle(Vehicle vehicle)
        {
            string query = "INSERT INTO Vehicles (CustomerID, Registration, VehicleType, Brand, Model, VehicleYear) " +
                           "VALUES (@CustomerID, @Registration, @Type, @Brand, @Model, @Year)";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);
                cmd.Parameters.AddWithValue("@Registration", vehicle.Registration);
                cmd.Parameters.AddWithValue("@Type", vehicle.VehicleType);
                cmd.Parameters.AddWithValue("@Brand", vehicle.Brand);
                cmd.Parameters.AddWithValue("@Model", vehicle.Model);
                cmd.Parameters.AddWithValue("@Year", vehicle.VehicleYear);
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateVehicle(Vehicle vehicle)
        {
            string query = "UPDATE Vehicles SET Registration = @Registration, VehicleType = @Type, " +
                           "Brand = @Brand, Model = @Model, VehicleYear = @Year " +
                           "WHERE VehicleID = @VehicleID AND CustomerID = @CustomerID";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Registration", vehicle.Registration);
                cmd.Parameters.AddWithValue("@Type", vehicle.VehicleType);
                cmd.Parameters.AddWithValue("@Brand", vehicle.Brand);
                cmd.Parameters.AddWithValue("@Model", vehicle.Model);
                cmd.Parameters.AddWithValue("@Year", vehicle.VehicleYear);
                cmd.Parameters.AddWithValue("@VehicleID", vehicle.VehicleId);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);
                cmd.ExecuteNonQuery();
            }
        }

        public bool VehicleHasJobs(int vehicleId)
        {
            string query = "SELECT COUNT(*) FROM Jobs WHERE VehicleID = @VehicleID";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@VehicleID", vehicleId);

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        public void DeleteVehicle(int vehicleId)
        {
            string query = "DELETE FROM Vehicles WHERE VehicleID = @VehicleID AND CustomerID = @CustomerID";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@VehicleID", vehicleId);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);
                cmd.ExecuteNonQuery();
            }
        }

        public void LoadServices(DataTable table)
        {
            string query = "SELECT ServiceID, ServiceName AS Service, Description, " +
                           "ISNULL(EstimatedTime, '1') + ' h' AS [Time], Price " +
                           "FROM Services WHERE IsActive = 1";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                table.Clear();
                adapter.Fill(table);
            }
        }

        public bool HasActiveJob(int vehicleId, int serviceId)
        {
            string query = "SELECT COUNT(*) FROM Jobs " +
                           "WHERE VehicleID = @VehicleID AND ServiceID = @ServiceID " +
                           "AND Status IN ('PENDING', 'ASSIGNED', 'IN_PROGRESS')";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@VehicleID", vehicleId);
                cmd.Parameters.AddWithValue("@ServiceID", serviceId);

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        public int RequestService(int vehicleId, int serviceId, string problem)
        {
            string query = "SET XACT_ABORT ON; BEGIN TRANSACTION; " +
                           "INSERT INTO Jobs (CustomerID, VehicleID, ServiceID, ProblemDescription, ServicePrice, TotalAmount) " +
                           "SELECT CustomerID, VehicleID, ServiceID, @Problem, Price, Price FROM Vehicles, Services " +
                           "WHERE VehicleID = @VehicleID AND CustomerID = @CustomerID AND ServiceID = @ServiceID AND IsActive = 1; " +
                           "DECLARE @NewJobID INT = CAST(SCOPE_IDENTITY() AS INT); " +
                           "IF @NewJobID IS NOT NULL " +
                           "INSERT INTO JobStatusLog (JobID, ChangedBy, Status, Note) " +
                           "VALUES (@NewJobID, @CustomerID, 'PENDING', N'Requested by customer'); " +
                           "COMMIT TRANSACTION; " +
                           "SELECT @NewJobID;";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@VehicleID", vehicleId);
                cmd.Parameters.AddWithValue("@ServiceID", serviceId);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);
                cmd.Parameters.AddWithValue("@Problem", problem);

                object id = cmd.ExecuteScalar();

                if (id == DBNull.Value)
                {
                    return 0;
                }

                return Convert.ToInt32(id);
            }
        }

        public void LoadJobs(DataTable table)
        {
            string query = "SELECT JobID, RegistrationNumber AS Registration, Make + ' ' + Model AS Vehicle, " +
                           "ServiceName AS Service, ISNULL(MechanicName, 'Not assigned') AS Mechanic, Status, " +
                           "CreatedAt AS Requested, TotalAmount AS Total " +
                           "FROM vw_AutoCareJobReport WHERE CustomerID = @CustomerID";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                table.Clear();
                adapter.Fill(table);
            }
        }

        public bool CancelJob(int jobId)
        {
            string query = "SET XACT_ABORT ON; BEGIN TRANSACTION; " +
                           "UPDATE Jobs SET Status = 'CANCELLED' " +
                           "WHERE JobID = @JobID AND CustomerID = @CustomerID AND Status IN ('PENDING', 'ASSIGNED'); " +
                           "IF @@ROWCOUNT > 0 " +
                           "INSERT INTO JobStatusLog (JobID, ChangedBy, Status, Note) " +
                           "VALUES (@JobID, @CustomerID, 'CANCELLED', N'Cancelled by customer'); " +
                           "COMMIT TRANSACTION;";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@JobID", jobId);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }

        public void LoadPayments(DataTable table)
        {
            string query = "SELECT PaymentID, Payments.JobID, Amount, PaymentMethod AS Method, PaidAt AS [Date] " +
                           "FROM Payments JOIN Jobs ON Jobs.JobID = Payments.JobID " +
                           "WHERE CustomerID = @CustomerID";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                table.Clear();
                adapter.Fill(table);
            }
        }

        public int PayJob(int jobId, string method, string reference)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();

                SqlTransaction transaction = con.BeginTransaction();

                string updateQuery = "UPDATE Jobs SET Status = 'PAID' " +
                                     "WHERE JobID = @JobID AND CustomerID = @CustomerID AND Status = 'COMPLETED'";

                SqlCommand updateCmd = new SqlCommand(updateQuery, con, transaction);
                updateCmd.Parameters.AddWithValue("@JobID", jobId);
                updateCmd.Parameters.AddWithValue("@CustomerID", customerId);
                int rows = updateCmd.ExecuteNonQuery();

                if (rows == 0)
                {
                    transaction.Rollback();
                    return 0;
                }

                string insertQuery = "INSERT INTO Payments (JobID, Amount, PaymentMethod, TransactionReference) " +
                                     "SELECT JobID, TotalAmount, @Method, @Reference FROM Jobs WHERE JobID = @JobID; " +
                                     "SELECT SCOPE_IDENTITY();";

                SqlCommand insertCmd = new SqlCommand(insertQuery, con, transaction);
                insertCmd.Parameters.AddWithValue("@JobID", jobId);
                insertCmd.Parameters.AddWithValue("@Method", method);
                insertCmd.Parameters.AddWithValue("@Reference", reference);
                int receipt = Convert.ToInt32(insertCmd.ExecuteScalar());

                string logQuery = "INSERT INTO JobStatusLog (JobID, ChangedBy, Status, Note) " +
                                  "VALUES (@JobID, @CustomerID, 'PAID', N'Paid by customer: ' + @Method)";

                SqlCommand logCmd = new SqlCommand(logQuery, con, transaction);
                logCmd.Parameters.AddWithValue("@JobID", jobId);
                logCmd.Parameters.AddWithValue("@CustomerID", customerId);
                logCmd.Parameters.AddWithValue("@Method", method);
                logCmd.ExecuteNonQuery();

                transaction.Commit();
                return receipt;
            }
        }
    }
}
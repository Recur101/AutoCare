using System;
using System.Data;
using System.Data.SqlClient;

namespace AutoCare.Data
{
    public class MechanicData : Database
    {
        private int mechanicId;

        public MechanicData(int mechanicId)
        {
            this.mechanicId = mechanicId;
        }

        public void LoadJobs(DataTable table)
        {
            string query = "SELECT JobID, CustomerName AS Customer, RegistrationNumber AS Registration, " +
                           "Make + ' ' + Model AS Vehicle, ServiceName AS Service, Status, " +
                           "AssignedAt AS Assigned, CompletedAt AS Finished, ServicePrice, TotalAmount AS Total " +
                           "FROM vw_AutoCareJobReport WHERE MechanicID = @MechanicID AND Status != 'CANCELLED'";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MechanicID", mechanicId);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                table.Clear();
                adapter.Fill(table);
            }
        }

        public void LoadParts(DataTable table)
        {
            string query = "SELECT PartID, PartName AS Part, UnitPrice AS Price, Stock FROM Parts";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                table.Clear();
                adapter.Fill(table);
            }
        }

        public void LoadJobParts(DataTable table)
        {
            string query = "SELECT JobParts.JobID, PartName AS Part, Quantity, JobParts.UnitPrice " +
                           "FROM JobParts " +
                           "JOIN Parts ON Parts.PartID = JobParts.PartID " +
                           "JOIN Jobs ON Jobs.JobID = JobParts.JobID " +
                           "WHERE MechanicID = @MechanicID";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MechanicID", mechanicId);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                table.Clear();
                adapter.Fill(table);
            }
        }

        public string GetProblem(int jobId)
        {
            string query = "SELECT ProblemDescription FROM Jobs WHERE JobID = @JobID AND MechanicID = @MechanicID";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@JobID", jobId);
                cmd.Parameters.AddWithValue("@MechanicID", mechanicId);

                object problem = cmd.ExecuteScalar();

                if (problem == null)
                {
                    return "";
                }

                return problem.ToString();
            }
        }

        public bool StartJob(int jobId)
        {
            string query = "SET XACT_ABORT ON; BEGIN TRANSACTION; " +
                           "UPDATE Jobs SET Status = 'IN_PROGRESS' " +
                           "WHERE JobID = @JobID AND MechanicID = @MechanicID AND Status = 'ASSIGNED'; " +
                           "IF @@ROWCOUNT > 0 " +
                           "INSERT INTO JobStatusLog (JobID, ChangedBy, Status, Note) " +
                           "VALUES (@JobID, @MechanicID, 'IN_PROGRESS', N'Started by mechanic'); " +
                           "COMMIT TRANSACTION;";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@JobID", jobId);
                cmd.Parameters.AddWithValue("@MechanicID", mechanicId);

                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }

        public bool CompleteJob(int jobId)
        {
            string query = "SET XACT_ABORT ON; BEGIN TRANSACTION; " +
                           "UPDATE Jobs SET Status = 'COMPLETED', FinishedAt = GETDATE() " +
                           "WHERE JobID = @JobID AND MechanicID = @MechanicID AND Status = 'IN_PROGRESS'; " +
                           "IF @@ROWCOUNT > 0 " +
                           "INSERT INTO JobStatusLog (JobID, ChangedBy, Status, Note) " +
                           "VALUES (@JobID, @MechanicID, 'COMPLETED', N'Completed by mechanic'); " +
                           "COMMIT TRANSACTION;";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@JobID", jobId);
                cmd.Parameters.AddWithValue("@MechanicID", mechanicId);

                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }

        public bool AddPart(int jobId, int partId, int quantity)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();

                SqlTransaction transaction = con.BeginTransaction();

                string checkQuery = "SELECT COUNT(*) FROM Jobs " +
                                    "WHERE JobID = @JobID AND MechanicID = @MechanicID AND Status = 'IN_PROGRESS'";

                SqlCommand checkCmd = new SqlCommand(checkQuery, con, transaction);
                checkCmd.Parameters.AddWithValue("@JobID", jobId);
                checkCmd.Parameters.AddWithValue("@MechanicID", mechanicId);
                int jobCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (jobCount == 0)
                {
                    transaction.Rollback();
                    return false;
                }

                string stockQuery = "UPDATE Parts SET Stock = Stock - @Quantity " +
                                    "WHERE PartID = @PartID AND Stock >= @Quantity";

                SqlCommand stockCmd = new SqlCommand(stockQuery, con, transaction);
                stockCmd.Parameters.AddWithValue("@Quantity", quantity);
                stockCmd.Parameters.AddWithValue("@PartID", partId);
                int stockRows = stockCmd.ExecuteNonQuery();

                if (stockRows == 0)
                {
                    transaction.Rollback();
                    return false;
                }

                string updateQuery = "UPDATE JobParts SET Quantity = Quantity + @Quantity " +
                                     "WHERE JobID = @JobID AND PartID = @PartID";

                SqlCommand updateCmd = new SqlCommand(updateQuery, con, transaction);
                updateCmd.Parameters.AddWithValue("@Quantity", quantity);
                updateCmd.Parameters.AddWithValue("@JobID", jobId);
                updateCmd.Parameters.AddWithValue("@PartID", partId);
                int updatedRows = updateCmd.ExecuteNonQuery();

                if (updatedRows == 0)
                {
                    string insertQuery = "INSERT INTO JobParts (JobID, PartID, Quantity, UnitPrice) " +
                                         "SELECT @JobID, PartID, @Quantity, UnitPrice FROM Parts WHERE PartID = @PartID";

                    SqlCommand insertCmd = new SqlCommand(insertQuery, con, transaction);
                    insertCmd.Parameters.AddWithValue("@JobID", jobId);
                    insertCmd.Parameters.AddWithValue("@Quantity", quantity);
                    insertCmd.Parameters.AddWithValue("@PartID", partId);
                    insertCmd.ExecuteNonQuery();
                }

                string totalQuery = "UPDATE Jobs SET TotalAmount = ServicePrice + " +
                                    "(SELECT SUM(Quantity * UnitPrice) FROM JobParts WHERE JobParts.JobID = Jobs.JobID) " +
                                    "WHERE JobID = @JobID";

                SqlCommand totalCmd = new SqlCommand(totalQuery, con, transaction);
                totalCmd.Parameters.AddWithValue("@JobID", jobId);
                totalCmd.ExecuteNonQuery();

                string logQuery = "INSERT INTO StockMovements (PartID, ChangedBy, QuantityChange, Reason) " +
                                  "VALUES (@PartID, @MechanicID, @Change, @Reason)";

                SqlCommand logCmd = new SqlCommand(logQuery, con, transaction);
                logCmd.Parameters.AddWithValue("@PartID", partId);
                logCmd.Parameters.AddWithValue("@MechanicID", mechanicId);
                logCmd.Parameters.AddWithValue("@Change", -quantity);
                logCmd.Parameters.AddWithValue("@Reason", "Used on job #" + jobId);
                logCmd.ExecuteNonQuery();

                transaction.Commit();
                return true;
            }
        }

        public void UpdateAvailability(string availability)
        {
            string query = "UPDATE Users SET Availability = @Availability WHERE UserID = @MechanicID AND Role = 'MECHANIC'";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Availability", availability);
                cmd.Parameters.AddWithValue("@MechanicID", mechanicId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
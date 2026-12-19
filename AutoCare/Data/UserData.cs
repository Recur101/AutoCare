using System;
using System.Data;
using System.Data.SqlClient;
using AutoCare.Models;

namespace AutoCare.Data
{
    public class UserData : Database
    {
        // Returns null if email/password is wrong.
        // Sets isInactive = true if credentials match a deactivated account.
        public User Login(string email, string password, out bool isInactive)
        {
            isInactive = false;

            const string query = @"
                SELECT UserID, FullName, Email, Phone, Address, PasswordHash,
                       Role, Specialization, Experience, Availability, IsActive
                FROM dbo.Users
                WHERE Email = @Email";

            DataTable table = new DataTable();

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(table);
                    }
                }
            }

            if (table.Rows.Count == 0)
            {
                return null;
            }

            DataRow row = table.Rows[0];
            string hash = row["PasswordHash"].ToString();

            if (!BCrypt.Net.BCrypt.Verify(password, hash))
            {
                return null;
            }

            bool active = Convert.ToBoolean(row["IsActive"]);
            if (!active)
            {
                isInactive = true;
                return null;
            }

            string role = row["Role"].ToString();
            User user;

            if (role == "ADMIN")
            {
                user = new Admin();
            }
            else if (role == "MECHANIC")
            {
                Mechanic mechanic = new Mechanic();
                mechanic.Specialization = row["Specialization"] == DBNull.Value ? "" : row["Specialization"].ToString();
                mechanic.Experience = row["Experience"] == DBNull.Value ? "" : row["Experience"].ToString();
                mechanic.Availability = row["Availability"] == DBNull.Value ? "AVAILABLE" : row["Availability"].ToString();
                user = mechanic;
            }
            else
            {
                user = new Customer();
            }

            user.UserId = Convert.ToInt32(row["UserID"]);
            user.FullName = row["FullName"].ToString();
            user.Email = row["Email"].ToString();
            user.Phone = row["Phone"].ToString();
            user.Address = row["Address"].ToString();
            user.IsActive = active;

            return user;
        }

        public bool EmailExists(string email, int ignoreUserId = -1)
        {
            const string query = "SELECT COUNT(*) FROM dbo.Users WHERE Email = @Email AND UserID <> @IgnoreId";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@IgnoreId", ignoreUserId);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        public void RegisterCustomer(string name, string email, string phone, string address, string password)
        {
            string hash = BCrypt.Net.BCrypt.HashPassword(password);
            string query = "INSERT INTO Users (FullName, Email, Phone, Address, PasswordHash, Role) " +
                           "VALUES (@Name, @Email, @Phone, @Address, @Hash, 'CUSTOMER')";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Phone", phone);
                cmd.Parameters.AddWithValue("@Address", address);
                cmd.Parameters.AddWithValue("@Hash", hash);
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateProfile(int userId, string name, string phone, string address)
        {
            string query = "UPDATE Users SET FullName = @Name, Phone = @Phone, Address = @Address " +
                           "WHERE UserID = @UserID";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Phone", phone);
                cmd.Parameters.AddWithValue("@Address", address);
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateProfile(int userId, string name, string phone)
        {
            const string query = @"
                UPDATE dbo.Users
                SET FullName = @Name, Phone = @Phone
                WHERE UserID = @UserID";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool CheckPassword(int userId, string password)
        {
            const string query = "SELECT PasswordHash FROM dbo.Users WHERE UserID = @UserID";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    object result = cmd.ExecuteScalar();
                    if (result == null || result == DBNull.Value)
                    {
                        return false;
                    }

                    return BCrypt.Net.BCrypt.Verify(password, result.ToString());
                }
            }
        }

        public void ChangePassword(int userId, string newPassword)
        {
            string hash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            const string query = "UPDATE dbo.Users SET PasswordHash = @Hash WHERE UserID = @UserID";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Hash", hash);
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}

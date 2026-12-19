using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using AutoCare.Data;
using AutoCare.Helpers;

namespace AutoCare.Forms
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();

            pnlCard.Location = new Point(
                (ClientSize.Width - pnlCard.Width) / 2,
                (ClientSize.Height - pnlCard.Height) / 2);

            ThemeHelper.Apply(this);
            AcceptButton = btnRegister;
            txtPassword.UseSystemPasswordChar = true;
            txtConfirm.UseSystemPasswordChar = true;
            lblError.Text = "";
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string address = txtAddress.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirm.Text;

            if (Validator.IsEmpty(name))
            {
                ShowError("Enter your full name.", txtName);
                return;
            }

            if (!Validator.IsValidName(name))
            {
                ShowError("Name must be at least 3 letters. Digits and symbols are not allowed.", txtName);
                return;
            }

            if (Validator.IsEmpty(email))
            {
                ShowError("Enter your email.", txtEmail);
                return;
            }

            if (!Validator.IsValidEmail(email))
            {
                ShowError("Enter a valid email address, for example name@mail.com.", txtEmail);
                return;
            }

            if (Validator.IsEmpty(phone))
            {
                ShowError("Enter your phone number.", txtPhone);
                return;
            }

            if (!Validator.IsValidPhone(phone))
            {
                ShowError("Phone must be 11 digits and start with 01.", txtPhone);
                return;
            }

            if (Validator.IsEmpty(address))
            {
                ShowError("Enter your address.", txtAddress);
                return;
            }

            if (!Validator.IsStrongPassword(password))
            {
                ShowError("Password needs at least 8 characters, with a letter and a digit.", txtPassword);
                return;
            }

            if (password != confirm)
            {
                ShowError("Passwords do not match.", txtConfirm);
                return;
            }

            try
            {
                UserData userData = new UserData();

                if (userData.EmailExists(email))
                {
                    ShowError("This email is already registered.", txtEmail);
                    return;
                }

                userData.RegisterCustomer(name, email, phone, address, password);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    ShowError("This email is already registered.", txtEmail);
                }
                else
                {
                    ShowError("Database error: " + ex.Message, txtEmail);
                }

                return;
            }
            catch (Exception ex)
            {
                ShowError("Database error: " + ex.Message, txtEmail);
                return;
            }

            lblError.Text = "";

            MessageBox.Show(
                "Account created. You can log in now.",
                "AutoCare",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            Close();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            bool hide = !chkShowPassword.Checked;
            txtPassword.UseSystemPasswordChar = hide;
            txtConfirm.UseSystemPasswordChar = hide;
        }

        private void lnkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Close();
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void ShowError(string message, Control field)
        {
            lblError.Text = message;
            field.Focus();
        }
    }
}
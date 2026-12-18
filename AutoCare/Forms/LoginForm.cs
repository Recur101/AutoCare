using System;
using System.Drawing;
using System.Windows.Forms;
using AutoCare.Data;
using AutoCare.Helpers;
using AutoCare.Models;

namespace AutoCare.Forms
{
    public partial class LoginForm : Form
    {
        private readonly UserData userData = new UserData();

        public LoginForm()
        {
            InitializeComponent();

            pnlCard.Location = new Point(
                (ClientSize.Width - pnlCard.Width) / 2,
                (ClientSize.Height - pnlCard.Height) / 2);

            ThemeHelper.Apply(this);
            AcceptButton = btnLogin;
            txtPassword.UseSystemPasswordChar = true;
            lblError.Text = "";
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (email.Length == 0)
            {
                ShowError("Enter your email.", txtEmail);
                return;
            }

            if (password.Length == 0)
            {
                ShowError("Enter your password.", txtPassword);
                return;
            }

            try
            {
                bool isInactive;
                User user = userData.Login(email, password, out isInactive);

                if (isInactive)
                {
                    ShowError("This account is deactivated. Contact the administrator.", txtEmail);
                    return;
                }

                if (user == null)
                {
                    ShowError("Invalid email or password.", txtPassword);
                    return;
                }

                Form next = user.CreateDashboard();
                lblError.Text = "";
                Hide();
                next.FormClosed += NextForm_FormClosed;
                next.Show();
            }
            catch (Exception ex)
            {
                ShowError("Database error: " + ex.Message, txtEmail);
            }
        }

        private void NextForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            txtEmail.Clear();
            txtPassword.Clear();
            chkShowPassword.Checked = false;
            lblError.Text = "";
            Show();
            txtEmail.Focus();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Hide();
            RegisterForm register = new RegisterForm();
            register.ShowDialog();
            Show();
        }

        private void ShowError(string message, Control field)
        {
            lblError.Text = message;
            field.Focus();
        }
    }
}

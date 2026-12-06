using System;
using System.Drawing;
using System.Windows.Forms;
using AutoCare.Helpers;

namespace AutoCare.Forms
{
    public partial class LoginForm : Form
    {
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

            Form next = GetTemporaryForm(email);

            if (next == null)
            {
                ShowError("For now, use admin, mechanic or customer as the email.", txtEmail);
                return;
            }

            lblError.Text = "";
            Hide();
            next.FormClosed += NextForm_FormClosed;
            next.Show();
        }

        private Form GetTemporaryForm(string email)
        {
            switch (email.ToLower())
            {
                case "admin":
                    return new AdminForm();
                case "mechanic":
                    return new MechanicForm();
                case "customer":
                    return new CustomerForm();
                default:
                    return null;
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
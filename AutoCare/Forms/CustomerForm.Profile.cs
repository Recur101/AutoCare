using System;
using System.Windows.Forms;
using AutoCare.Helpers;

namespace AutoCare.Forms
{
    public partial class CustomerForm
    {
        private string profileName = "Karim Uddin";
        private string profileEmail = "karim@mail.com";
        private string profilePhone = "01712345678";
        private string profileAddress = "House 12, Road 5, Dhanmondi, Dhaka";
        private string profilePassword = "karim1234";

        private void InitializeProfilePage()
        {
            txtProfEmail.ReadOnly = true;
            txtProfEmail.TabStop = false;
            lblProfRoleValue.Text = "Customer";

            txtCurrentPw.UseSystemPasswordChar = true;
            txtNewPw.UseSystemPasswordChar = true;
            txtConfirmPw.UseSystemPasswordChar = true;

            LoadProfileFields();
            ApplyUserHeader();

            txtProfPhone.KeyPress += txtProfPhone_KeyPress;
            btnSaveProfile.Click += btnSaveProfile_Click;
            btnResetProfile.Click += btnResetProfile_Click;
            btnUpdatePassword.Click += btnUpdatePassword_Click;
            chkShowPw.CheckedChanged += chkShowPw_CheckedChanged;
            pnlProfile.Resize += pnlProfile_Resize;
            pnlProfile.VisibleChanged += pnlProfile_VisibleChanged;

            LayoutProfilePage();
        }

        private void pnlProfile_Resize(object sender, EventArgs e)
        {
            LayoutProfilePage();
        }

        private void pnlProfile_VisibleChanged(object sender, EventArgs e)
        {
            if (pnlProfile.Visible)
            {
                LayoutProfilePage();
            }
        }

        private void LayoutProfilePage()
        {
            LayoutCards(pnlProfile, pnlAccountCard, pnlPasswordCard, 20, 390);
        }

        private void LoadProfileFields()
        {
            txtProfName.Text = profileName;
            txtProfEmail.Text = profileEmail;
            txtProfPhone.Text = profilePhone;
            txtProfAddress.Text = profileAddress;
            lblProfileMessage.Text = "";
        }

        private void ApplyUserHeader()
        {
            lblUserName.Text = profileName;
            lblUserEmail.Text = profileEmail;
            lblStatus.Text = "User: " + profileName + "  |  Role: Customer  |  Database: AutoCareDB";
        }

        private void txtProfPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnSaveProfile_Click(object sender, EventArgs e)
        {
            string name = txtProfName.Text.Trim();
            string phone = txtProfPhone.Text.Trim();
            string address = txtProfAddress.Text.Trim();

            if (Validator.IsEmpty(name))
            {
                txtProfName.Focus();
                ShowMessage(lblProfileMessage, "Enter your full name.", true);
                return;
            }

            if (!Validator.IsValidName(name))
            {
                txtProfName.Focus();
                ShowMessage(lblProfileMessage, "Name must be at least 3 letters. Digits and symbols are not allowed.", true);
                return;
            }

            if (Validator.IsEmpty(phone))
            {
                txtProfPhone.Focus();
                ShowMessage(lblProfileMessage, "Enter your phone number.", true);
                return;
            }

            if (!Validator.IsValidPhone(phone))
            {
                txtProfPhone.Focus();
                ShowMessage(lblProfileMessage, "Phone must be 11 digits and start with 01.", true);
                return;
            }

            if (address.Length < 5)
            {
                txtProfAddress.Focus();
                ShowMessage(lblProfileMessage, "Enter your address (at least 5 characters).", true);
                return;
            }

            profileName = name;
            profilePhone = phone;
            profileAddress = address;

            txtProfName.Text = profileName;
            txtProfPhone.Text = profilePhone;
            txtProfAddress.Text = profileAddress;

            ApplyUserHeader();
            ShowMessage(lblProfileMessage, "Profile updated.", false);
        }

        private void btnResetProfile_Click(object sender, EventArgs e)
        {
            LoadProfileFields();
        }

        private void chkShowPw_CheckedChanged(object sender, EventArgs e)
        {
            bool hide = !chkShowPw.Checked;
            txtCurrentPw.UseSystemPasswordChar = hide;
            txtNewPw.UseSystemPasswordChar = hide;
            txtConfirmPw.UseSystemPasswordChar = hide;
        }

        private void btnUpdatePassword_Click(object sender, EventArgs e)
        {
            string current = txtCurrentPw.Text;
            string newPassword = txtNewPw.Text;
            string confirm = txtConfirmPw.Text;

            if (current.Length == 0)
            {
                txtCurrentPw.Focus();
                ShowMessage(lblPasswordMessage, "Enter your current password.", true);
                return;
            }

            if (current != profilePassword)
            {
                txtCurrentPw.Focus();
                ShowMessage(lblPasswordMessage, "The current password is incorrect.", true);
                return;
            }

            if (!Validator.IsStrongPassword(newPassword))
            {
                txtNewPw.Focus();
                ShowMessage(lblPasswordMessage, "New password needs at least 8 characters, with a letter and a digit.", true);
                return;
            }

            if (newPassword == current)
            {
                txtNewPw.Focus();
                ShowMessage(lblPasswordMessage, "The new password must be different from the current one.", true);
                return;
            }

            if (newPassword != confirm)
            {
                txtConfirmPw.Focus();
                ShowMessage(lblPasswordMessage, "The new passwords do not match.", true);
                return;
            }

            profilePassword = newPassword;
            txtCurrentPw.Clear();
            txtNewPw.Clear();
            txtConfirmPw.Clear();
            chkShowPw.Checked = false;
            ShowMessage(lblPasswordMessage, "Password updated.", false);
        }
    }
}
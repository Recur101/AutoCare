using System;
using System.Windows.Forms;
using AutoCare.Helpers;

namespace AutoCare.Forms
{
    public partial class AdminForm
    {
        private void InitializeAccountPage()
        {
            txtProfEmail.ReadOnly = true;
            txtProfEmail.TabStop = false;
            lblProfRoleValue.Text = "Administrator";

            txtCurrentPw.UseSystemPasswordChar = true;
            txtNewPw.UseSystemPasswordChar = true;
            txtConfirmPw.UseSystemPasswordChar = true;

            LoadProfileFields();

            txtProfPhone.KeyPress += DigitsKeyPress;
            btnSaveProfile.Click += btnSaveProfile_Click;
            btnResetProfile.Click += btnResetProfile_Click;
            btnUpdatePassword.Click += btnUpdatePassword_Click;
            chkShowPw.CheckedChanged += chkShowPw_CheckedChanged;
            pnlAccount.Resize += pnlAccount_Resize;
            pnlAccount.VisibleChanged += pnlAccount_VisibleChanged;

            LayoutAccountPage();
        }

        private void pnlAccount_Resize(object sender, EventArgs e)
        {
            LayoutAccountPage();
        }

        private void pnlAccount_VisibleChanged(object sender, EventArgs e)
        {
            if (pnlAccount.Visible)
            {
                LayoutAccountPage();
            }
        }

        private void LayoutAccountPage()
        {
            int width = pnlAccount.ClientSize.Width;
            int height = pnlAccount.ClientSize.Height;

            if (width < 600 || height < 300)
            {
                return;
            }

            int margin = 24;
            int gap = 16;
            int rightWidth = 336;
            int leftWidth = width - margin * 2 - rightWidth - gap;

            pnlAccountCard.SetBounds(margin, 20, leftWidth, 300);
            pnlPasswordCard.SetBounds(margin + leftWidth + gap, 20, rightWidth, 390);

            int saveTop = pnlAccountCard.Height - 20 - btnSaveProfile.Height;
            btnSaveProfile.Top = saveTop;
            btnResetProfile.Top = saveTop;
            lblProfileMessage.Top = saveTop - 6 - lblProfileMessage.Height;

            int passwordTop = pnlPasswordCard.Height - 20 - btnUpdatePassword.Height;
            btnUpdatePassword.Top = passwordTop;
            lblPasswordMessage.Top = passwordTop - 6 - lblPasswordMessage.Height;
        }

        private void LoadProfileFields()
        {
            txtProfName.Text = adminName;
            txtProfEmail.Text = adminEmail;
            txtProfPhone.Text = adminPhone;
            lblProfileMessage.Text = "";
        }

        private void btnSaveProfile_Click(object sender, EventArgs e)
        {
            string name = txtProfName.Text.Trim();
            string phone = txtProfPhone.Text.Trim();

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

            try
            {
                userData.UpdateProfile(adminId, name, phone);
            }
            catch (Exception ex)
            {
                ShowMessage(lblProfileMessage, "Database error: " + ex.Message, true);
                return;
            }

            adminName = name;
            adminPhone = phone;

            txtProfName.Text = adminName;
            txtProfPhone.Text = adminPhone;

            ApplyUserHeader();
            ShowMessage(lblProfileMessage, "Account updated.", false);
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

            bool matches;
            try
            {
                matches = userData.CheckPassword(adminId, current);
            }
            catch (Exception ex)
            {
                ShowMessage(lblPasswordMessage, "Database error: " + ex.Message, true);
                return;
            }

            if (!matches)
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

            try
            {
                userData.ChangePassword(adminId, newPassword);
            }
            catch (Exception ex)
            {
                ShowMessage(lblPasswordMessage, "Database error: " + ex.Message, true);
                return;
            }
            txtCurrentPw.Clear();
            txtNewPw.Clear();
            txtConfirmPw.Clear();
            chkShowPw.Checked = false;
            ShowMessage(lblPasswordMessage, "Password updated.", false);
        }
    }
}
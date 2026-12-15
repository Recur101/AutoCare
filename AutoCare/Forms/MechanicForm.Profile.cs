using System;
using System.Windows.Forms;
using AutoCare.Helpers;

namespace AutoCare.Forms
{
    public partial class MechanicForm
    {
        private string profileName = "Rahim Khan";
        private string profileEmail = "rahim@autocare.com";
        private string profilePhone = "01811223344";
        private string profileAddress = "Mirpur 10, Dhaka";
        private string profileSpecialization = "Engine and Brakes";
        private string profileExperience = "6 years";
        private string profilePassword = "rahim1234";
        private string profileAvailability = "AVAILABLE";
        private string[] availabilityNames = new string[] { "AVAILABLE", "BUSY", "ON_LEAVE" };

        private void InitializeProfilePage()
        {
            txtProfEmail.ReadOnly = true;
            txtProfEmail.TabStop = false;
            txtProfSpec.ReadOnly = true;
            txtProfSpec.TabStop = false;
            txtProfExp.ReadOnly = true;
            txtProfExp.TabStop = false;
            lblProfRoleValue.Text = "Mechanic";

            txtCurrentPw.UseSystemPasswordChar = true;
            txtNewPw.UseSystemPasswordChar = true;
            txtConfirmPw.UseSystemPasswordChar = true;

            string[] labels = new string[availabilityNames.Length];

            for (int i = 0; i < availabilityNames.Length; i++)
            {
                labels[i] = availabilityNames[i].Replace("_", " ");
            }

            cmbAvailability.DataSource = labels;

            LoadProfileFields();
            ApplyUserHeader();
            RefreshSlotInfo();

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
                RefreshSlotInfo();
            }
        }

        private void LayoutProfilePage()
        {
            int width = pnlProfile.ClientSize.Width;
            int height = pnlProfile.ClientSize.Height;

            if (width < 600 || height < 300)
            {
                return;
            }

            int margin = 24;
            int gap = 16;
            int rightWidth = 336;
            int leftWidth = width - margin * 2 - rightWidth - gap;

            pnlAccountCard.SetBounds(margin, 20, leftWidth, 500);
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
            txtProfName.Text = profileName;
            txtProfEmail.Text = profileEmail;
            txtProfPhone.Text = profilePhone;
            txtProfAddress.Text = profileAddress;
            txtProfSpec.Text = profileSpecialization;
            txtProfExp.Text = profileExperience;
            cmbAvailability.SelectedIndex = Array.IndexOf(availabilityNames, profileAvailability);
            lblProfileMessage.Text = "";
        }

        private void ApplyUserHeader()
        {
            lblUserName.Text = profileName;
            lblUserEmail.Text = profileEmail;
            lblStatus.Text = "User: " + profileName + "  |  Role: Mechanic  |  Database: AutoCareDB";
        }

        private void RefreshSlotInfo()
        {
            lblSlotInfo.Text = "Active jobs: " + ActiveJobCount() + " of " + MaxActiveJobs;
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

            if (cmbAvailability.SelectedIndex < 0)
            {
                cmbAvailability.Focus();
                ShowMessage(lblProfileMessage, "Select your availability.", true);
                return;
            }

            string availability = availabilityNames[cmbAvailability.SelectedIndex];
            int active = ActiveJobCount();

            if (availability == "ON_LEAVE" && active > 0)
            {
                cmbAvailability.Focus();
                ShowMessage(lblProfileMessage, "You have " + active + " active job(s). Finish them before going on leave.", true);
                return;
            }

            profileName = name;
            profilePhone = phone;
            profileAddress = address;
            profileAvailability = availability;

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
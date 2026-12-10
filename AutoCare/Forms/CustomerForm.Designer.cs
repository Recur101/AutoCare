namespace AutoCare.Forms
{
    partial class CustomerForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerForm));
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlBrandLine = new System.Windows.Forms.Panel();
            this.lblWorkspace = new System.Windows.Forms.Label();
            this.picBrand = new System.Windows.Forms.PictureBox();
            this.pnlUser = new System.Windows.Forms.Panel();
            this.lblUserEmail = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.pnlUserLine = new System.Windows.Forms.Panel();
            this.pnlSidebarLine = new System.Windows.Forms.Panel();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlProfile = new System.Windows.Forms.Panel();
            this.pnlHistory = new System.Windows.Forms.Panel();
            this.pnlTrack = new System.Windows.Forms.Panel();
            this.pnlRequest = new System.Windows.Forms.Panel();
            this.pnlVehicles = new System.Windows.Forms.Panel();
            this.pnlOverview = new System.Windows.Forms.Panel();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblPageSubtitle = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.pnlTopLine = new System.Windows.Forms.Panel();
            this.cardPaid = new AutoCare.Helpers.StatCard();
            this.cardDue = new AutoCare.Helpers.StatCard();
            this.cardCompleted = new AutoCare.Helpers.StatCard();
            this.cardActive = new AutoCare.Helpers.StatCard();
            this.cardPending = new AutoCare.Helpers.StatCard();
            this.cardVehicles = new AutoCare.Helpers.StatCard();
            this.btnChangePassword = new AutoCare.Helpers.FlatButton();
            this.btnMenuProfile = new AutoCare.Helpers.NavButton();
            this.btnMenuHistory = new AutoCare.Helpers.NavButton();
            this.btnMenuTrack = new AutoCare.Helpers.NavButton();
            this.btnMenuRequest = new AutoCare.Helpers.NavButton();
            this.btnMenuVehicles = new AutoCare.Helpers.NavButton();
            this.btnMenuOverview = new AutoCare.Helpers.NavButton();
            this.btnSignOut = new AutoCare.Helpers.FlatButton();
            this.pnlQuick = new AutoCare.Helpers.CardPanel();
            this.lblRecentTitle = new System.Windows.Forms.Label();
            this.flowJobs = new System.Windows.Forms.FlowLayoutPanel();
            this.lblQuick = new System.Windows.Forms.Label();
            this.btnQuickAddVehicle = new AutoCare.Helpers.FlatButton();
            this.btnQuickRequest = new AutoCare.Helpers.FlatButton();
            this.btnQuickTrack = new AutoCare.Helpers.FlatButton();
            this.pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBrand)).BeginInit();
            this.pnlUser.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlOverview.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.pnlQuick.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.Controls.Add(this.btnMenuProfile);
            this.pnlSidebar.Controls.Add(this.btnMenuHistory);
            this.pnlSidebar.Controls.Add(this.btnMenuTrack);
            this.pnlSidebar.Controls.Add(this.btnMenuRequest);
            this.pnlSidebar.Controls.Add(this.btnMenuVehicles);
            this.pnlSidebar.Controls.Add(this.btnMenuOverview);
            this.pnlSidebar.Controls.Add(this.pnlBrandLine);
            this.pnlSidebar.Controls.Add(this.lblWorkspace);
            this.pnlSidebar.Controls.Add(this.picBrand);
            this.pnlSidebar.Controls.Add(this.pnlUser);
            this.pnlSidebar.Controls.Add(this.pnlSidebarLine);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(220, 633);
            this.pnlSidebar.TabIndex = 0;
            // 
            // pnlBrandLine
            // 
            this.pnlBrandLine.Location = new System.Drawing.Point(0, 84);
            this.pnlBrandLine.Name = "pnlBrandLine";
            this.pnlBrandLine.Size = new System.Drawing.Size(219, 1);
            this.pnlBrandLine.TabIndex = 4;
            this.pnlBrandLine.Tag = "line";
            // 
            // lblWorkspace
            // 
            this.lblWorkspace.AutoSize = true;
            this.lblWorkspace.Font = new System.Drawing.Font("Segoe UI", 7.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWorkspace.Location = new System.Drawing.Point(18, 60);
            this.lblWorkspace.Name = "lblWorkspace";
            this.lblWorkspace.Size = new System.Drawing.Size(145, 15);
            this.lblWorkspace.TabIndex = 3;
            this.lblWorkspace.Tag = "muted";
            this.lblWorkspace.Text = "CUSTOMER WORKSPACE";
            this.lblWorkspace.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // picBrand
            // 
            this.picBrand.Image = ((System.Drawing.Image)(resources.GetObject("picBrand.Image")));
            this.picBrand.Location = new System.Drawing.Point(16, 14);
            this.picBrand.Name = "picBrand";
            this.picBrand.Size = new System.Drawing.Size(188, 42);
            this.picBrand.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBrand.TabIndex = 2;
            this.picBrand.TabStop = false;
            // 
            // pnlUser
            // 
            this.pnlUser.Controls.Add(this.btnSignOut);
            this.pnlUser.Controls.Add(this.lblUserEmail);
            this.pnlUser.Controls.Add(this.lblUserName);
            this.pnlUser.Controls.Add(this.pnlUserLine);
            this.pnlUser.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlUser.Location = new System.Drawing.Point(0, 515);
            this.pnlUser.Name = "pnlUser";
            this.pnlUser.Size = new System.Drawing.Size(219, 118);
            this.pnlUser.TabIndex = 1;
            // 
            // lblUserEmail
            // 
            this.lblUserEmail.AutoSize = true;
            this.lblUserEmail.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserEmail.Location = new System.Drawing.Point(16, 36);
            this.lblUserEmail.Name = "lblUserEmail";
            this.lblUserEmail.Size = new System.Drawing.Size(39, 17);
            this.lblUserEmail.TabIndex = 2;
            this.lblUserEmail.Tag = "muted";
            this.lblUserEmail.Text = "email";
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserName.Location = new System.Drawing.Point(16, 14);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(77, 20);
            this.lblUserName.TabIndex = 1;
            this.lblUserName.Text = "Customer";
            // 
            // pnlUserLine
            // 
            this.pnlUserLine.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUserLine.Location = new System.Drawing.Point(0, 0);
            this.pnlUserLine.Name = "pnlUserLine";
            this.pnlUserLine.Size = new System.Drawing.Size(219, 1);
            this.pnlUserLine.TabIndex = 0;
            this.pnlUserLine.Tag = "line";
            // 
            // pnlSidebarLine
            // 
            this.pnlSidebarLine.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSidebarLine.Location = new System.Drawing.Point(219, 0);
            this.pnlSidebarLine.Name = "pnlSidebarLine";
            this.pnlSidebarLine.Size = new System.Drawing.Size(1, 633);
            this.pnlSidebarLine.TabIndex = 0;
            this.pnlSidebarLine.Tag = "line";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.pnlOverview);
            this.pnlMain.Controls.Add(this.pnlVehicles);
            this.pnlMain.Controls.Add(this.pnlRequest);
            this.pnlMain.Controls.Add(this.pnlTrack);
            this.pnlMain.Controls.Add(this.pnlHistory);
            this.pnlMain.Controls.Add(this.pnlProfile);
            this.pnlMain.Controls.Add(this.pnlStatus);
            this.pnlMain.Controls.Add(this.pnlTopBar);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(220, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(942, 633);
            this.pnlMain.TabIndex = 1;
            this.pnlMain.Tag = "bg";
            // 
            // pnlProfile
            // 
            this.pnlProfile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlProfile.Location = new System.Drawing.Point(0, 72);
            this.pnlProfile.Name = "pnlProfile";
            this.pnlProfile.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.pnlProfile.Size = new System.Drawing.Size(942, 535);
            this.pnlProfile.TabIndex = 4;
            this.pnlProfile.Tag = "bg";
            // 
            // pnlHistory
            // 
            this.pnlHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHistory.Location = new System.Drawing.Point(0, 72);
            this.pnlHistory.Name = "pnlHistory";
            this.pnlHistory.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.pnlHistory.Size = new System.Drawing.Size(942, 535);
            this.pnlHistory.TabIndex = 4;
            this.pnlHistory.Tag = "bg";
            // 
            // pnlTrack
            // 
            this.pnlTrack.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTrack.Location = new System.Drawing.Point(0, 72);
            this.pnlTrack.Name = "pnlTrack";
            this.pnlTrack.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.pnlTrack.Size = new System.Drawing.Size(942, 535);
            this.pnlTrack.TabIndex = 5;
            this.pnlTrack.Tag = "bg";
            // 
            // pnlRequest
            // 
            this.pnlRequest.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRequest.Location = new System.Drawing.Point(0, 72);
            this.pnlRequest.Name = "pnlRequest";
            this.pnlRequest.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.pnlRequest.Size = new System.Drawing.Size(942, 535);
            this.pnlRequest.TabIndex = 4;
            this.pnlRequest.Tag = "bg";
            // 
            // pnlVehicles
            // 
            this.pnlVehicles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlVehicles.Location = new System.Drawing.Point(0, 72);
            this.pnlVehicles.Name = "pnlVehicles";
            this.pnlVehicles.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.pnlVehicles.Size = new System.Drawing.Size(942, 535);
            this.pnlVehicles.TabIndex = 3;
            this.pnlVehicles.Tag = "bg";
            // 
            // pnlOverview
            // 
            this.pnlOverview.Controls.Add(this.flowJobs);
            this.pnlOverview.Controls.Add(this.lblRecentTitle);
            this.pnlOverview.Controls.Add(this.pnlQuick);
            this.pnlOverview.Controls.Add(this.cardPaid);
            this.pnlOverview.Controls.Add(this.cardDue);
            this.pnlOverview.Controls.Add(this.cardCompleted);
            this.pnlOverview.Controls.Add(this.cardActive);
            this.pnlOverview.Controls.Add(this.cardPending);
            this.pnlOverview.Controls.Add(this.cardVehicles);
            this.pnlOverview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOverview.Location = new System.Drawing.Point(0, 72);
            this.pnlOverview.Name = "pnlOverview";
            this.pnlOverview.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.pnlOverview.Size = new System.Drawing.Size(942, 535);
            this.pnlOverview.TabIndex = 2;
            this.pnlOverview.Tag = "bg";
            // 
            // pnlStatus
            // 
            this.pnlStatus.Controls.Add(this.lblStatus);
            this.pnlStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlStatus.Location = new System.Drawing.Point(0, 607);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Size = new System.Drawing.Size(942, 26);
            this.pnlStatus.TabIndex = 1;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(12, 5);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(42, 17);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Tag = "muted";
            this.lblStatus.Text = "status";
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.Controls.Add(this.btnChangePassword);
            this.pnlTopBar.Controls.Add(this.lblPageSubtitle);
            this.pnlTopBar.Controls.Add(this.lblPageTitle);
            this.pnlTopBar.Controls.Add(this.pnlTopLine);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(942, 72);
            this.pnlTopBar.TabIndex = 0;
            // 
            // lblPageSubtitle
            // 
            this.lblPageSubtitle.AutoSize = true;
            this.lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPageSubtitle.Location = new System.Drawing.Point(25, 44);
            this.lblPageSubtitle.Name = "lblPageSubtitle";
            this.lblPageSubtitle.Size = new System.Drawing.Size(58, 20);
            this.lblPageSubtitle.TabIndex = 2;
            this.lblPageSubtitle.Tag = "muted";
            this.lblPageSubtitle.Text = "subtitle";
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPageTitle.Location = new System.Drawing.Point(24, 12);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(262, 35);
            this.lblPageTitle.TabIndex = 1;
            this.lblPageTitle.Text = "Customer Dashboard";
            // 
            // pnlTopLine
            // 
            this.pnlTopLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTopLine.Location = new System.Drawing.Point(0, 71);
            this.pnlTopLine.Name = "pnlTopLine";
            this.pnlTopLine.Size = new System.Drawing.Size(942, 1);
            this.pnlTopLine.TabIndex = 0;
            this.pnlTopLine.Tag = "accentline";
            // 
            // cardPaid
            // 
            this.cardPaid.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.cardPaid.Caption = "";
            this.cardPaid.Location = new System.Drawing.Point(648, 128);
            this.cardPaid.Name = "cardPaid";
            this.cardPaid.Size = new System.Drawing.Size(288, 92);
            this.cardPaid.TabIndex = 10;
            this.cardPaid.Title = "TITLE";
            this.cardPaid.Value = "0";
            // 
            // cardDue
            // 
            this.cardDue.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.cardDue.Caption = "";
            this.cardDue.Location = new System.Drawing.Point(336, 128);
            this.cardDue.Name = "cardDue";
            this.cardDue.Size = new System.Drawing.Size(288, 92);
            this.cardDue.TabIndex = 9;
            this.cardDue.Title = "TITLE";
            this.cardDue.Value = "0";
            // 
            // cardCompleted
            // 
            this.cardCompleted.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.cardCompleted.Caption = "";
            this.cardCompleted.Location = new System.Drawing.Point(24, 128);
            this.cardCompleted.Name = "cardCompleted";
            this.cardCompleted.Size = new System.Drawing.Size(288, 92);
            this.cardCompleted.TabIndex = 8;
            this.cardCompleted.Title = "TITLE";
            this.cardCompleted.Value = "0";
            // 
            // cardActive
            // 
            this.cardActive.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.cardActive.Caption = "";
            this.cardActive.Location = new System.Drawing.Point(648, 20);
            this.cardActive.Name = "cardActive";
            this.cardActive.Size = new System.Drawing.Size(288, 92);
            this.cardActive.TabIndex = 7;
            this.cardActive.Title = "TITLE";
            this.cardActive.Value = "0";
            // 
            // cardPending
            // 
            this.cardPending.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.cardPending.Caption = "";
            this.cardPending.Location = new System.Drawing.Point(336, 20);
            this.cardPending.Name = "cardPending";
            this.cardPending.Size = new System.Drawing.Size(288, 92);
            this.cardPending.TabIndex = 6;
            this.cardPending.Title = "TITLE";
            this.cardPending.Value = "0";
            // 
            // cardVehicles
            // 
            this.cardVehicles.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.cardVehicles.Caption = "";
            this.cardVehicles.Location = new System.Drawing.Point(24, 20);
            this.cardVehicles.Name = "cardVehicles";
            this.cardVehicles.Size = new System.Drawing.Size(288, 92);
            this.cardVehicles.TabIndex = 5;
            this.cardVehicles.Title = "TITLE";
            this.cardVehicles.Value = "0";
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnChangePassword.Location = new System.Drawing.Point(796, 20);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(140, 32);
            this.btnChangePassword.TabIndex = 3;
            this.btnChangePassword.Tag = "muted";
            this.btnChangePassword.Text = "Change Password";
            this.btnChangePassword.UseVisualStyleBackColor = true;
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);
            // 
            // btnMenuProfile
            // 
            this.btnMenuProfile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuProfile.IsActive = false;
            this.btnMenuProfile.Location = new System.Drawing.Point(0, 320);
            this.btnMenuProfile.Name = "btnMenuProfile";
            this.btnMenuProfile.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnMenuProfile.Size = new System.Drawing.Size(219, 40);
            this.btnMenuProfile.TabIndex = 10;
            this.btnMenuProfile.Tag = "menu";
            this.btnMenuProfile.Text = "Profile";
            this.btnMenuProfile.UseVisualStyleBackColor = true;
            this.btnMenuProfile.Click += new System.EventHandler(this.btnMenuProfile_Click);
            // 
            // btnMenuHistory
            // 
            this.btnMenuHistory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuHistory.IsActive = false;
            this.btnMenuHistory.Location = new System.Drawing.Point(0, 276);
            this.btnMenuHistory.Name = "btnMenuHistory";
            this.btnMenuHistory.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnMenuHistory.Size = new System.Drawing.Size(219, 40);
            this.btnMenuHistory.TabIndex = 9;
            this.btnMenuHistory.Tag = "menu";
            this.btnMenuHistory.Text = "History and Payments";
            this.btnMenuHistory.UseVisualStyleBackColor = true;
            this.btnMenuHistory.Click += new System.EventHandler(this.btnMenuHistory_Click);
            // 
            // btnMenuTrack
            // 
            this.btnMenuTrack.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuTrack.IsActive = false;
            this.btnMenuTrack.Location = new System.Drawing.Point(0, 232);
            this.btnMenuTrack.Name = "btnMenuTrack";
            this.btnMenuTrack.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnMenuTrack.Size = new System.Drawing.Size(219, 40);
            this.btnMenuTrack.TabIndex = 8;
            this.btnMenuTrack.Tag = "menu";
            this.btnMenuTrack.Text = "Track Repair";
            this.btnMenuTrack.UseVisualStyleBackColor = true;
            this.btnMenuTrack.Click += new System.EventHandler(this.btnMenuTrack_Click);
            // 
            // btnMenuRequest
            // 
            this.btnMenuRequest.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuRequest.IsActive = false;
            this.btnMenuRequest.Location = new System.Drawing.Point(0, 188);
            this.btnMenuRequest.Name = "btnMenuRequest";
            this.btnMenuRequest.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnMenuRequest.Size = new System.Drawing.Size(219, 40);
            this.btnMenuRequest.TabIndex = 7;
            this.btnMenuRequest.Tag = "menu";
            this.btnMenuRequest.Text = "Request Service";
            this.btnMenuRequest.UseVisualStyleBackColor = true;
            this.btnMenuRequest.Click += new System.EventHandler(this.btnMenuRequest_Click);
            // 
            // btnMenuVehicles
            // 
            this.btnMenuVehicles.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuVehicles.IsActive = false;
            this.btnMenuVehicles.Location = new System.Drawing.Point(0, 144);
            this.btnMenuVehicles.Name = "btnMenuVehicles";
            this.btnMenuVehicles.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnMenuVehicles.Size = new System.Drawing.Size(219, 40);
            this.btnMenuVehicles.TabIndex = 6;
            this.btnMenuVehicles.Tag = "menu";
            this.btnMenuVehicles.Text = "My Vehicles";
            this.btnMenuVehicles.UseVisualStyleBackColor = true;
            this.btnMenuVehicles.Click += new System.EventHandler(this.btnMenuVehicles_Click);
            // 
            // btnMenuOverview
            // 
            this.btnMenuOverview.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuOverview.IsActive = false;
            this.btnMenuOverview.Location = new System.Drawing.Point(0, 100);
            this.btnMenuOverview.Name = "btnMenuOverview";
            this.btnMenuOverview.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnMenuOverview.Size = new System.Drawing.Size(219, 40);
            this.btnMenuOverview.TabIndex = 5;
            this.btnMenuOverview.Tag = "menu";
            this.btnMenuOverview.Text = "Overview";
            this.btnMenuOverview.UseVisualStyleBackColor = true;
            this.btnMenuOverview.Click += new System.EventHandler(this.btnMenuOverview_Click);
            // 
            // btnSignOut
            // 
            this.btnSignOut.Location = new System.Drawing.Point(16, 66);
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.Size = new System.Drawing.Size(188, 34);
            this.btnSignOut.TabIndex = 3;
            this.btnSignOut.Tag = "outline";
            this.btnSignOut.Text = "Sign Out";
            this.btnSignOut.UseVisualStyleBackColor = true;
            this.btnSignOut.Click += new System.EventHandler(this.btnSignOut_Click);
            // 
            // pnlQuick
            // 
            this.pnlQuick.Controls.Add(this.btnQuickTrack);
            this.pnlQuick.Controls.Add(this.btnQuickRequest);
            this.pnlQuick.Controls.Add(this.btnQuickAddVehicle);
            this.pnlQuick.Controls.Add(this.lblQuick);
            this.pnlQuick.Location = new System.Drawing.Point(24, 236);
            this.pnlQuick.Name = "pnlQuick";
            this.pnlQuick.Size = new System.Drawing.Size(912, 64);
            this.pnlQuick.TabIndex = 11;
            // 
            // lblRecentTitle
            // 
            this.lblRecentTitle.AutoSize = true;
            this.lblRecentTitle.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecentTitle.Location = new System.Drawing.Point(24, 316);
            this.lblRecentTitle.Name = "lblRecentTitle";
            this.lblRecentTitle.Size = new System.Drawing.Size(174, 25);
            this.lblRecentTitle.TabIndex = 12;
            this.lblRecentTitle.Text = "Recent Repair Jobs";
            // 
            // flowJobs
            // 
            this.flowJobs.AutoScroll = true;
            this.flowJobs.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowJobs.Location = new System.Drawing.Point(24, 346);
            this.flowJobs.Name = "flowJobs";
            this.flowJobs.Size = new System.Drawing.Size(912, 220);
            this.flowJobs.TabIndex = 13;
            this.flowJobs.Tag = "bg";
            this.flowJobs.WrapContents = false;
            // 
            // lblQuick
            // 
            this.lblQuick.AutoSize = true;
            this.lblQuick.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuick.Location = new System.Drawing.Point(16, 25);
            this.lblQuick.Name = "lblQuick";
            this.lblQuick.Size = new System.Drawing.Size(107, 17);
            this.lblQuick.TabIndex = 0;
            this.lblQuick.Tag = "muted";
            this.lblQuick.Text = "QUICK ACTIONS";
            // 
            // btnQuickAddVehicle
            // 
            this.btnQuickAddVehicle.Location = new System.Drawing.Point(150, 16);
            this.btnQuickAddVehicle.Name = "btnQuickAddVehicle";
            this.btnQuickAddVehicle.Size = new System.Drawing.Size(150, 32);
            this.btnQuickAddVehicle.TabIndex = 1;
            this.btnQuickAddVehicle.Text = "Add Vehicle";
            this.btnQuickAddVehicle.UseVisualStyleBackColor = true;
            this.btnQuickAddVehicle.Click += new System.EventHandler(this.btnQuickAddVehicle_Click);
            // 
            // btnQuickRequest
            // 
            this.btnQuickRequest.Location = new System.Drawing.Point(316, 16);
            this.btnQuickRequest.Name = "btnQuickRequest";
            this.btnQuickRequest.Size = new System.Drawing.Size(150, 32);
            this.btnQuickRequest.TabIndex = 2;
            this.btnQuickRequest.Tag = "outline";
            this.btnQuickRequest.Text = "Request Service";
            this.btnQuickRequest.UseVisualStyleBackColor = true;
            this.btnQuickRequest.Click += new System.EventHandler(this.btnQuickRequest_Click);
            // 
            // btnQuickTrack
            // 
            this.btnQuickTrack.Location = new System.Drawing.Point(482, 16);
            this.btnQuickTrack.Name = "btnQuickTrack";
            this.btnQuickTrack.Size = new System.Drawing.Size(150, 32);
            this.btnQuickTrack.TabIndex = 3;
            this.btnQuickTrack.Tag = "outline";
            this.btnQuickTrack.Text = "Track Repair";
            this.btnQuickTrack.UseVisualStyleBackColor = true;
            this.btnQuickTrack.Click += new System.EventHandler(this.btnQuickTrack_Click);
            // 
            // CustomerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1162, 633);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "CustomerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AutoCare | Customer Dashboard";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBrand)).EndInit();
            this.pnlUser.ResumeLayout(false);
            this.pnlUser.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlOverview.ResumeLayout(false);
            this.pnlOverview.PerformLayout();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlQuick.ResumeLayout(false);
            this.pnlQuick.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlUser;
        private System.Windows.Forms.Panel pnlUserLine;
        private System.Windows.Forms.Panel pnlSidebarLine;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Panel pnlTopLine;
        private System.Windows.Forms.Panel pnlVehicles;
        private System.Windows.Forms.Panel pnlOverview;
        private System.Windows.Forms.Panel pnlStatus;
        private System.Windows.Forms.Panel pnlTrack;
        private System.Windows.Forms.Panel pnlHistory;
        private System.Windows.Forms.Panel pnlProfile;
        private System.Windows.Forms.Panel pnlRequest;
        private System.Windows.Forms.PictureBox picBrand;
        private System.Windows.Forms.Label lblWorkspace;
        private System.Windows.Forms.Panel pnlBrandLine;
        private Helpers.NavButton btnMenuProfile;
        private Helpers.NavButton btnMenuHistory;
        private Helpers.NavButton btnMenuTrack;
        private Helpers.NavButton btnMenuRequest;
        private Helpers.NavButton btnMenuVehicles;
        private Helpers.NavButton btnMenuOverview;
        private System.Windows.Forms.Label lblUserEmail;
        private System.Windows.Forms.Label lblUserName;
        private Helpers.FlatButton btnSignOut;
        private System.Windows.Forms.Label lblPageTitle;
        private Helpers.FlatButton btnChangePassword;
        private System.Windows.Forms.Label lblPageSubtitle;
        private Helpers.StatCard cardVehicles;
        private System.Windows.Forms.Label lblStatus;
        private Helpers.StatCard cardPending;
        private Helpers.StatCard cardPaid;
        private Helpers.StatCard cardDue;
        private Helpers.StatCard cardCompleted;
        private Helpers.StatCard cardActive;
        private System.Windows.Forms.Label lblRecentTitle;
        private Helpers.CardPanel pnlQuick;
        private System.Windows.Forms.FlowLayoutPanel flowJobs;
        private Helpers.FlatButton btnQuickAddVehicle;
        private System.Windows.Forms.Label lblQuick;
        private Helpers.FlatButton btnQuickTrack;
        private Helpers.FlatButton btnQuickRequest;
    }
}
namespace AutoCare.Forms
{
    partial class MechanicForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MechanicForm));
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlSidebarLine = new System.Windows.Forms.Panel();
            this.pnlUser = new System.Windows.Forms.Panel();
            this.pnlUserLine = new System.Windows.Forms.Panel();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.pnlTopLine = new System.Windows.Forms.Panel();
            this.pnlOverview = new System.Windows.Forms.Panel();
            this.pnlJobs = new System.Windows.Forms.Panel();
            this.pnlHistory = new System.Windows.Forms.Panel();
            this.pnlProfile = new System.Windows.Forms.Panel();
            this.btnSignOut = new AutoCare.Helpers.FlatButton();
            this.btnMenuProfile = new AutoCare.Helpers.NavButton();
            this.btnMenuHistory = new AutoCare.Helpers.NavButton();
            this.btnMenuJobs = new AutoCare.Helpers.NavButton();
            this.btnMenuOverview = new AutoCare.Helpers.NavButton();
            this.lblWorkspace = new System.Windows.Forms.Label();
            this.lblUserEmail = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.picBrand = new System.Windows.Forms.PictureBox();
            this.pnlBrandLine = new System.Windows.Forms.Panel();
            this.btnChangePassword = new AutoCare.Helpers.FlatButton();
            this.lblPageSubtitle = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cardSlots = new AutoCare.Helpers.StatCard();
            this.cardParts = new AutoCare.Helpers.StatCard();
            this.cardAwaiting = new AutoCare.Helpers.StatCard();
            this.cardCompleted = new AutoCare.Helpers.StatCard();
            this.cardProgress = new AutoCare.Helpers.StatCard();
            this.cardAssigned = new AutoCare.Helpers.StatCard();
            this.flowJobs = new System.Windows.Forms.FlowLayoutPanel();
            this.btnQuickHistory = new AutoCare.Helpers.FlatButton();
            this.btnQuickJobs = new AutoCare.Helpers.FlatButton();
            this.btnQuickStart = new AutoCare.Helpers.FlatButton();
            this.lblQuick = new System.Windows.Forms.Label();
            this.lblRecentTitle = new System.Windows.Forms.Label();
            this.pnlQuick = new AutoCare.Helpers.CardPanel();
            this.pnlJobFilter = new AutoCare.Helpers.CardPanel();
            this.pnlJobList = new AutoCare.Helpers.CardPanel();
            this.pnlJobDetail = new AutoCare.Helpers.CardPanel();
            this.lblJobSearchCaption = new System.Windows.Forms.Label();
            this.txtJobSearch = new System.Windows.Forms.TextBox();
            this.lblJobStatusCaption = new System.Windows.Forms.Label();
            this.cmbJobFilter = new AutoCare.Helpers.DarkComboBox();
            this.btnSearchJob = new AutoCare.Helpers.FlatButton();
            this.btnResetJob = new AutoCare.Helpers.FlatButton();
            this.lblJobListTitle = new System.Windows.Forms.Label();
            this.lblJobCount = new System.Windows.Forms.Label();
            this.dgvJobs = new System.Windows.Forms.DataGridView();
            this.lblNoJobs = new System.Windows.Forms.Label();
            this.lblJobDetailTitle = new System.Windows.Forms.Label();
            this.lblJobName = new System.Windows.Forms.Label();
            this.lblJobTag = new System.Windows.Forms.Label();
            this.lblJobInfo = new System.Windows.Forms.Label();
            this.lblPartsCaption = new System.Windows.Forms.Label();
            this.dgvJobParts = new System.Windows.Forms.DataGridView();
            this.lblAddPartCaption = new System.Windows.Forms.Label();
            this.cmbPart = new AutoCare.Helpers.DarkComboBox();
            this.cmbQty = new AutoCare.Helpers.DarkComboBox();
            this.btnAddPart = new AutoCare.Helpers.FlatButton();
            this.lblJobMessage = new System.Windows.Forms.Label();
            this.btnStartJob = new AutoCare.Helpers.FlatButton();
            this.btnCompleteJob = new AutoCare.Helpers.FlatButton();
            this.lblPasswordMessage = new System.Windows.Forms.Label();
            this.txtConfirmPw = new System.Windows.Forms.TextBox();
            this.lblConfirmPwCaption = new System.Windows.Forms.Label();
            this.txtNewPw = new System.Windows.Forms.TextBox();
            this.lblNewPwCaption = new System.Windows.Forms.Label();
            this.txtCurrentPw = new System.Windows.Forms.TextBox();
            this.lblCurrentPwCaption = new System.Windows.Forms.Label();
            this.lblPasswordHint = new System.Windows.Forms.Label();
            this.lblPasswordTitle = new System.Windows.Forms.Label();
            this.btnResetProfile = new AutoCare.Helpers.FlatButton();
            this.btnSaveProfile = new AutoCare.Helpers.FlatButton();
            this.lblProfileMessage = new System.Windows.Forms.Label();
            this.chkShowPw = new System.Windows.Forms.CheckBox();
            this.txtProfAddress = new System.Windows.Forms.TextBox();
            this.lblProfAddressCaption = new System.Windows.Forms.Label();
            this.lblProfRoleCaption = new System.Windows.Forms.Label();
            this.lblProfPhoneCaption = new System.Windows.Forms.Label();
            this.pnlAccountCard = new AutoCare.Helpers.CardPanel();
            this.lblProfRoleValue = new System.Windows.Forms.Label();
            this.txtProfPhone = new System.Windows.Forms.TextBox();
            this.txtProfEmail = new System.Windows.Forms.TextBox();
            this.lblProfEmailCaption = new System.Windows.Forms.Label();
            this.txtProfName = new System.Windows.Forms.TextBox();
            this.lblProfNameCaption = new System.Windows.Forms.Label();
            this.lblAccountHint = new System.Windows.Forms.Label();
            this.lblAccountTitle = new System.Windows.Forms.Label();
            this.pnlPasswordCard = new AutoCare.Helpers.CardPanel();
            this.btnUpdatePassword = new AutoCare.Helpers.FlatButton();
            this.lblProfSpecCaption = new System.Windows.Forms.Label();
            this.txtProfSpec = new System.Windows.Forms.TextBox();
            this.txtProfExp = new System.Windows.Forms.TextBox();
            this.lblProfExpCaption = new System.Windows.Forms.Label();
            this.lblAvailCaption = new System.Windows.Forms.Label();
            this.cmbAvailability = new AutoCare.Helpers.DarkComboBox();
            this.lblSlotInfo = new System.Windows.Forms.Label();
            this.pnlHistoryDetail = new AutoCare.Helpers.CardPanel();
            this.lblSummaryTitle = new System.Windows.Forms.Label();
            this.dgvHistory = new System.Windows.Forms.DataGridView();
            this.lblHistoryCount = new System.Windows.Forms.Label();
            this.lblHistoryListTitle = new System.Windows.Forms.Label();
            this.pnlHistoryList = new AutoCare.Helpers.CardPanel();
            this.cardHistJobs = new AutoCare.Helpers.StatCard();
            this.cardHistPaid = new AutoCare.Helpers.StatCard();
            this.cardHistValue = new AutoCare.Helpers.StatCard();
            this.cardHistAwaiting = new AutoCare.Helpers.StatCard();
            this.lblHistPartsCaption = new System.Windows.Forms.Label();
            this.dgvHistoryParts = new System.Windows.Forms.DataGridView();
            this.pnlSidebar.SuspendLayout();
            this.pnlUser.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.pnlOverview.SuspendLayout();
            this.pnlJobs.SuspendLayout();
            this.pnlHistory.SuspendLayout();
            this.pnlProfile.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBrand)).BeginInit();
            this.pnlQuick.SuspendLayout();
            this.pnlJobFilter.SuspendLayout();
            this.pnlJobList.SuspendLayout();
            this.pnlJobDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJobs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJobParts)).BeginInit();
            this.pnlAccountCard.SuspendLayout();
            this.pnlPasswordCard.SuspendLayout();
            this.pnlHistoryDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
            this.pnlHistoryList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistoryParts)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.Controls.Add(this.picBrand);
            this.pnlSidebar.Controls.Add(this.lblWorkspace);
            this.pnlSidebar.Controls.Add(this.pnlBrandLine);
            this.pnlSidebar.Controls.Add(this.btnMenuOverview);
            this.pnlSidebar.Controls.Add(this.btnMenuJobs);
            this.pnlSidebar.Controls.Add(this.btnMenuHistory);
            this.pnlSidebar.Controls.Add(this.btnMenuProfile);
            this.pnlSidebar.Controls.Add(this.pnlUser);
            this.pnlSidebar.Controls.Add(this.pnlSidebarLine);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(220, 672);
            this.pnlSidebar.TabIndex = 0;
            // 
            // pnlSidebarLine
            // 
            this.pnlSidebarLine.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSidebarLine.Location = new System.Drawing.Point(219, 0);
            this.pnlSidebarLine.Name = "pnlSidebarLine";
            this.pnlSidebarLine.Size = new System.Drawing.Size(1, 672);
            this.pnlSidebarLine.TabIndex = 0;
            this.pnlSidebarLine.Tag = "line";
            // 
            // pnlUser
            // 
            this.pnlUser.Controls.Add(this.pnlUserLine);
            this.pnlUser.Controls.Add(this.lblUserName);
            this.pnlUser.Controls.Add(this.lblUserEmail);
            this.pnlUser.Controls.Add(this.btnSignOut);
            this.pnlUser.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlUser.Location = new System.Drawing.Point(0, 554);
            this.pnlUser.Name = "pnlUser";
            this.pnlUser.Size = new System.Drawing.Size(219, 118);
            this.pnlUser.TabIndex = 1;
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
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.pnlHistory);
            this.pnlMain.Controls.Add(this.pnlProfile);
            this.pnlMain.Controls.Add(this.pnlJobs);
            this.pnlMain.Controls.Add(this.pnlOverview);
            this.pnlMain.Controls.Add(this.pnlTopBar);
            this.pnlMain.Controls.Add(this.pnlStatus);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(220, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(958, 672);
            this.pnlMain.TabIndex = 1;
            this.pnlMain.Tag = "bg";
            // 
            // pnlStatus
            // 
            this.pnlStatus.Controls.Add(this.lblStatus);
            this.pnlStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlStatus.Location = new System.Drawing.Point(0, 646);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Size = new System.Drawing.Size(958, 26);
            this.pnlStatus.TabIndex = 0;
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
            this.pnlTopBar.Size = new System.Drawing.Size(958, 72);
            this.pnlTopBar.TabIndex = 1;
            // 
            // pnlTopLine
            // 
            this.pnlTopLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTopLine.Location = new System.Drawing.Point(0, 71);
            this.pnlTopLine.Name = "pnlTopLine";
            this.pnlTopLine.Size = new System.Drawing.Size(958, 1);
            this.pnlTopLine.TabIndex = 0;
            this.pnlTopLine.Tag = "accentline";
            // 
            // pnlOverview
            // 
            this.pnlOverview.Controls.Add(this.flowJobs);
            this.pnlOverview.Controls.Add(this.lblRecentTitle);
            this.pnlOverview.Controls.Add(this.pnlQuick);
            this.pnlOverview.Controls.Add(this.cardSlots);
            this.pnlOverview.Controls.Add(this.cardParts);
            this.pnlOverview.Controls.Add(this.cardAwaiting);
            this.pnlOverview.Controls.Add(this.cardCompleted);
            this.pnlOverview.Controls.Add(this.cardProgress);
            this.pnlOverview.Controls.Add(this.cardAssigned);
            this.pnlOverview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOverview.Location = new System.Drawing.Point(0, 72);
            this.pnlOverview.Name = "pnlOverview";
            this.pnlOverview.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.pnlOverview.Size = new System.Drawing.Size(958, 574);
            this.pnlOverview.TabIndex = 2;
            this.pnlOverview.Tag = "bg";
            // 
            // pnlJobs
            // 
            this.pnlJobs.Controls.Add(this.pnlJobDetail);
            this.pnlJobs.Controls.Add(this.pnlJobList);
            this.pnlJobs.Controls.Add(this.pnlJobFilter);
            this.pnlJobs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlJobs.Location = new System.Drawing.Point(0, 72);
            this.pnlJobs.Name = "pnlJobs";
            this.pnlJobs.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.pnlJobs.Size = new System.Drawing.Size(958, 574);
            this.pnlJobs.TabIndex = 3;
            this.pnlJobs.Tag = "bg";
            // 
            // pnlHistory
            // 
            this.pnlHistory.Controls.Add(this.pnlHistoryDetail);
            this.pnlHistory.Controls.Add(this.pnlHistoryList);
            this.pnlHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHistory.Location = new System.Drawing.Point(0, 72);
            this.pnlHistory.Name = "pnlHistory";
            this.pnlHistory.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.pnlHistory.Size = new System.Drawing.Size(958, 574);
            this.pnlHistory.TabIndex = 3;
            this.pnlHistory.Tag = "bg";
            // 
            // pnlProfile
            // 
            this.pnlProfile.Controls.Add(this.pnlAccountCard);
            this.pnlProfile.Controls.Add(this.pnlPasswordCard);
            this.pnlProfile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlProfile.Location = new System.Drawing.Point(0, 72);
            this.pnlProfile.Name = "pnlProfile";
            this.pnlProfile.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.pnlProfile.Size = new System.Drawing.Size(958, 574);
            this.pnlProfile.TabIndex = 3;
            this.pnlProfile.Tag = "bg";
            // 
            // btnSignOut
            // 
            this.btnSignOut.Location = new System.Drawing.Point(16, 66);
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.Size = new System.Drawing.Size(188, 34);
            this.btnSignOut.TabIndex = 14;
            this.btnSignOut.Tag = "outline";
            this.btnSignOut.Text = "Sign Out";
            this.btnSignOut.UseVisualStyleBackColor = true;
            // 
            // btnMenuProfile
            // 
            this.btnMenuProfile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuProfile.IsActive = false;
            this.btnMenuProfile.Location = new System.Drawing.Point(0, 232);
            this.btnMenuProfile.Name = "btnMenuProfile";
            this.btnMenuProfile.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnMenuProfile.Size = new System.Drawing.Size(219, 40);
            this.btnMenuProfile.TabIndex = 19;
            this.btnMenuProfile.Tag = "menu";
            this.btnMenuProfile.Text = "Profile";
            this.btnMenuProfile.UseVisualStyleBackColor = true;
            // 
            // btnMenuHistory
            // 
            this.btnMenuHistory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuHistory.IsActive = false;
            this.btnMenuHistory.Location = new System.Drawing.Point(0, 188);
            this.btnMenuHistory.Name = "btnMenuHistory";
            this.btnMenuHistory.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnMenuHistory.Size = new System.Drawing.Size(219, 40);
            this.btnMenuHistory.TabIndex = 18;
            this.btnMenuHistory.Tag = "menu";
            this.btnMenuHistory.Text = "Work History";
            this.btnMenuHistory.UseVisualStyleBackColor = true;
            // 
            // btnMenuJobs
            // 
            this.btnMenuJobs.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuJobs.IsActive = false;
            this.btnMenuJobs.Location = new System.Drawing.Point(0, 144);
            this.btnMenuJobs.Name = "btnMenuJobs";
            this.btnMenuJobs.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnMenuJobs.Size = new System.Drawing.Size(219, 40);
            this.btnMenuJobs.TabIndex = 17;
            this.btnMenuJobs.Tag = "menu";
            this.btnMenuJobs.Text = "My Jobs";
            this.btnMenuJobs.UseVisualStyleBackColor = true;
            // 
            // btnMenuOverview
            // 
            this.btnMenuOverview.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuOverview.IsActive = false;
            this.btnMenuOverview.Location = new System.Drawing.Point(0, 100);
            this.btnMenuOverview.Name = "btnMenuOverview";
            this.btnMenuOverview.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnMenuOverview.Size = new System.Drawing.Size(219, 40);
            this.btnMenuOverview.TabIndex = 16;
            this.btnMenuOverview.Tag = "menu";
            this.btnMenuOverview.Text = "Overview";
            this.btnMenuOverview.UseVisualStyleBackColor = true;
            // 
            // lblWorkspace
            // 
            this.lblWorkspace.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblWorkspace.Location = new System.Drawing.Point(0, 60);
            this.lblWorkspace.Name = "lblWorkspace";
            this.lblWorkspace.Size = new System.Drawing.Size(219, 16);
            this.lblWorkspace.TabIndex = 15;
            this.lblWorkspace.Tag = "muted";
            this.lblWorkspace.Text = "MECHANIC WORKSPACE";
            this.lblWorkspace.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUserEmail
            // 
            this.lblUserEmail.AutoSize = true;
            this.lblUserEmail.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserEmail.Location = new System.Drawing.Point(16, 36);
            this.lblUserEmail.Name = "lblUserEmail";
            this.lblUserEmail.Size = new System.Drawing.Size(39, 17);
            this.lblUserEmail.TabIndex = 12;
            this.lblUserEmail.Tag = "muted";
            this.lblUserEmail.Text = "email";
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserName.Location = new System.Drawing.Point(16, 14);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(75, 20);
            this.lblUserName.TabIndex = 11;
            this.lblUserName.Text = "Mechanic";
            // 
            // picBrand
            // 
            this.picBrand.Image = ((System.Drawing.Image)(resources.GetObject("picBrand.Image")));
            this.picBrand.Location = new System.Drawing.Point(16, 14);
            this.picBrand.Name = "picBrand";
            this.picBrand.Size = new System.Drawing.Size(188, 42);
            this.picBrand.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBrand.TabIndex = 13;
            this.picBrand.TabStop = false;
            // 
            // pnlBrandLine
            // 
            this.pnlBrandLine.Location = new System.Drawing.Point(0, 84);
            this.pnlBrandLine.Name = "pnlBrandLine";
            this.pnlBrandLine.Size = new System.Drawing.Size(219, 1);
            this.pnlBrandLine.TabIndex = 20;
            this.pnlBrandLine.Tag = "line";
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnChangePassword.Location = new System.Drawing.Point(796, 20);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(140, 32);
            this.btnChangePassword.TabIndex = 6;
            this.btnChangePassword.Tag = "outline";
            this.btnChangePassword.Text = "Change Password";
            this.btnChangePassword.UseVisualStyleBackColor = true;
            // 
            // lblPageSubtitle
            // 
            this.lblPageSubtitle.AutoSize = true;
            this.lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPageSubtitle.Location = new System.Drawing.Point(25, 44);
            this.lblPageSubtitle.Name = "lblPageSubtitle";
            this.lblPageSubtitle.Size = new System.Drawing.Size(58, 20);
            this.lblPageSubtitle.TabIndex = 5;
            this.lblPageSubtitle.Tag = "muted";
            this.lblPageSubtitle.Text = "subtitle";
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPageTitle.Location = new System.Drawing.Point(24, 12);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(260, 35);
            this.lblPageTitle.TabIndex = 4;
            this.lblPageTitle.Text = "Mechanic Dashboard";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(12, 5);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(42, 17);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Tag = "muted";
            this.lblStatus.Text = "status";
            // 
            // cardSlots
            // 
            this.cardSlots.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.cardSlots.Caption = "";
            this.cardSlots.Location = new System.Drawing.Point(648, 128);
            this.cardSlots.Name = "cardSlots";
            this.cardSlots.Size = new System.Drawing.Size(288, 92);
            this.cardSlots.TabIndex = 16;
            this.cardSlots.Title = "TITLE";
            this.cardSlots.Value = "0";
            // 
            // cardParts
            // 
            this.cardParts.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.cardParts.Caption = "";
            this.cardParts.Location = new System.Drawing.Point(336, 128);
            this.cardParts.Name = "cardParts";
            this.cardParts.Size = new System.Drawing.Size(288, 92);
            this.cardParts.TabIndex = 15;
            this.cardParts.Title = "TITLE";
            this.cardParts.Value = "0";
            // 
            // cardAwaiting
            // 
            this.cardAwaiting.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.cardAwaiting.Caption = "";
            this.cardAwaiting.Location = new System.Drawing.Point(24, 128);
            this.cardAwaiting.Name = "cardAwaiting";
            this.cardAwaiting.Size = new System.Drawing.Size(288, 92);
            this.cardAwaiting.TabIndex = 14;
            this.cardAwaiting.Title = "TITLE";
            this.cardAwaiting.Value = "0";
            // 
            // cardCompleted
            // 
            this.cardCompleted.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.cardCompleted.Caption = "";
            this.cardCompleted.Location = new System.Drawing.Point(648, 20);
            this.cardCompleted.Name = "cardCompleted";
            this.cardCompleted.Size = new System.Drawing.Size(288, 92);
            this.cardCompleted.TabIndex = 13;
            this.cardCompleted.Title = "TITLE";
            this.cardCompleted.Value = "0";
            // 
            // cardProgress
            // 
            this.cardProgress.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.cardProgress.Caption = "";
            this.cardProgress.Location = new System.Drawing.Point(336, 20);
            this.cardProgress.Name = "cardProgress";
            this.cardProgress.Size = new System.Drawing.Size(288, 92);
            this.cardProgress.TabIndex = 12;
            this.cardProgress.Title = "TITLE";
            this.cardProgress.Value = "0";
            // 
            // cardAssigned
            // 
            this.cardAssigned.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.cardAssigned.Caption = "";
            this.cardAssigned.Location = new System.Drawing.Point(24, 20);
            this.cardAssigned.Name = "cardAssigned";
            this.cardAssigned.Size = new System.Drawing.Size(288, 92);
            this.cardAssigned.TabIndex = 11;
            this.cardAssigned.Title = "TITLE";
            this.cardAssigned.Value = "0";
            // 
            // flowJobs
            // 
            this.flowJobs.AutoScroll = true;
            this.flowJobs.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowJobs.Location = new System.Drawing.Point(24, 346);
            this.flowJobs.Name = "flowJobs";
            this.flowJobs.Size = new System.Drawing.Size(912, 220);
            this.flowJobs.TabIndex = 19;
            this.flowJobs.Tag = "bg";
            this.flowJobs.WrapContents = false;
            // 
            // btnQuickHistory
            // 
            this.btnQuickHistory.Location = new System.Drawing.Point(482, 16);
            this.btnQuickHistory.Name = "btnQuickHistory";
            this.btnQuickHistory.Size = new System.Drawing.Size(150, 32);
            this.btnQuickHistory.TabIndex = 3;
            this.btnQuickHistory.Tag = "outline";
            this.btnQuickHistory.Text = "Work History";
            this.btnQuickHistory.UseVisualStyleBackColor = true;
            // 
            // btnQuickJobs
            // 
            this.btnQuickJobs.Location = new System.Drawing.Point(316, 16);
            this.btnQuickJobs.Name = "btnQuickJobs";
            this.btnQuickJobs.Size = new System.Drawing.Size(150, 32);
            this.btnQuickJobs.TabIndex = 2;
            this.btnQuickJobs.Tag = "outline";
            this.btnQuickJobs.Text = "My Jobs";
            this.btnQuickJobs.UseVisualStyleBackColor = true;
            // 
            // btnQuickStart
            // 
            this.btnQuickStart.Location = new System.Drawing.Point(150, 16);
            this.btnQuickStart.Name = "btnQuickStart";
            this.btnQuickStart.Size = new System.Drawing.Size(150, 32);
            this.btnQuickStart.TabIndex = 1;
            this.btnQuickStart.Text = "Start Next Job";
            this.btnQuickStart.UseVisualStyleBackColor = true;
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
            // lblRecentTitle
            // 
            this.lblRecentTitle.AutoSize = true;
            this.lblRecentTitle.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecentTitle.Location = new System.Drawing.Point(24, 316);
            this.lblRecentTitle.Name = "lblRecentTitle";
            this.lblRecentTitle.Size = new System.Drawing.Size(109, 25);
            this.lblRecentTitle.TabIndex = 18;
            this.lblRecentTitle.Text = "Active Jobs";
            // 
            // pnlQuick
            // 
            this.pnlQuick.Controls.Add(this.btnQuickHistory);
            this.pnlQuick.Controls.Add(this.btnQuickJobs);
            this.pnlQuick.Controls.Add(this.btnQuickStart);
            this.pnlQuick.Controls.Add(this.lblQuick);
            this.pnlQuick.Location = new System.Drawing.Point(24, 236);
            this.pnlQuick.Name = "pnlQuick";
            this.pnlQuick.Size = new System.Drawing.Size(912, 64);
            this.pnlQuick.TabIndex = 17;
            // 
            // pnlJobFilter
            // 
            this.pnlJobFilter.Controls.Add(this.lblJobSearchCaption);
            this.pnlJobFilter.Controls.Add(this.txtJobSearch);
            this.pnlJobFilter.Controls.Add(this.lblJobStatusCaption);
            this.pnlJobFilter.Controls.Add(this.cmbJobFilter);
            this.pnlJobFilter.Controls.Add(this.btnSearchJob);
            this.pnlJobFilter.Controls.Add(this.btnResetJob);
            this.pnlJobFilter.Location = new System.Drawing.Point(24, 20);
            this.pnlJobFilter.Name = "pnlJobFilter";
            this.pnlJobFilter.Size = new System.Drawing.Size(912, 64);
            this.pnlJobFilter.TabIndex = 0;
            // 
            // pnlJobList
            // 
            this.pnlJobList.Controls.Add(this.lblNoJobs);
            this.pnlJobList.Controls.Add(this.lblJobListTitle);
            this.pnlJobList.Controls.Add(this.lblJobCount);
            this.pnlJobList.Controls.Add(this.dgvJobs);
            this.pnlJobList.Location = new System.Drawing.Point(24, 100);
            this.pnlJobList.Name = "pnlJobList";
            this.pnlJobList.Size = new System.Drawing.Size(560, 462);
            this.pnlJobList.TabIndex = 1;
            // 
            // pnlJobDetail
            // 
            this.pnlJobDetail.Controls.Add(this.btnCompleteJob);
            this.pnlJobDetail.Controls.Add(this.btnStartJob);
            this.pnlJobDetail.Controls.Add(this.lblJobMessage);
            this.pnlJobDetail.Controls.Add(this.btnAddPart);
            this.pnlJobDetail.Controls.Add(this.cmbQty);
            this.pnlJobDetail.Controls.Add(this.cmbPart);
            this.pnlJobDetail.Controls.Add(this.lblAddPartCaption);
            this.pnlJobDetail.Controls.Add(this.dgvJobParts);
            this.pnlJobDetail.Controls.Add(this.lblPartsCaption);
            this.pnlJobDetail.Controls.Add(this.lblJobInfo);
            this.pnlJobDetail.Controls.Add(this.lblJobTag);
            this.pnlJobDetail.Controls.Add(this.lblJobName);
            this.pnlJobDetail.Controls.Add(this.lblJobDetailTitle);
            this.pnlJobDetail.Location = new System.Drawing.Point(600, 100);
            this.pnlJobDetail.Name = "pnlJobDetail";
            this.pnlJobDetail.Size = new System.Drawing.Size(336, 462);
            this.pnlJobDetail.TabIndex = 2;
            // 
            // lblJobSearchCaption
            // 
            this.lblJobSearchCaption.AutoSize = true;
            this.lblJobSearchCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblJobSearchCaption.Location = new System.Drawing.Point(16, 8);
            this.lblJobSearchCaption.Name = "lblJobSearchCaption";
            this.lblJobSearchCaption.Size = new System.Drawing.Size(57, 17);
            this.lblJobSearchCaption.TabIndex = 6;
            this.lblJobSearchCaption.Tag = "muted";
            this.lblJobSearchCaption.Text = "SEARCH";
            // 
            // txtJobSearch
            // 
            this.txtJobSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtJobSearch.Location = new System.Drawing.Point(16, 26);
            this.txtJobSearch.MaxLength = 50;
            this.txtJobSearch.Name = "txtJobSearch";
            this.txtJobSearch.Size = new System.Drawing.Size(300, 31);
            this.txtJobSearch.TabIndex = 1;
            // 
            // lblJobStatusCaption
            // 
            this.lblJobStatusCaption.AutoSize = true;
            this.lblJobStatusCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblJobStatusCaption.Location = new System.Drawing.Point(332, 8);
            this.lblJobStatusCaption.Name = "lblJobStatusCaption";
            this.lblJobStatusCaption.Size = new System.Drawing.Size(54, 17);
            this.lblJobStatusCaption.TabIndex = 8;
            this.lblJobStatusCaption.Tag = "muted";
            this.lblJobStatusCaption.Text = "STATUS";
            // 
            // cmbJobFilter
            // 
            this.cmbJobFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.cmbJobFilter.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbJobFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbJobFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbJobFilter.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmbJobFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(232)))), ((int)(((byte)(235)))));
            this.cmbJobFilter.FormattingEnabled = true;
            this.cmbJobFilter.ItemHeight = 21;
            this.cmbJobFilter.Location = new System.Drawing.Point(332, 26);
            this.cmbJobFilter.Name = "cmbJobFilter";
            this.cmbJobFilter.Size = new System.Drawing.Size(160, 27);
            this.cmbJobFilter.TabIndex = 2;
            // 
            // btnSearchJob
            // 
            this.btnSearchJob.Location = new System.Drawing.Point(508, 24);
            this.btnSearchJob.Name = "btnSearchJob";
            this.btnSearchJob.Size = new System.Drawing.Size(100, 30);
            this.btnSearchJob.TabIndex = 3;
            this.btnSearchJob.Text = "Search";
            this.btnSearchJob.UseVisualStyleBackColor = true;
            // 
            // btnResetJob
            // 
            this.btnResetJob.Location = new System.Drawing.Point(620, 24);
            this.btnResetJob.Name = "btnResetJob";
            this.btnResetJob.Size = new System.Drawing.Size(100, 30);
            this.btnResetJob.TabIndex = 4;
            this.btnResetJob.Tag = "secondary";
            this.btnResetJob.Text = "Reset";
            this.btnResetJob.UseVisualStyleBackColor = true;
            // 
            // lblJobListTitle
            // 
            this.lblJobListTitle.AutoSize = true;
            this.lblJobListTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblJobListTitle.Location = new System.Drawing.Point(16, 14);
            this.lblJobListTitle.Name = "lblJobListTitle";
            this.lblJobListTitle.Size = new System.Drawing.Size(137, 25);
            this.lblJobListTitle.TabIndex = 3;
            this.lblJobListTitle.Text = "Assigned Jobs";
            // 
            // lblJobCount
            // 
            this.lblJobCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblJobCount.Location = new System.Drawing.Point(444, 17);
            this.lblJobCount.Name = "lblJobCount";
            this.lblJobCount.Size = new System.Drawing.Size(100, 20);
            this.lblJobCount.TabIndex = 4;
            this.lblJobCount.Tag = "muted";
            this.lblJobCount.Text = "0 jobs";
            this.lblJobCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dgvJobs
            // 
            this.dgvJobs.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvJobs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvJobs.Location = new System.Drawing.Point(1, 48);
            this.dgvJobs.Name = "dgvJobs";
            this.dgvJobs.RowHeadersWidth = 51;
            this.dgvJobs.RowTemplate.Height = 27;
            this.dgvJobs.Size = new System.Drawing.Size(558, 413);
            this.dgvJobs.TabIndex = 5;
            // 
            // lblNoJobs
            // 
            this.lblNoJobs.Location = new System.Drawing.Point(16, 150);
            this.lblNoJobs.Name = "lblNoJobs";
            this.lblNoJobs.Size = new System.Drawing.Size(528, 60);
            this.lblNoJobs.TabIndex = 6;
            this.lblNoJobs.Tag = "muted";
            this.lblNoJobs.Text = "No active jobs.";
            this.lblNoJobs.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblNoJobs.Visible = false;
            // 
            // lblJobDetailTitle
            // 
            this.lblJobDetailTitle.AutoSize = true;
            this.lblJobDetailTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblJobDetailTitle.Location = new System.Drawing.Point(20, 16);
            this.lblJobDetailTitle.Name = "lblJobDetailTitle";
            this.lblJobDetailTitle.Size = new System.Drawing.Size(108, 25);
            this.lblJobDetailTitle.TabIndex = 0;
            this.lblJobDetailTitle.Text = "Job Details";
            // 
            // lblJobName
            // 
            this.lblJobName.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblJobName.Location = new System.Drawing.Point(20, 42);
            this.lblJobName.Name = "lblJobName";
            this.lblJobName.Size = new System.Drawing.Size(296, 22);
            this.lblJobName.TabIndex = 1;
            this.lblJobName.Text = "No job selected";
            // 
            // lblJobTag
            // 
            this.lblJobTag.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblJobTag.Location = new System.Drawing.Point(20, 64);
            this.lblJobTag.Name = "lblJobTag";
            this.lblJobTag.Size = new System.Drawing.Size(296, 18);
            this.lblJobTag.TabIndex = 2;
            this.lblJobTag.Tag = "cyan";
            // 
            // lblJobInfo
            // 
            this.lblJobInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblJobInfo.Location = new System.Drawing.Point(20, 88);
            this.lblJobInfo.Name = "lblJobInfo";
            this.lblJobInfo.Size = new System.Drawing.Size(296, 54);
            this.lblJobInfo.TabIndex = 3;
            // 
            // lblPartsCaption
            // 
            this.lblPartsCaption.AutoSize = true;
            this.lblPartsCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblPartsCaption.Location = new System.Drawing.Point(20, 150);
            this.lblPartsCaption.Name = "lblPartsCaption";
            this.lblPartsCaption.Size = new System.Drawing.Size(84, 17);
            this.lblPartsCaption.TabIndex = 4;
            this.lblPartsCaption.Tag = "muted";
            this.lblPartsCaption.Text = "PARTS USED";
            // 
            // dgvJobParts
            // 
            this.dgvJobParts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvJobParts.Location = new System.Drawing.Point(20, 168);
            this.dgvJobParts.Name = "dgvJobParts";
            this.dgvJobParts.RowHeadersWidth = 51;
            this.dgvJobParts.RowTemplate.Height = 27;
            this.dgvJobParts.Size = new System.Drawing.Size(296, 112);
            this.dgvJobParts.TabIndex = 5;
            // 
            // lblAddPartCaption
            // 
            this.lblAddPartCaption.AutoSize = true;
            this.lblAddPartCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblAddPartCaption.Location = new System.Drawing.Point(20, 290);
            this.lblAddPartCaption.Name = "lblAddPartCaption";
            this.lblAddPartCaption.Size = new System.Drawing.Size(123, 17);
            this.lblAddPartCaption.TabIndex = 6;
            this.lblAddPartCaption.Tag = "muted";
            this.lblAddPartCaption.Text = "ADD A PART USED";
            // 
            // cmbPart
            // 
            this.cmbPart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.cmbPart.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbPart.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbPart.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmbPart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(232)))), ((int)(((byte)(235)))));
            this.cmbPart.FormattingEnabled = true;
            this.cmbPart.ItemHeight = 21;
            this.cmbPart.Location = new System.Drawing.Point(20, 308);
            this.cmbPart.Name = "cmbPart";
            this.cmbPart.Size = new System.Drawing.Size(296, 27);
            this.cmbPart.TabIndex = 1;
            // 
            // cmbQty
            // 
            this.cmbQty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.cmbQty.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbQty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbQty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbQty.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmbQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(232)))), ((int)(((byte)(235)))));
            this.cmbQty.FormattingEnabled = true;
            this.cmbQty.ItemHeight = 21;
            this.cmbQty.Location = new System.Drawing.Point(20, 344);
            this.cmbQty.Name = "cmbQty";
            this.cmbQty.Size = new System.Drawing.Size(90, 27);
            this.cmbQty.TabIndex = 2;
            // 
            // btnAddPart
            // 
            this.btnAddPart.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddPart.Location = new System.Drawing.Point(122, 342);
            this.btnAddPart.Name = "btnAddPart";
            this.btnAddPart.Size = new System.Drawing.Size(194, 30);
            this.btnAddPart.TabIndex = 3;
            this.btnAddPart.Tag = "outline";
            this.btnAddPart.Text = "Add Part";
            this.btnAddPart.UseVisualStyleBackColor = true;
            // 
            // lblJobMessage
            // 
            this.lblJobMessage.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblJobMessage.Location = new System.Drawing.Point(20, 378);
            this.lblJobMessage.Name = "lblJobMessage";
            this.lblJobMessage.Size = new System.Drawing.Size(296, 28);
            this.lblJobMessage.TabIndex = 10;
            this.lblJobMessage.Tag = "error";
            // 
            // btnStartJob
            // 
            this.btnStartJob.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnStartJob.Location = new System.Drawing.Point(20, 414);
            this.btnStartJob.Name = "btnStartJob";
            this.btnStartJob.Size = new System.Drawing.Size(144, 36);
            this.btnStartJob.TabIndex = 4;
            this.btnStartJob.Text = "Start Job";
            this.btnStartJob.UseVisualStyleBackColor = true;
            // 
            // btnCompleteJob
            // 
            this.btnCompleteJob.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCompleteJob.Location = new System.Drawing.Point(172, 414);
            this.btnCompleteJob.Name = "btnCompleteJob";
            this.btnCompleteJob.Size = new System.Drawing.Size(144, 36);
            this.btnCompleteJob.TabIndex = 5;
            this.btnCompleteJob.Tag = "success";
            this.btnCompleteJob.Text = "Mark Completed";
            this.btnCompleteJob.UseVisualStyleBackColor = true;
            // 
            // lblPasswordMessage
            // 
            this.lblPasswordMessage.Location = new System.Drawing.Point(20, 282);
            this.lblPasswordMessage.Name = "lblPasswordMessage";
            this.lblPasswordMessage.Size = new System.Drawing.Size(296, 36);
            this.lblPasswordMessage.TabIndex = 17;
            this.lblPasswordMessage.Tag = "error";
            // 
            // txtConfirmPw
            // 
            this.txtConfirmPw.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtConfirmPw.Location = new System.Drawing.Point(20, 218);
            this.txtConfirmPw.MaxLength = 50;
            this.txtConfirmPw.Name = "txtConfirmPw";
            this.txtConfirmPw.Size = new System.Drawing.Size(296, 31);
            this.txtConfirmPw.TabIndex = 3;
            this.txtConfirmPw.UseSystemPasswordChar = true;
            // 
            // lblConfirmPwCaption
            // 
            this.lblConfirmPwCaption.AutoSize = true;
            this.lblConfirmPwCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblConfirmPwCaption.Location = new System.Drawing.Point(20, 200);
            this.lblConfirmPwCaption.Name = "lblConfirmPwCaption";
            this.lblConfirmPwCaption.Size = new System.Drawing.Size(176, 17);
            this.lblConfirmPwCaption.TabIndex = 14;
            this.lblConfirmPwCaption.Tag = "muted";
            this.lblConfirmPwCaption.Text = "CONFIRM NEW PASSWORD";
            // 
            // txtNewPw
            // 
            this.txtNewPw.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtNewPw.Location = new System.Drawing.Point(20, 156);
            this.txtNewPw.MaxLength = 50;
            this.txtNewPw.Name = "txtNewPw";
            this.txtNewPw.Size = new System.Drawing.Size(296, 31);
            this.txtNewPw.TabIndex = 2;
            this.txtNewPw.UseSystemPasswordChar = true;
            // 
            // lblNewPwCaption
            // 
            this.lblNewPwCaption.AutoSize = true;
            this.lblNewPwCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblNewPwCaption.Location = new System.Drawing.Point(20, 138);
            this.lblNewPwCaption.Name = "lblNewPwCaption";
            this.lblNewPwCaption.Size = new System.Drawing.Size(113, 17);
            this.lblNewPwCaption.TabIndex = 12;
            this.lblNewPwCaption.Tag = "muted";
            this.lblNewPwCaption.Text = "NEW PASSWORD";
            // 
            // txtCurrentPw
            // 
            this.txtCurrentPw.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtCurrentPw.Location = new System.Drawing.Point(20, 94);
            this.txtCurrentPw.MaxLength = 50;
            this.txtCurrentPw.Name = "txtCurrentPw";
            this.txtCurrentPw.Size = new System.Drawing.Size(296, 31);
            this.txtCurrentPw.TabIndex = 1;
            this.txtCurrentPw.UseSystemPasswordChar = true;
            // 
            // lblCurrentPwCaption
            // 
            this.lblCurrentPwCaption.AutoSize = true;
            this.lblCurrentPwCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblCurrentPwCaption.Location = new System.Drawing.Point(20, 76);
            this.lblCurrentPwCaption.Name = "lblCurrentPwCaption";
            this.lblCurrentPwCaption.Size = new System.Drawing.Size(141, 17);
            this.lblCurrentPwCaption.TabIndex = 10;
            this.lblCurrentPwCaption.Tag = "muted";
            this.lblCurrentPwCaption.Text = "CURRENT PASSWORD";
            // 
            // lblPasswordHint
            // 
            this.lblPasswordHint.AutoSize = true;
            this.lblPasswordHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblPasswordHint.Location = new System.Drawing.Point(20, 40);
            this.lblPasswordHint.Name = "lblPasswordHint";
            this.lblPasswordHint.Size = new System.Drawing.Size(228, 20);
            this.lblPasswordHint.TabIndex = 9;
            this.lblPasswordHint.Tag = "muted";
            this.lblPasswordHint.Text = "8+ characters, a letter and a digit";
            // 
            // lblPasswordTitle
            // 
            this.lblPasswordTitle.AutoSize = true;
            this.lblPasswordTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPasswordTitle.Location = new System.Drawing.Point(20, 16);
            this.lblPasswordTitle.Name = "lblPasswordTitle";
            this.lblPasswordTitle.Size = new System.Drawing.Size(169, 25);
            this.lblPasswordTitle.TabIndex = 8;
            this.lblPasswordTitle.Text = "Change Password";
            // 
            // btnResetProfile
            // 
            this.btnResetProfile.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnResetProfile.Location = new System.Drawing.Point(212, 444);
            this.btnResetProfile.Name = "btnResetProfile";
            this.btnResetProfile.Size = new System.Drawing.Size(110, 36);
            this.btnResetProfile.TabIndex = 6;
            this.btnResetProfile.Tag = "secondary";
            this.btnResetProfile.Text = "Reset";
            this.btnResetProfile.UseVisualStyleBackColor = true;
            // 
            // btnSaveProfile
            // 
            this.btnSaveProfile.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSaveProfile.Location = new System.Drawing.Point(20, 444);
            this.btnSaveProfile.Name = "btnSaveProfile";
            this.btnSaveProfile.Size = new System.Drawing.Size(180, 36);
            this.btnSaveProfile.TabIndex = 5;
            this.btnSaveProfile.Text = "Save Changes";
            this.btnSaveProfile.UseVisualStyleBackColor = true;
            // 
            // lblProfileMessage
            // 
            this.lblProfileMessage.Location = new System.Drawing.Point(20, 398);
            this.lblProfileMessage.Name = "lblProfileMessage";
            this.lblProfileMessage.Size = new System.Drawing.Size(520, 40);
            this.lblProfileMessage.TabIndex = 12;
            this.lblProfileMessage.Tag = "error";
            // 
            // chkShowPw
            // 
            this.chkShowPw.AutoSize = true;
            this.chkShowPw.Location = new System.Drawing.Point(20, 256);
            this.chkShowPw.Name = "chkShowPw";
            this.chkShowPw.Size = new System.Drawing.Size(156, 27);
            this.chkShowPw.TabIndex = 4;
            this.chkShowPw.Text = "Show passwords";
            this.chkShowPw.UseVisualStyleBackColor = true;
            // 
            // txtProfAddress
            // 
            this.txtProfAddress.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtProfAddress.Location = new System.Drawing.Point(20, 218);
            this.txtProfAddress.MaxLength = 250;
            this.txtProfAddress.Name = "txtProfAddress";
            this.txtProfAddress.Size = new System.Drawing.Size(520, 31);
            this.txtProfAddress.TabIndex = 3;
            // 
            // lblProfAddressCaption
            // 
            this.lblProfAddressCaption.AutoSize = true;
            this.lblProfAddressCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblProfAddressCaption.Location = new System.Drawing.Point(20, 200);
            this.lblProfAddressCaption.Name = "lblProfAddressCaption";
            this.lblProfAddressCaption.Size = new System.Drawing.Size(66, 17);
            this.lblProfAddressCaption.TabIndex = 10;
            this.lblProfAddressCaption.Tag = "muted";
            this.lblProfAddressCaption.Text = "ADDRESS";
            // 
            // lblProfRoleCaption
            // 
            this.lblProfRoleCaption.AutoSize = true;
            this.lblProfRoleCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblProfRoleCaption.Location = new System.Drawing.Point(290, 138);
            this.lblProfRoleCaption.Name = "lblProfRoleCaption";
            this.lblProfRoleCaption.Size = new System.Drawing.Size(105, 17);
            this.lblProfRoleCaption.TabIndex = 8;
            this.lblProfRoleCaption.Tag = "muted";
            this.lblProfRoleCaption.Text = "ACCOUNT TYPE";
            // 
            // lblProfPhoneCaption
            // 
            this.lblProfPhoneCaption.AutoSize = true;
            this.lblProfPhoneCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblProfPhoneCaption.Location = new System.Drawing.Point(20, 138);
            this.lblProfPhoneCaption.Name = "lblProfPhoneCaption";
            this.lblProfPhoneCaption.Size = new System.Drawing.Size(53, 17);
            this.lblProfPhoneCaption.TabIndex = 6;
            this.lblProfPhoneCaption.Tag = "muted";
            this.lblProfPhoneCaption.Text = "PHONE";
            // 
            // pnlAccountCard
            // 
            this.pnlAccountCard.Controls.Add(this.lblSlotInfo);
            this.pnlAccountCard.Controls.Add(this.cmbAvailability);
            this.pnlAccountCard.Controls.Add(this.lblAvailCaption);
            this.pnlAccountCard.Controls.Add(this.txtProfExp);
            this.pnlAccountCard.Controls.Add(this.lblProfExpCaption);
            this.pnlAccountCard.Controls.Add(this.txtProfSpec);
            this.pnlAccountCard.Controls.Add(this.lblProfSpecCaption);
            this.pnlAccountCard.Controls.Add(this.btnResetProfile);
            this.pnlAccountCard.Controls.Add(this.btnSaveProfile);
            this.pnlAccountCard.Controls.Add(this.lblProfileMessage);
            this.pnlAccountCard.Controls.Add(this.txtProfAddress);
            this.pnlAccountCard.Controls.Add(this.lblProfAddressCaption);
            this.pnlAccountCard.Controls.Add(this.lblProfRoleValue);
            this.pnlAccountCard.Controls.Add(this.lblProfRoleCaption);
            this.pnlAccountCard.Controls.Add(this.txtProfPhone);
            this.pnlAccountCard.Controls.Add(this.lblProfPhoneCaption);
            this.pnlAccountCard.Controls.Add(this.txtProfEmail);
            this.pnlAccountCard.Controls.Add(this.lblProfEmailCaption);
            this.pnlAccountCard.Controls.Add(this.txtProfName);
            this.pnlAccountCard.Controls.Add(this.lblProfNameCaption);
            this.pnlAccountCard.Controls.Add(this.lblAccountHint);
            this.pnlAccountCard.Controls.Add(this.lblAccountTitle);
            this.pnlAccountCard.Location = new System.Drawing.Point(24, 20);
            this.pnlAccountCard.Name = "pnlAccountCard";
            this.pnlAccountCard.Size = new System.Drawing.Size(560, 500);
            this.pnlAccountCard.TabIndex = 2;
            // 
            // lblProfRoleValue
            // 
            this.lblProfRoleValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblProfRoleValue.Location = new System.Drawing.Point(290, 160);
            this.lblProfRoleValue.Name = "lblProfRoleValue";
            this.lblProfRoleValue.Size = new System.Drawing.Size(250, 20);
            this.lblProfRoleValue.TabIndex = 9;
            this.lblProfRoleValue.Tag = "cyan";
            this.lblProfRoleValue.Text = "Mechanic";
            // 
            // txtProfPhone
            // 
            this.txtProfPhone.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtProfPhone.Location = new System.Drawing.Point(20, 156);
            this.txtProfPhone.MaxLength = 11;
            this.txtProfPhone.Name = "txtProfPhone";
            this.txtProfPhone.Size = new System.Drawing.Size(250, 31);
            this.txtProfPhone.TabIndex = 2;
            // 
            // txtProfEmail
            // 
            this.txtProfEmail.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtProfEmail.Location = new System.Drawing.Point(290, 94);
            this.txtProfEmail.MaxLength = 150;
            this.txtProfEmail.Name = "txtProfEmail";
            this.txtProfEmail.Size = new System.Drawing.Size(250, 31);
            this.txtProfEmail.TabIndex = 5;
            // 
            // lblProfEmailCaption
            // 
            this.lblProfEmailCaption.AutoSize = true;
            this.lblProfEmailCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblProfEmailCaption.Location = new System.Drawing.Point(290, 76);
            this.lblProfEmailCaption.Name = "lblProfEmailCaption";
            this.lblProfEmailCaption.Size = new System.Drawing.Size(201, 17);
            this.lblProfEmailCaption.TabIndex = 4;
            this.lblProfEmailCaption.Tag = "muted";
            this.lblProfEmailCaption.Text = "EMAIL (CANNOT BE CHANGED)";
            // 
            // txtProfName
            // 
            this.txtProfName.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtProfName.Location = new System.Drawing.Point(20, 94);
            this.txtProfName.MaxLength = 100;
            this.txtProfName.Name = "txtProfName";
            this.txtProfName.Size = new System.Drawing.Size(250, 31);
            this.txtProfName.TabIndex = 1;
            // 
            // lblProfNameCaption
            // 
            this.lblProfNameCaption.AutoSize = true;
            this.lblProfNameCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblProfNameCaption.Location = new System.Drawing.Point(20, 76);
            this.lblProfNameCaption.Name = "lblProfNameCaption";
            this.lblProfNameCaption.Size = new System.Drawing.Size(80, 17);
            this.lblProfNameCaption.TabIndex = 2;
            this.lblProfNameCaption.Tag = "muted";
            this.lblProfNameCaption.Text = "FULL NAME";
            // 
            // lblAccountHint
            // 
            this.lblAccountHint.AutoSize = true;
            this.lblAccountHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAccountHint.Location = new System.Drawing.Point(20, 40);
            this.lblAccountHint.Name = "lblAccountHint";
            this.lblAccountHint.Size = new System.Drawing.Size(297, 20);
            this.lblAccountHint.TabIndex = 1;
            this.lblAccountHint.Tag = "muted";
            this.lblAccountHint.Text = "Update your contact details and availability";
            // 
            // lblAccountTitle
            // 
            this.lblAccountTitle.AutoSize = true;
            this.lblAccountTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAccountTitle.Location = new System.Drawing.Point(20, 16);
            this.lblAccountTitle.Name = "lblAccountTitle";
            this.lblAccountTitle.Size = new System.Drawing.Size(150, 25);
            this.lblAccountTitle.TabIndex = 0;
            this.lblAccountTitle.Text = "Account Details";
            // 
            // pnlPasswordCard
            // 
            this.pnlPasswordCard.Controls.Add(this.btnUpdatePassword);
            this.pnlPasswordCard.Controls.Add(this.lblPasswordMessage);
            this.pnlPasswordCard.Controls.Add(this.chkShowPw);
            this.pnlPasswordCard.Controls.Add(this.txtConfirmPw);
            this.pnlPasswordCard.Controls.Add(this.lblConfirmPwCaption);
            this.pnlPasswordCard.Controls.Add(this.txtNewPw);
            this.pnlPasswordCard.Controls.Add(this.lblNewPwCaption);
            this.pnlPasswordCard.Controls.Add(this.txtCurrentPw);
            this.pnlPasswordCard.Controls.Add(this.lblCurrentPwCaption);
            this.pnlPasswordCard.Controls.Add(this.lblPasswordHint);
            this.pnlPasswordCard.Controls.Add(this.lblPasswordTitle);
            this.pnlPasswordCard.Location = new System.Drawing.Point(600, 20);
            this.pnlPasswordCard.Name = "pnlPasswordCard";
            this.pnlPasswordCard.Size = new System.Drawing.Size(336, 390);
            this.pnlPasswordCard.TabIndex = 3;
            // 
            // btnUpdatePassword
            // 
            this.btnUpdatePassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdatePassword.Location = new System.Drawing.Point(20, 334);
            this.btnUpdatePassword.Name = "btnUpdatePassword";
            this.btnUpdatePassword.Size = new System.Drawing.Size(296, 36);
            this.btnUpdatePassword.TabIndex = 5;
            this.btnUpdatePassword.Text = "Update Password";
            this.btnUpdatePassword.UseVisualStyleBackColor = true;
            // 
            // lblProfSpecCaption
            // 
            this.lblProfSpecCaption.AutoSize = true;
            this.lblProfSpecCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblProfSpecCaption.Location = new System.Drawing.Point(20, 262);
            this.lblProfSpecCaption.Name = "lblProfSpecCaption";
            this.lblProfSpecCaption.Size = new System.Drawing.Size(215, 17);
            this.lblProfSpecCaption.TabIndex = 13;
            this.lblProfSpecCaption.Tag = "muted";
            this.lblProfSpecCaption.Text = "SPECIALIZATION (SET BY ADMIN)";
            // 
            // txtProfSpec
            // 
            this.txtProfSpec.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtProfSpec.Location = new System.Drawing.Point(20, 280);
            this.txtProfSpec.MaxLength = 100;
            this.txtProfSpec.Name = "txtProfSpec";
            this.txtProfSpec.Size = new System.Drawing.Size(250, 31);
            this.txtProfSpec.TabIndex = 14;
            // 
            // txtProfExp
            // 
            this.txtProfExp.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtProfExp.Location = new System.Drawing.Point(290, 280);
            this.txtProfExp.MaxLength = 100;
            this.txtProfExp.Name = "txtProfExp";
            this.txtProfExp.Size = new System.Drawing.Size(250, 31);
            this.txtProfExp.TabIndex = 16;
            // 
            // lblProfExpCaption
            // 
            this.lblProfExpCaption.AutoSize = true;
            this.lblProfExpCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblProfExpCaption.Location = new System.Drawing.Point(290, 262);
            this.lblProfExpCaption.Name = "lblProfExpCaption";
            this.lblProfExpCaption.Size = new System.Drawing.Size(188, 17);
            this.lblProfExpCaption.TabIndex = 15;
            this.lblProfExpCaption.Tag = "muted";
            this.lblProfExpCaption.Text = "EXPERIENCE (SET BY ADMIN)";
            // 
            // lblAvailCaption
            // 
            this.lblAvailCaption.AutoSize = true;
            this.lblAvailCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblAvailCaption.Location = new System.Drawing.Point(20, 324);
            this.lblAvailCaption.Name = "lblAvailCaption";
            this.lblAvailCaption.Size = new System.Drawing.Size(92, 17);
            this.lblAvailCaption.TabIndex = 17;
            this.lblAvailCaption.Tag = "muted";
            this.lblAvailCaption.Text = "AVAILABILITY";
            // 
            // cmbAvailability
            // 
            this.cmbAvailability.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.cmbAvailability.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbAvailability.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAvailability.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbAvailability.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmbAvailability.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(232)))), ((int)(((byte)(235)))));
            this.cmbAvailability.FormattingEnabled = true;
            this.cmbAvailability.ItemHeight = 21;
            this.cmbAvailability.Location = new System.Drawing.Point(20, 342);
            this.cmbAvailability.Name = "cmbAvailability";
            this.cmbAvailability.Size = new System.Drawing.Size(250, 27);
            this.cmbAvailability.TabIndex = 4;
            // 
            // lblSlotInfo
            // 
            this.lblSlotInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSlotInfo.Location = new System.Drawing.Point(290, 346);
            this.lblSlotInfo.Name = "lblSlotInfo";
            this.lblSlotInfo.Size = new System.Drawing.Size(250, 20);
            this.lblSlotInfo.TabIndex = 19;
            this.lblSlotInfo.Tag = "cyan";
            this.lblSlotInfo.Text = "Active jobs: 0 of 3";
            // 
            // pnlHistoryDetail
            // 
            this.pnlHistoryDetail.Controls.Add(this.dgvHistoryParts);
            this.pnlHistoryDetail.Controls.Add(this.lblHistPartsCaption);
            this.pnlHistoryDetail.Controls.Add(this.cardHistValue);
            this.pnlHistoryDetail.Controls.Add(this.cardHistAwaiting);
            this.pnlHistoryDetail.Controls.Add(this.cardHistPaid);
            this.pnlHistoryDetail.Controls.Add(this.cardHistJobs);
            this.pnlHistoryDetail.Controls.Add(this.lblSummaryTitle);
            this.pnlHistoryDetail.Location = new System.Drawing.Point(600, 20);
            this.pnlHistoryDetail.Name = "pnlHistoryDetail";
            this.pnlHistoryDetail.Size = new System.Drawing.Size(336, 542);
            this.pnlHistoryDetail.TabIndex = 3;
            // 
            // lblSummaryTitle
            // 
            this.lblSummaryTitle.AutoSize = true;
            this.lblSummaryTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSummaryTitle.Location = new System.Drawing.Point(20, 16);
            this.lblSummaryTitle.Name = "lblSummaryTitle";
            this.lblSummaryTitle.Size = new System.Drawing.Size(152, 25);
            this.lblSummaryTitle.TabIndex = 0;
            this.lblSummaryTitle.Text = "Work Summary";
            // 
            // dgvHistory
            // 
            this.dgvHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistory.Location = new System.Drawing.Point(1, 48);
            this.dgvHistory.Name = "dgvHistory";
            this.dgvHistory.RowHeadersWidth = 51;
            this.dgvHistory.RowTemplate.Height = 27;
            this.dgvHistory.Size = new System.Drawing.Size(558, 493);
            this.dgvHistory.TabIndex = 2;
            // 
            // lblHistoryCount
            // 
            this.lblHistoryCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHistoryCount.Location = new System.Drawing.Point(444, 17);
            this.lblHistoryCount.Name = "lblHistoryCount";
            this.lblHistoryCount.Size = new System.Drawing.Size(100, 20);
            this.lblHistoryCount.TabIndex = 1;
            this.lblHistoryCount.Tag = "muted";
            this.lblHistoryCount.Text = "0 jobs";
            this.lblHistoryCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblHistoryListTitle
            // 
            this.lblHistoryListTitle.AutoSize = true;
            this.lblHistoryListTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblHistoryListTitle.Location = new System.Drawing.Point(16, 14);
            this.lblHistoryListTitle.Name = "lblHistoryListTitle";
            this.lblHistoryListTitle.Size = new System.Drawing.Size(130, 25);
            this.lblHistoryListTitle.TabIndex = 0;
            this.lblHistoryListTitle.Text = "Finished Jobs";
            // 
            // pnlHistoryList
            // 
            this.pnlHistoryList.Controls.Add(this.dgvHistory);
            this.pnlHistoryList.Controls.Add(this.lblHistoryCount);
            this.pnlHistoryList.Controls.Add(this.lblHistoryListTitle);
            this.pnlHistoryList.Location = new System.Drawing.Point(24, 20);
            this.pnlHistoryList.Name = "pnlHistoryList";
            this.pnlHistoryList.Size = new System.Drawing.Size(560, 542);
            this.pnlHistoryList.TabIndex = 2;
            // 
            // cardHistJobs
            // 
            this.cardHistJobs.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.cardHistJobs.Caption = "";
            this.cardHistJobs.Location = new System.Drawing.Point(20, 52);
            this.cardHistJobs.Name = "cardHistJobs";
            this.cardHistJobs.Size = new System.Drawing.Size(140, 92);
            this.cardHistJobs.TabIndex = 1;
            this.cardHistJobs.Title = "TITLE";
            this.cardHistJobs.Value = "0";
            // 
            // cardHistPaid
            // 
            this.cardHistPaid.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.cardHistPaid.Caption = "";
            this.cardHistPaid.Location = new System.Drawing.Point(176, 52);
            this.cardHistPaid.Name = "cardHistPaid";
            this.cardHistPaid.Size = new System.Drawing.Size(140, 92);
            this.cardHistPaid.TabIndex = 2;
            this.cardHistPaid.Title = "TITLE";
            this.cardHistPaid.Value = "0";
            // 
            // cardHistValue
            // 
            this.cardHistValue.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.cardHistValue.Caption = "";
            this.cardHistValue.Location = new System.Drawing.Point(176, 156);
            this.cardHistValue.Name = "cardHistValue";
            this.cardHistValue.Size = new System.Drawing.Size(140, 92);
            this.cardHistValue.TabIndex = 4;
            this.cardHistValue.Title = "TITLE";
            this.cardHistValue.Value = "0";
            // 
            // cardHistAwaiting
            // 
            this.cardHistAwaiting.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.cardHistAwaiting.Caption = "";
            this.cardHistAwaiting.Location = new System.Drawing.Point(20, 156);
            this.cardHistAwaiting.Name = "cardHistAwaiting";
            this.cardHistAwaiting.Size = new System.Drawing.Size(140, 92);
            this.cardHistAwaiting.TabIndex = 3;
            this.cardHistAwaiting.Title = "TITLE";
            this.cardHistAwaiting.Value = "0";
            // 
            // lblHistPartsCaption
            // 
            this.lblHistPartsCaption.AutoSize = true;
            this.lblHistPartsCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblHistPartsCaption.Location = new System.Drawing.Point(20, 268);
            this.lblHistPartsCaption.Name = "lblHistPartsCaption";
            this.lblHistPartsCaption.Size = new System.Drawing.Size(164, 17);
            this.lblHistPartsCaption.TabIndex = 5;
            this.lblHistPartsCaption.Tag = "muted";
            this.lblHistPartsCaption.Text = "PARTS ON SELECTED JOB";
            // 
            // dgvHistoryParts
            // 
            this.dgvHistoryParts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistoryParts.Location = new System.Drawing.Point(20, 288);
            this.dgvHistoryParts.Name = "dgvHistoryParts";
            this.dgvHistoryParts.RowHeadersWidth = 51;
            this.dgvHistoryParts.RowTemplate.Height = 27;
            this.dgvHistoryParts.Size = new System.Drawing.Size(296, 230);
            this.dgvHistoryParts.TabIndex = 6;
            // 
            // MechanicForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1178, 672);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "MechanicForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AutoCare | Mechanic Dashboard";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlUser.ResumeLayout(false);
            this.pnlUser.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlOverview.ResumeLayout(false);
            this.pnlOverview.PerformLayout();
            this.pnlJobs.ResumeLayout(false);
            this.pnlHistory.ResumeLayout(false);
            this.pnlProfile.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picBrand)).EndInit();
            this.pnlQuick.ResumeLayout(false);
            this.pnlQuick.PerformLayout();
            this.pnlJobFilter.ResumeLayout(false);
            this.pnlJobFilter.PerformLayout();
            this.pnlJobList.ResumeLayout(false);
            this.pnlJobList.PerformLayout();
            this.pnlJobDetail.ResumeLayout(false);
            this.pnlJobDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJobs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJobParts)).EndInit();
            this.pnlAccountCard.ResumeLayout(false);
            this.pnlAccountCard.PerformLayout();
            this.pnlPasswordCard.ResumeLayout(false);
            this.pnlPasswordCard.PerformLayout();
            this.pnlHistoryDetail.ResumeLayout(false);
            this.pnlHistoryDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
            this.pnlHistoryList.ResumeLayout(false);
            this.pnlHistoryList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistoryParts)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlUser;
        private System.Windows.Forms.Panel pnlSidebarLine;
        private System.Windows.Forms.Panel pnlUserLine;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlStatus;
        private System.Windows.Forms.Panel pnlOverview;
        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Panel pnlTopLine;
        private System.Windows.Forms.Panel pnlJobs;
        private System.Windows.Forms.Panel pnlHistory;
        private System.Windows.Forms.Panel pnlProfile;
        private Helpers.FlatButton btnSignOut;
        private Helpers.NavButton btnMenuProfile;
        private Helpers.NavButton btnMenuHistory;
        private Helpers.NavButton btnMenuJobs;
        private Helpers.NavButton btnMenuOverview;
        private System.Windows.Forms.Label lblWorkspace;
        private System.Windows.Forms.Label lblUserEmail;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.PictureBox picBrand;
        private System.Windows.Forms.Panel pnlBrandLine;
        private Helpers.FlatButton btnChangePassword;
        private System.Windows.Forms.Label lblPageSubtitle;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblStatus;
        private Helpers.StatCard cardSlots;
        private Helpers.StatCard cardParts;
        private Helpers.StatCard cardAwaiting;
        private Helpers.StatCard cardCompleted;
        private Helpers.StatCard cardProgress;
        private Helpers.StatCard cardAssigned;
        private System.Windows.Forms.FlowLayoutPanel flowJobs;
        private System.Windows.Forms.Label lblRecentTitle;
        private Helpers.CardPanel pnlQuick;
        private Helpers.FlatButton btnQuickHistory;
        private Helpers.FlatButton btnQuickJobs;
        private Helpers.FlatButton btnQuickStart;
        private System.Windows.Forms.Label lblQuick;
        private Helpers.CardPanel pnlJobDetail;
        private Helpers.CardPanel pnlJobList;
        private Helpers.CardPanel pnlJobFilter;
        private System.Windows.Forms.Label lblJobSearchCaption;
        private System.Windows.Forms.TextBox txtJobSearch;
        private System.Windows.Forms.Label lblJobStatusCaption;
        private Helpers.DarkComboBox cmbJobFilter;
        private Helpers.FlatButton btnSearchJob;
        private Helpers.FlatButton btnResetJob;
        private System.Windows.Forms.Label lblJobListTitle;
        private System.Windows.Forms.Label lblJobCount;
        private System.Windows.Forms.DataGridView dgvJobs;
        private System.Windows.Forms.Label lblNoJobs;
        private System.Windows.Forms.Label lblJobDetailTitle;
        private System.Windows.Forms.Label lblJobInfo;
        private System.Windows.Forms.Label lblJobTag;
        private System.Windows.Forms.Label lblJobName;
        private System.Windows.Forms.DataGridView dgvJobParts;
        private System.Windows.Forms.Label lblPartsCaption;
        private Helpers.DarkComboBox cmbQty;
        private Helpers.DarkComboBox cmbPart;
        private System.Windows.Forms.Label lblAddPartCaption;
        private Helpers.FlatButton btnStartJob;
        private System.Windows.Forms.Label lblJobMessage;
        private Helpers.FlatButton btnAddPart;
        private Helpers.FlatButton btnCompleteJob;
        private Helpers.CardPanel pnlAccountCard;
        private Helpers.FlatButton btnResetProfile;
        private Helpers.FlatButton btnSaveProfile;
        private System.Windows.Forms.Label lblProfileMessage;
        private System.Windows.Forms.TextBox txtProfAddress;
        private System.Windows.Forms.Label lblProfAddressCaption;
        private System.Windows.Forms.Label lblProfRoleValue;
        private System.Windows.Forms.Label lblProfRoleCaption;
        private System.Windows.Forms.TextBox txtProfPhone;
        private System.Windows.Forms.Label lblProfPhoneCaption;
        private System.Windows.Forms.TextBox txtProfEmail;
        private System.Windows.Forms.Label lblProfEmailCaption;
        private System.Windows.Forms.TextBox txtProfName;
        private System.Windows.Forms.Label lblProfNameCaption;
        private System.Windows.Forms.Label lblAccountHint;
        private System.Windows.Forms.Label lblAccountTitle;
        private Helpers.CardPanel pnlPasswordCard;
        private Helpers.FlatButton btnUpdatePassword;
        private System.Windows.Forms.Label lblPasswordMessage;
        private System.Windows.Forms.CheckBox chkShowPw;
        private System.Windows.Forms.TextBox txtConfirmPw;
        private System.Windows.Forms.Label lblConfirmPwCaption;
        private System.Windows.Forms.TextBox txtNewPw;
        private System.Windows.Forms.Label lblNewPwCaption;
        private System.Windows.Forms.TextBox txtCurrentPw;
        private System.Windows.Forms.Label lblCurrentPwCaption;
        private System.Windows.Forms.Label lblPasswordHint;
        private System.Windows.Forms.Label lblPasswordTitle;
        private System.Windows.Forms.TextBox txtProfSpec;
        private System.Windows.Forms.Label lblProfSpecCaption;
        private System.Windows.Forms.Label lblSlotInfo;
        private Helpers.DarkComboBox cmbAvailability;
        private System.Windows.Forms.Label lblAvailCaption;
        private System.Windows.Forms.TextBox txtProfExp;
        private System.Windows.Forms.Label lblProfExpCaption;
        private Helpers.CardPanel pnlHistoryDetail;
        private System.Windows.Forms.Label lblSummaryTitle;
        private Helpers.CardPanel pnlHistoryList;
        private System.Windows.Forms.DataGridView dgvHistory;
        private System.Windows.Forms.Label lblHistoryCount;
        private System.Windows.Forms.Label lblHistoryListTitle;
        private Helpers.StatCard cardHistValue;
        private Helpers.StatCard cardHistAwaiting;
        private Helpers.StatCard cardHistPaid;
        private Helpers.StatCard cardHistJobs;
        private System.Windows.Forms.DataGridView dgvHistoryParts;
        private System.Windows.Forms.Label lblHistPartsCaption;
    }
}
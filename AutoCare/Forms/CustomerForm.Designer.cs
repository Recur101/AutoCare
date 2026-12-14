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
            this.btnMenuProfile = new AutoCare.Helpers.NavButton();
            this.btnMenuHistory = new AutoCare.Helpers.NavButton();
            this.btnMenuTrack = new AutoCare.Helpers.NavButton();
            this.btnMenuRequest = new AutoCare.Helpers.NavButton();
            this.btnMenuVehicles = new AutoCare.Helpers.NavButton();
            this.btnMenuOverview = new AutoCare.Helpers.NavButton();
            this.pnlBrandLine = new System.Windows.Forms.Panel();
            this.lblWorkspace = new System.Windows.Forms.Label();
            this.picBrand = new System.Windows.Forms.PictureBox();
            this.pnlUser = new System.Windows.Forms.Panel();
            this.btnSignOut = new AutoCare.Helpers.FlatButton();
            this.lblUserEmail = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.pnlUserLine = new System.Windows.Forms.Panel();
            this.pnlSidebarLine = new System.Windows.Forms.Panel();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlTrack = new System.Windows.Forms.Panel();
            this.pnlTrackDetail = new AutoCare.Helpers.CardPanel();
            this.btnCancelRequest = new AutoCare.Helpers.FlatButton();
            this.lblTrackMessage = new System.Windows.Forms.Label();
            this.lblTrackInfo = new System.Windows.Forms.Label();
            this.statusTracker = new AutoCare.Helpers.StatusTracker();
            this.lblTrackJobTag = new System.Windows.Forms.Label();
            this.lblTrackJobName = new System.Windows.Forms.Label();
            this.lblTrackDetailTitle = new System.Windows.Forms.Label();
            this.pnlTrackList = new AutoCare.Helpers.CardPanel();
            this.lblNoJobs = new System.Windows.Forms.Label();
            this.dgvTrack = new System.Windows.Forms.DataGridView();
            this.lblTrackCount = new System.Windows.Forms.Label();
            this.lblTrackListTitle = new System.Windows.Forms.Label();
            this.pnlTrackFilter = new AutoCare.Helpers.CardPanel();
            this.btnResetTrack = new AutoCare.Helpers.FlatButton();
            this.btnSearchTrack = new AutoCare.Helpers.FlatButton();
            this.cmbTrackFilter = new AutoCare.Helpers.DarkComboBox();
            this.lblTrackStatusCaption = new System.Windows.Forms.Label();
            this.txtTrackSearch = new System.Windows.Forms.TextBox();
            this.lblTrackSearchCaption = new System.Windows.Forms.Label();
            this.pnlRequest = new System.Windows.Forms.Panel();
            this.pnlRequestForm = new AutoCare.Helpers.CardPanel();
            this.btnClearRequest = new AutoCare.Helpers.FlatButton();
            this.btnSubmitRequest = new AutoCare.Helpers.FlatButton();
            this.lblRequestMessage = new System.Windows.Forms.Label();
            this.lblEstimate = new System.Windows.Forms.Label();
            this.lblEstimateCaption = new System.Windows.Forms.Label();
            this.txtProblem = new System.Windows.Forms.TextBox();
            this.lblProblemCaption = new System.Windows.Forms.Label();
            this.cmbRequestVehicle = new AutoCare.Helpers.DarkComboBox();
            this.lblVehicleCaption = new System.Windows.Forms.Label();
            this.lblSelectedPrice = new System.Windows.Forms.Label();
            this.lblSelectedService = new System.Windows.Forms.Label();
            this.lblSelectedCaption = new System.Windows.Forms.Label();
            this.lblRequestFormHint = new System.Windows.Forms.Label();
            this.lblRequestFormTitle = new System.Windows.Forms.Label();
            this.pnlServiceList = new AutoCare.Helpers.CardPanel();
            this.dgvServices = new System.Windows.Forms.DataGridView();
            this.lblServiceCount = new System.Windows.Forms.Label();
            this.lblServiceListTitle = new System.Windows.Forms.Label();
            this.pnlOverview = new System.Windows.Forms.Panel();
            this.flowJobs = new System.Windows.Forms.FlowLayoutPanel();
            this.lblRecentTitle = new System.Windows.Forms.Label();
            this.pnlQuick = new AutoCare.Helpers.CardPanel();
            this.btnQuickTrack = new AutoCare.Helpers.FlatButton();
            this.btnQuickRequest = new AutoCare.Helpers.FlatButton();
            this.btnQuickAddVehicle = new AutoCare.Helpers.FlatButton();
            this.lblQuick = new System.Windows.Forms.Label();
            this.cardPaid = new AutoCare.Helpers.StatCard();
            this.cardDue = new AutoCare.Helpers.StatCard();
            this.cardCompleted = new AutoCare.Helpers.StatCard();
            this.cardActive = new AutoCare.Helpers.StatCard();
            this.cardPending = new AutoCare.Helpers.StatCard();
            this.cardVehicles = new AutoCare.Helpers.StatCard();
            this.pnlVehicles = new System.Windows.Forms.Panel();
            this.pnlVehicleFilter = new AutoCare.Helpers.CardPanel();
            this.lblSearchCaption = new System.Windows.Forms.Label();
            this.txtVehicleSearch = new System.Windows.Forms.TextBox();
            this.lblTypeCaption = new System.Windows.Forms.Label();
            this.cmbVehicleFilter = new AutoCare.Helpers.DarkComboBox();
            this.btnSearchVehicle = new AutoCare.Helpers.FlatButton();
            this.btnResetVehicle = new AutoCare.Helpers.FlatButton();
            this.pnlVehicleList = new AutoCare.Helpers.CardPanel();
            this.lblListTitle = new System.Windows.Forms.Label();
            this.lblVehicleCount = new System.Windows.Forms.Label();
            this.dgvVehicles = new System.Windows.Forms.DataGridView();
            this.lblNoVehicles = new System.Windows.Forms.Label();
            this.pnlVehicleForm = new AutoCare.Helpers.CardPanel();
            this.cmbYear = new AutoCare.Helpers.DarkComboBox();
            this.lblVehicleFormTitle = new System.Windows.Forms.Label();
            this.lblVehicleFormHint = new System.Windows.Forms.Label();
            this.lblReg = new System.Windows.Forms.Label();
            this.txtReg = new System.Windows.Forms.TextBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cmbType = new AutoCare.Helpers.DarkComboBox();
            this.lblBrand = new System.Windows.Forms.Label();
            this.txtBrand = new System.Windows.Forms.TextBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.lblYear = new System.Windows.Forms.Label();
            this.lblVehicleMessage = new System.Windows.Forms.Label();
            this.btnAddVehicle = new AutoCare.Helpers.FlatButton();
            this.btnUpdateVehicle = new AutoCare.Helpers.FlatButton();
            this.btnDeleteVehicle = new AutoCare.Helpers.FlatButton();
            this.btnClearVehicle = new AutoCare.Helpers.FlatButton();
            this.pnlHistory = new System.Windows.Forms.Panel();
            this.pnlProfile = new System.Windows.Forms.Panel();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.btnChangePassword = new AutoCare.Helpers.FlatButton();
            this.lblPageSubtitle = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.pnlTopLine = new System.Windows.Forms.Panel();
            this.pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBrand)).BeginInit();
            this.pnlUser.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlTrack.SuspendLayout();
            this.pnlTrackDetail.SuspendLayout();
            this.pnlTrackList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrack)).BeginInit();
            this.pnlTrackFilter.SuspendLayout();
            this.pnlRequest.SuspendLayout();
            this.pnlRequestForm.SuspendLayout();
            this.pnlServiceList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServices)).BeginInit();
            this.pnlOverview.SuspendLayout();
            this.pnlQuick.SuspendLayout();
            this.pnlVehicles.SuspendLayout();
            this.pnlVehicleFilter.SuspendLayout();
            this.pnlVehicleList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVehicles)).BeginInit();
            this.pnlVehicleForm.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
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
            this.pnlSidebar.Size = new System.Drawing.Size(220, 672);
            this.pnlSidebar.TabIndex = 0;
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
            this.lblWorkspace.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblWorkspace.Location = new System.Drawing.Point(0, 60);
            this.lblWorkspace.Name = "lblWorkspace";
            this.lblWorkspace.Size = new System.Drawing.Size(219, 16);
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
            this.pnlUser.Location = new System.Drawing.Point(0, 554);
            this.pnlUser.Name = "pnlUser";
            this.pnlUser.Size = new System.Drawing.Size(219, 118);
            this.pnlUser.TabIndex = 1;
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
            this.pnlSidebarLine.Size = new System.Drawing.Size(1, 672);
            this.pnlSidebarLine.TabIndex = 0;
            this.pnlSidebarLine.Tag = "line";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.pnlTrack);
            this.pnlMain.Controls.Add(this.pnlRequest);
            this.pnlMain.Controls.Add(this.pnlOverview);
            this.pnlMain.Controls.Add(this.pnlVehicles);
            this.pnlMain.Controls.Add(this.pnlHistory);
            this.pnlMain.Controls.Add(this.pnlProfile);
            this.pnlMain.Controls.Add(this.pnlStatus);
            this.pnlMain.Controls.Add(this.pnlTopBar);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(220, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(958, 672);
            this.pnlMain.TabIndex = 1;
            this.pnlMain.Tag = "bg";
            // 
            // pnlTrack
            // 
            this.pnlTrack.Controls.Add(this.pnlTrackDetail);
            this.pnlTrack.Controls.Add(this.pnlTrackList);
            this.pnlTrack.Controls.Add(this.pnlTrackFilter);
            this.pnlTrack.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTrack.Location = new System.Drawing.Point(0, 72);
            this.pnlTrack.Name = "pnlTrack";
            this.pnlTrack.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.pnlTrack.Size = new System.Drawing.Size(958, 574);
            this.pnlTrack.TabIndex = 5;
            this.pnlTrack.Tag = "bg";
            // 
            // pnlTrackDetail
            // 
            this.pnlTrackDetail.Controls.Add(this.btnCancelRequest);
            this.pnlTrackDetail.Controls.Add(this.lblTrackMessage);
            this.pnlTrackDetail.Controls.Add(this.lblTrackInfo);
            this.pnlTrackDetail.Controls.Add(this.statusTracker);
            this.pnlTrackDetail.Controls.Add(this.lblTrackJobTag);
            this.pnlTrackDetail.Controls.Add(this.lblTrackJobName);
            this.pnlTrackDetail.Controls.Add(this.lblTrackDetailTitle);
            this.pnlTrackDetail.Location = new System.Drawing.Point(600, 100);
            this.pnlTrackDetail.Name = "pnlTrackDetail";
            this.pnlTrackDetail.Size = new System.Drawing.Size(336, 462);
            this.pnlTrackDetail.TabIndex = 2;
            // 
            // btnCancelRequest
            // 
            this.btnCancelRequest.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCancelRequest.Location = new System.Drawing.Point(20, 406);
            this.btnCancelRequest.Name = "btnCancelRequest";
            this.btnCancelRequest.Size = new System.Drawing.Size(296, 36);
            this.btnCancelRequest.TabIndex = 1;
            this.btnCancelRequest.Tag = "dangeroutline";
            this.btnCancelRequest.Text = "Cancel Request";
            this.btnCancelRequest.UseVisualStyleBackColor = true;
            // 
            // lblTrackMessage
            // 
            this.lblTrackMessage.Location = new System.Drawing.Point(20, 370);
            this.lblTrackMessage.Name = "lblTrackMessage";
            this.lblTrackMessage.Size = new System.Drawing.Size(296, 30);
            this.lblTrackMessage.TabIndex = 5;
            this.lblTrackMessage.Tag = "error";
            // 
            // lblTrackInfo
            // 
            this.lblTrackInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTrackInfo.Location = new System.Drawing.Point(20, 302);
            this.lblTrackInfo.Name = "lblTrackInfo";
            this.lblTrackInfo.Size = new System.Drawing.Size(296, 58);
            this.lblTrackInfo.TabIndex = 4;
            // 
            // statusTracker
            // 
            this.statusTracker.Cancelled = false;
            this.statusTracker.CurrentStep = -1;
            this.statusTracker.Location = new System.Drawing.Point(20, 96);
            this.statusTracker.Name = "statusTracker";
            this.statusTracker.Size = new System.Drawing.Size(296, 200);
            this.statusTracker.TabIndex = 3;
            // 
            // lblTrackJobTag
            // 
            this.lblTrackJobTag.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTrackJobTag.Location = new System.Drawing.Point(20, 68);
            this.lblTrackJobTag.Name = "lblTrackJobTag";
            this.lblTrackJobTag.Size = new System.Drawing.Size(296, 18);
            this.lblTrackJobTag.TabIndex = 2;
            this.lblTrackJobTag.Tag = "cyan";
            // 
            // lblTrackJobName
            // 
            this.lblTrackJobName.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTrackJobName.Location = new System.Drawing.Point(20, 44);
            this.lblTrackJobName.Name = "lblTrackJobName";
            this.lblTrackJobName.Size = new System.Drawing.Size(296, 24);
            this.lblTrackJobName.TabIndex = 1;
            this.lblTrackJobName.Text = "No job selected";
            // 
            // lblTrackDetailTitle
            // 
            this.lblTrackDetailTitle.AutoSize = true;
            this.lblTrackDetailTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTrackDetailTitle.Location = new System.Drawing.Point(20, 16);
            this.lblTrackDetailTitle.Name = "lblTrackDetailTitle";
            this.lblTrackDetailTitle.Size = new System.Drawing.Size(127, 25);
            this.lblTrackDetailTitle.TabIndex = 0;
            this.lblTrackDetailTitle.Text = "Job Progress";
            // 
            // pnlTrackList
            // 
            this.pnlTrackList.Controls.Add(this.lblNoJobs);
            this.pnlTrackList.Controls.Add(this.dgvTrack);
            this.pnlTrackList.Controls.Add(this.lblTrackCount);
            this.pnlTrackList.Controls.Add(this.lblTrackListTitle);
            this.pnlTrackList.Location = new System.Drawing.Point(24, 100);
            this.pnlTrackList.Name = "pnlTrackList";
            this.pnlTrackList.Size = new System.Drawing.Size(560, 462);
            this.pnlTrackList.TabIndex = 1;
            // 
            // lblNoJobs
            // 
            this.lblNoJobs.Location = new System.Drawing.Point(16, 150);
            this.lblNoJobs.Name = "lblNoJobs";
            this.lblNoJobs.Size = new System.Drawing.Size(528, 60);
            this.lblNoJobs.TabIndex = 4;
            this.lblNoJobs.Tag = "muted";
            this.lblNoJobs.Text = "No repair jobs found.";
            this.lblNoJobs.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblNoJobs.Visible = false;
            // 
            // dgvTrack
            // 
            this.dgvTrack.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTrack.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTrack.Location = new System.Drawing.Point(1, 48);
            this.dgvTrack.Name = "dgvTrack";
            this.dgvTrack.RowHeadersWidth = 51;
            this.dgvTrack.RowTemplate.Height = 27;
            this.dgvTrack.Size = new System.Drawing.Size(558, 413);
            this.dgvTrack.TabIndex = 1;
            // 
            // lblTrackCount
            // 
            this.lblTrackCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTrackCount.Location = new System.Drawing.Point(444, 17);
            this.lblTrackCount.Name = "lblTrackCount";
            this.lblTrackCount.Size = new System.Drawing.Size(100, 20);
            this.lblTrackCount.TabIndex = 1;
            this.lblTrackCount.Tag = "muted";
            this.lblTrackCount.Text = "0 jobs";
            this.lblTrackCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTrackListTitle
            // 
            this.lblTrackListTitle.AutoSize = true;
            this.lblTrackListTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTrackListTitle.Location = new System.Drawing.Point(16, 14);
            this.lblTrackListTitle.Name = "lblTrackListTitle";
            this.lblTrackListTitle.Size = new System.Drawing.Size(147, 25);
            this.lblTrackListTitle.TabIndex = 0;
            this.lblTrackListTitle.Text = "My Repair Jobs";
            // 
            // pnlTrackFilter
            // 
            this.pnlTrackFilter.Controls.Add(this.btnResetTrack);
            this.pnlTrackFilter.Controls.Add(this.btnSearchTrack);
            this.pnlTrackFilter.Controls.Add(this.cmbTrackFilter);
            this.pnlTrackFilter.Controls.Add(this.lblTrackStatusCaption);
            this.pnlTrackFilter.Controls.Add(this.txtTrackSearch);
            this.pnlTrackFilter.Controls.Add(this.lblTrackSearchCaption);
            this.pnlTrackFilter.Location = new System.Drawing.Point(24, 20);
            this.pnlTrackFilter.Name = "pnlTrackFilter";
            this.pnlTrackFilter.Size = new System.Drawing.Size(912, 64);
            this.pnlTrackFilter.TabIndex = 0;
            // 
            // btnResetTrack
            // 
            this.btnResetTrack.Location = new System.Drawing.Point(620, 24);
            this.btnResetTrack.Name = "btnResetTrack";
            this.btnResetTrack.Size = new System.Drawing.Size(100, 30);
            this.btnResetTrack.TabIndex = 4;
            this.btnResetTrack.Tag = "secondary";
            this.btnResetTrack.Text = "Reset";
            this.btnResetTrack.UseVisualStyleBackColor = true;
            // 
            // btnSearchTrack
            // 
            this.btnSearchTrack.Location = new System.Drawing.Point(508, 24);
            this.btnSearchTrack.Name = "btnSearchTrack";
            this.btnSearchTrack.Size = new System.Drawing.Size(100, 30);
            this.btnSearchTrack.TabIndex = 3;
            this.btnSearchTrack.Text = "Search";
            this.btnSearchTrack.UseVisualStyleBackColor = true;
            // 
            // cmbTrackFilter
            // 
            this.cmbTrackFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.cmbTrackFilter.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbTrackFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTrackFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbTrackFilter.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmbTrackFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(232)))), ((int)(((byte)(235)))));
            this.cmbTrackFilter.FormattingEnabled = true;
            this.cmbTrackFilter.ItemHeight = 21;
            this.cmbTrackFilter.Location = new System.Drawing.Point(332, 26);
            this.cmbTrackFilter.Name = "cmbTrackFilter";
            this.cmbTrackFilter.Size = new System.Drawing.Size(160, 27);
            this.cmbTrackFilter.TabIndex = 2;
            // 
            // lblTrackStatusCaption
            // 
            this.lblTrackStatusCaption.AutoSize = true;
            this.lblTrackStatusCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblTrackStatusCaption.Location = new System.Drawing.Point(332, 8);
            this.lblTrackStatusCaption.Name = "lblTrackStatusCaption";
            this.lblTrackStatusCaption.Size = new System.Drawing.Size(54, 17);
            this.lblTrackStatusCaption.TabIndex = 2;
            this.lblTrackStatusCaption.Tag = "muted";
            this.lblTrackStatusCaption.Text = "STATUS";
            // 
            // txtTrackSearch
            // 
            this.txtTrackSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtTrackSearch.Location = new System.Drawing.Point(16, 26);
            this.txtTrackSearch.MaxLength = 50;
            this.txtTrackSearch.Name = "txtTrackSearch";
            this.txtTrackSearch.Size = new System.Drawing.Size(300, 31);
            this.txtTrackSearch.TabIndex = 1;
            // 
            // lblTrackSearchCaption
            // 
            this.lblTrackSearchCaption.AutoSize = true;
            this.lblTrackSearchCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblTrackSearchCaption.Location = new System.Drawing.Point(16, 8);
            this.lblTrackSearchCaption.Name = "lblTrackSearchCaption";
            this.lblTrackSearchCaption.Size = new System.Drawing.Size(57, 17);
            this.lblTrackSearchCaption.TabIndex = 0;
            this.lblTrackSearchCaption.Tag = "muted";
            this.lblTrackSearchCaption.Text = "SEARCH";
            // 
            // pnlRequest
            // 
            this.pnlRequest.Controls.Add(this.pnlRequestForm);
            this.pnlRequest.Controls.Add(this.pnlServiceList);
            this.pnlRequest.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRequest.Location = new System.Drawing.Point(0, 72);
            this.pnlRequest.Name = "pnlRequest";
            this.pnlRequest.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.pnlRequest.Size = new System.Drawing.Size(958, 574);
            this.pnlRequest.TabIndex = 4;
            this.pnlRequest.Tag = "bg";
            // 
            // pnlRequestForm
            // 
            this.pnlRequestForm.Controls.Add(this.btnClearRequest);
            this.pnlRequestForm.Controls.Add(this.btnSubmitRequest);
            this.pnlRequestForm.Controls.Add(this.lblRequestMessage);
            this.pnlRequestForm.Controls.Add(this.lblEstimate);
            this.pnlRequestForm.Controls.Add(this.lblEstimateCaption);
            this.pnlRequestForm.Controls.Add(this.txtProblem);
            this.pnlRequestForm.Controls.Add(this.lblProblemCaption);
            this.pnlRequestForm.Controls.Add(this.cmbRequestVehicle);
            this.pnlRequestForm.Controls.Add(this.lblVehicleCaption);
            this.pnlRequestForm.Controls.Add(this.lblSelectedPrice);
            this.pnlRequestForm.Controls.Add(this.lblSelectedService);
            this.pnlRequestForm.Controls.Add(this.lblSelectedCaption);
            this.pnlRequestForm.Controls.Add(this.lblRequestFormHint);
            this.pnlRequestForm.Controls.Add(this.lblRequestFormTitle);
            this.pnlRequestForm.Location = new System.Drawing.Point(600, 20);
            this.pnlRequestForm.Name = "pnlRequestForm";
            this.pnlRequestForm.Size = new System.Drawing.Size(336, 542);
            this.pnlRequestForm.TabIndex = 1;
            // 
            // btnClearRequest
            // 
            this.btnClearRequest.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClearRequest.Location = new System.Drawing.Point(222, 486);
            this.btnClearRequest.Name = "btnClearRequest";
            this.btnClearRequest.Size = new System.Drawing.Size(94, 36);
            this.btnClearRequest.TabIndex = 5;
            this.btnClearRequest.Tag = "secondary";
            this.btnClearRequest.Text = "Clear";
            this.btnClearRequest.UseVisualStyleBackColor = true;
            // 
            // btnSubmitRequest
            // 
            this.btnSubmitRequest.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSubmitRequest.Location = new System.Drawing.Point(20, 486);
            this.btnSubmitRequest.Name = "btnSubmitRequest";
            this.btnSubmitRequest.Size = new System.Drawing.Size(190, 36);
            this.btnSubmitRequest.TabIndex = 4;
            this.btnSubmitRequest.Text = "Submit Request";
            this.btnSubmitRequest.UseVisualStyleBackColor = true;
            // 
            // lblRequestMessage
            // 
            this.lblRequestMessage.Location = new System.Drawing.Point(20, 438);
            this.lblRequestMessage.Name = "lblRequestMessage";
            this.lblRequestMessage.Size = new System.Drawing.Size(296, 40);
            this.lblRequestMessage.TabIndex = 11;
            this.lblRequestMessage.Tag = "error";
            // 
            // lblEstimate
            // 
            this.lblEstimate.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblEstimate.Location = new System.Drawing.Point(20, 384);
            this.lblEstimate.Name = "lblEstimate";
            this.lblEstimate.Size = new System.Drawing.Size(296, 40);
            this.lblEstimate.TabIndex = 10;
            this.lblEstimate.Text = "Tk 0";
            this.lblEstimate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblEstimateCaption
            // 
            this.lblEstimateCaption.AutoSize = true;
            this.lblEstimateCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblEstimateCaption.Location = new System.Drawing.Point(20, 366);
            this.lblEstimateCaption.Name = "lblEstimateCaption";
            this.lblEstimateCaption.Size = new System.Drawing.Size(116, 17);
            this.lblEstimateCaption.TabIndex = 9;
            this.lblEstimateCaption.Tag = "muted";
            this.lblEstimateCaption.Text = "ESTIMATED COST";
            // 
            // txtProblem
            // 
            this.txtProblem.AcceptsReturn = true;
            this.txtProblem.Location = new System.Drawing.Point(20, 240);
            this.txtProblem.MaxLength = 500;
            this.txtProblem.Multiline = true;
            this.txtProblem.Name = "txtProblem";
            this.txtProblem.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtProblem.Size = new System.Drawing.Size(296, 110);
            this.txtProblem.TabIndex = 3;
            // 
            // lblProblemCaption
            // 
            this.lblProblemCaption.AutoSize = true;
            this.lblProblemCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblProblemCaption.Location = new System.Drawing.Point(20, 222);
            this.lblProblemCaption.Name = "lblProblemCaption";
            this.lblProblemCaption.Size = new System.Drawing.Size(236, 17);
            this.lblProblemCaption.TabIndex = 7;
            this.lblProblemCaption.Text = "PROBLEM DESCRIPTION (OPTIONAL)";
            // 
            // cmbRequestVehicle
            // 
            this.cmbRequestVehicle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.cmbRequestVehicle.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbRequestVehicle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRequestVehicle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbRequestVehicle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmbRequestVehicle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(232)))), ((int)(((byte)(235)))));
            this.cmbRequestVehicle.FormattingEnabled = true;
            this.cmbRequestVehicle.ItemHeight = 21;
            this.cmbRequestVehicle.Location = new System.Drawing.Point(20, 178);
            this.cmbRequestVehicle.Name = "cmbRequestVehicle";
            this.cmbRequestVehicle.Size = new System.Drawing.Size(296, 27);
            this.cmbRequestVehicle.TabIndex = 2;
            // 
            // lblVehicleCaption
            // 
            this.lblVehicleCaption.AutoSize = true;
            this.lblVehicleCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblVehicleCaption.Location = new System.Drawing.Point(20, 160);
            this.lblVehicleCaption.Name = "lblVehicleCaption";
            this.lblVehicleCaption.Size = new System.Drawing.Size(60, 17);
            this.lblVehicleCaption.TabIndex = 5;
            this.lblVehicleCaption.Text = "VEHICLE";
            // 
            // lblSelectedPrice
            // 
            this.lblSelectedPrice.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSelectedPrice.Location = new System.Drawing.Point(20, 122);
            this.lblSelectedPrice.Name = "lblSelectedPrice";
            this.lblSelectedPrice.Size = new System.Drawing.Size(296, 20);
            this.lblSelectedPrice.TabIndex = 4;
            this.lblSelectedPrice.Tag = "cyan";
            this.lblSelectedPrice.Text = "Estimated time: -";
            // 
            // lblSelectedService
            // 
            this.lblSelectedService.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSelectedService.Location = new System.Drawing.Point(20, 94);
            this.lblSelectedService.Name = "lblSelectedService";
            this.lblSelectedService.Size = new System.Drawing.Size(296, 28);
            this.lblSelectedService.TabIndex = 3;
            this.lblSelectedService.Tag = "cyan";
            this.lblSelectedService.Text = "No service selected";
            this.lblSelectedService.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSelectedCaption
            // 
            this.lblSelectedCaption.AutoSize = true;
            this.lblSelectedCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblSelectedCaption.Location = new System.Drawing.Point(20, 76);
            this.lblSelectedCaption.Name = "lblSelectedCaption";
            this.lblSelectedCaption.Size = new System.Drawing.Size(123, 17);
            this.lblSelectedCaption.TabIndex = 2;
            this.lblSelectedCaption.Tag = "muted";
            this.lblSelectedCaption.Text = "SELECTED SERVICE";
            // 
            // lblRequestFormHint
            // 
            this.lblRequestFormHint.AutoSize = true;
            this.lblRequestFormHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRequestFormHint.Location = new System.Drawing.Point(20, 40);
            this.lblRequestFormHint.Name = "lblRequestFormHint";
            this.lblRequestFormHint.Size = new System.Drawing.Size(266, 20);
            this.lblRequestFormHint.TabIndex = 1;
            this.lblRequestFormHint.Tag = "muted";
            this.lblRequestFormHint.Text = "Pick a service, then choose your vehicle";
            // 
            // lblRequestFormTitle
            // 
            this.lblRequestFormTitle.AutoSize = true;
            this.lblRequestFormTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblRequestFormTitle.Location = new System.Drawing.Point(20, 16);
            this.lblRequestFormTitle.Name = "lblRequestFormTitle";
            this.lblRequestFormTitle.Size = new System.Drawing.Size(197, 25);
            this.lblRequestFormTitle.TabIndex = 0;
            this.lblRequestFormTitle.Text = "New Service Request";
            // 
            // pnlServiceList
            // 
            this.pnlServiceList.Controls.Add(this.dgvServices);
            this.pnlServiceList.Controls.Add(this.lblServiceCount);
            this.pnlServiceList.Controls.Add(this.lblServiceListTitle);
            this.pnlServiceList.Location = new System.Drawing.Point(24, 20);
            this.pnlServiceList.Name = "pnlServiceList";
            this.pnlServiceList.Size = new System.Drawing.Size(560, 542);
            this.pnlServiceList.TabIndex = 0;
            // 
            // dgvServices
            // 
            this.dgvServices.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvServices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvServices.Location = new System.Drawing.Point(1, 48);
            this.dgvServices.Name = "dgvServices";
            this.dgvServices.RowHeadersWidth = 51;
            this.dgvServices.RowTemplate.Height = 27;
            this.dgvServices.Size = new System.Drawing.Size(558, 493);
            this.dgvServices.TabIndex = 2;
            // 
            // lblServiceCount
            // 
            this.lblServiceCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblServiceCount.Location = new System.Drawing.Point(444, 17);
            this.lblServiceCount.Name = "lblServiceCount";
            this.lblServiceCount.Size = new System.Drawing.Size(100, 20);
            this.lblServiceCount.TabIndex = 1;
            this.lblServiceCount.Tag = "muted";
            this.lblServiceCount.Text = "0 services";
            this.lblServiceCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblServiceListTitle
            // 
            this.lblServiceListTitle.AutoSize = true;
            this.lblServiceListTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblServiceListTitle.Location = new System.Drawing.Point(16, 14);
            this.lblServiceListTitle.Name = "lblServiceListTitle";
            this.lblServiceListTitle.Size = new System.Drawing.Size(169, 25);
            this.lblServiceListTitle.TabIndex = 0;
            this.lblServiceListTitle.Text = "Available Services";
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
            this.pnlOverview.Size = new System.Drawing.Size(958, 574);
            this.pnlOverview.TabIndex = 2;
            this.pnlOverview.Tag = "bg";
            // 
            // flowJobs
            // 
            this.flowJobs.AutoScroll = true;
            this.flowJobs.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowJobs.Location = new System.Drawing.Point(24, 346);
            this.flowJobs.Name = "flowJobs";
            this.flowJobs.Size = new System.Drawing.Size(912, 200);
            this.flowJobs.TabIndex = 13;
            this.flowJobs.Tag = "bg";
            this.flowJobs.WrapContents = false;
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
            // pnlVehicles
            // 
            this.pnlVehicles.Controls.Add(this.pnlVehicleFilter);
            this.pnlVehicles.Controls.Add(this.pnlVehicleList);
            this.pnlVehicles.Controls.Add(this.pnlVehicleForm);
            this.pnlVehicles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlVehicles.Location = new System.Drawing.Point(0, 72);
            this.pnlVehicles.Name = "pnlVehicles";
            this.pnlVehicles.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.pnlVehicles.Size = new System.Drawing.Size(958, 574);
            this.pnlVehicles.TabIndex = 3;
            this.pnlVehicles.Tag = "bg";
            // 
            // pnlVehicleFilter
            // 
            this.pnlVehicleFilter.Controls.Add(this.lblSearchCaption);
            this.pnlVehicleFilter.Controls.Add(this.txtVehicleSearch);
            this.pnlVehicleFilter.Controls.Add(this.lblTypeCaption);
            this.pnlVehicleFilter.Controls.Add(this.cmbVehicleFilter);
            this.pnlVehicleFilter.Controls.Add(this.btnSearchVehicle);
            this.pnlVehicleFilter.Controls.Add(this.btnResetVehicle);
            this.pnlVehicleFilter.Location = new System.Drawing.Point(0, 0);
            this.pnlVehicleFilter.Name = "pnlVehicleFilter";
            this.pnlVehicleFilter.Size = new System.Drawing.Size(942, 64);
            this.pnlVehicleFilter.TabIndex = 0;
            // 
            // lblSearchCaption
            // 
            this.lblSearchCaption.AutoSize = true;
            this.lblSearchCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblSearchCaption.Location = new System.Drawing.Point(16, 8);
            this.lblSearchCaption.Name = "lblSearchCaption";
            this.lblSearchCaption.Size = new System.Drawing.Size(57, 17);
            this.lblSearchCaption.TabIndex = 0;
            this.lblSearchCaption.Tag = "muted";
            this.lblSearchCaption.Text = "SEARCH";
            // 
            // txtVehicleSearch
            // 
            this.txtVehicleSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtVehicleSearch.Location = new System.Drawing.Point(16, 26);
            this.txtVehicleSearch.MaxLength = 50;
            this.txtVehicleSearch.Name = "txtVehicleSearch";
            this.txtVehicleSearch.Size = new System.Drawing.Size(300, 31);
            this.txtVehicleSearch.TabIndex = 1;
            this.txtVehicleSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtVehicleSearch_KeyDown);
            // 
            // lblTypeCaption
            // 
            this.lblTypeCaption.AutoSize = true;
            this.lblTypeCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblTypeCaption.Location = new System.Drawing.Point(332, 8);
            this.lblTypeCaption.Name = "lblTypeCaption";
            this.lblTypeCaption.Size = new System.Drawing.Size(39, 17);
            this.lblTypeCaption.TabIndex = 2;
            this.lblTypeCaption.Tag = "muted";
            this.lblTypeCaption.Text = "TYPE";
            // 
            // cmbVehicleFilter
            // 
            this.cmbVehicleFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.cmbVehicleFilter.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbVehicleFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVehicleFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbVehicleFilter.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmbVehicleFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(232)))), ((int)(((byte)(235)))));
            this.cmbVehicleFilter.FormattingEnabled = true;
            this.cmbVehicleFilter.ItemHeight = 21;
            this.cmbVehicleFilter.Location = new System.Drawing.Point(332, 26);
            this.cmbVehicleFilter.Name = "cmbVehicleFilter";
            this.cmbVehicleFilter.Size = new System.Drawing.Size(160, 27);
            this.cmbVehicleFilter.TabIndex = 3;
            // 
            // btnSearchVehicle
            // 
            this.btnSearchVehicle.Location = new System.Drawing.Point(508, 24);
            this.btnSearchVehicle.Name = "btnSearchVehicle";
            this.btnSearchVehicle.Size = new System.Drawing.Size(100, 30);
            this.btnSearchVehicle.TabIndex = 4;
            this.btnSearchVehicle.Text = "Search";
            this.btnSearchVehicle.UseVisualStyleBackColor = true;
            this.btnSearchVehicle.Click += new System.EventHandler(this.btnSearchVehicle_Click);
            // 
            // btnResetVehicle
            // 
            this.btnResetVehicle.Location = new System.Drawing.Point(620, 24);
            this.btnResetVehicle.Name = "btnResetVehicle";
            this.btnResetVehicle.Size = new System.Drawing.Size(100, 30);
            this.btnResetVehicle.TabIndex = 5;
            this.btnResetVehicle.Tag = "secondary";
            this.btnResetVehicle.Text = "Reset";
            this.btnResetVehicle.UseVisualStyleBackColor = true;
            this.btnResetVehicle.Click += new System.EventHandler(this.btnResetVehicle_Click);
            // 
            // pnlVehicleList
            // 
            this.pnlVehicleList.Controls.Add(this.lblListTitle);
            this.pnlVehicleList.Controls.Add(this.lblVehicleCount);
            this.pnlVehicleList.Controls.Add(this.dgvVehicles);
            this.pnlVehicleList.Controls.Add(this.lblNoVehicles);
            this.pnlVehicleList.Location = new System.Drawing.Point(15, 72);
            this.pnlVehicleList.Name = "pnlVehicleList";
            this.pnlVehicleList.Size = new System.Drawing.Size(560, 462);
            this.pnlVehicleList.TabIndex = 2;
            // 
            // lblListTitle
            // 
            this.lblListTitle.AutoSize = true;
            this.lblListTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblListTitle.Location = new System.Drawing.Point(16, 14);
            this.lblListTitle.Name = "lblListTitle";
            this.lblListTitle.Size = new System.Drawing.Size(181, 25);
            this.lblListTitle.TabIndex = 0;
            this.lblListTitle.Text = "Registered Vehicles";
            // 
            // lblVehicleCount
            // 
            this.lblVehicleCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblVehicleCount.Location = new System.Drawing.Point(444, 17);
            this.lblVehicleCount.Name = "lblVehicleCount";
            this.lblVehicleCount.Size = new System.Drawing.Size(100, 20);
            this.lblVehicleCount.TabIndex = 1;
            this.lblVehicleCount.Tag = "muted";
            this.lblVehicleCount.Text = "0 vehicles";
            this.lblVehicleCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dgvVehicles
            // 
            this.dgvVehicles.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvVehicles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVehicles.Location = new System.Drawing.Point(1, 48);
            this.dgvVehicles.Name = "dgvVehicles";
            this.dgvVehicles.RowHeadersWidth = 51;
            this.dgvVehicles.RowTemplate.Height = 27;
            this.dgvVehicles.Size = new System.Drawing.Size(558, 413);
            this.dgvVehicles.TabIndex = 2;
            this.dgvVehicles.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvVehicles_CellClick);
            this.dgvVehicles.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvVehicles_CellFormatting);
            // 
            // lblNoVehicles
            // 
            this.lblNoVehicles.Location = new System.Drawing.Point(16, 150);
            this.lblNoVehicles.Name = "lblNoVehicles";
            this.lblNoVehicles.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblNoVehicles.Size = new System.Drawing.Size(528, 60);
            this.lblNoVehicles.TabIndex = 3;
            this.lblNoVehicles.Tag = "muted";
            this.lblNoVehicles.Text = "No vehicles found. \r\nAdd one with the form on the right.";
            this.lblNoVehicles.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblNoVehicles.Visible = false;
            // 
            // pnlVehicleForm
            // 
            this.pnlVehicleForm.Controls.Add(this.cmbYear);
            this.pnlVehicleForm.Controls.Add(this.lblVehicleFormTitle);
            this.pnlVehicleForm.Controls.Add(this.lblVehicleFormHint);
            this.pnlVehicleForm.Controls.Add(this.lblReg);
            this.pnlVehicleForm.Controls.Add(this.txtReg);
            this.pnlVehicleForm.Controls.Add(this.lblType);
            this.pnlVehicleForm.Controls.Add(this.cmbType);
            this.pnlVehicleForm.Controls.Add(this.lblBrand);
            this.pnlVehicleForm.Controls.Add(this.txtBrand);
            this.pnlVehicleForm.Controls.Add(this.lblModel);
            this.pnlVehicleForm.Controls.Add(this.txtModel);
            this.pnlVehicleForm.Controls.Add(this.lblYear);
            this.pnlVehicleForm.Controls.Add(this.lblVehicleMessage);
            this.pnlVehicleForm.Controls.Add(this.btnAddVehicle);
            this.pnlVehicleForm.Controls.Add(this.btnUpdateVehicle);
            this.pnlVehicleForm.Controls.Add(this.btnDeleteVehicle);
            this.pnlVehicleForm.Controls.Add(this.btnClearVehicle);
            this.pnlVehicleForm.Location = new System.Drawing.Point(600, 73);
            this.pnlVehicleForm.Name = "pnlVehicleForm";
            this.pnlVehicleForm.Size = new System.Drawing.Size(336, 462);
            this.pnlVehicleForm.TabIndex = 1;
            // 
            // cmbYear
            // 
            this.cmbYear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.cmbYear.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbYear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbYear.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmbYear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(232)))), ((int)(((byte)(235)))));
            this.cmbYear.FormattingEnabled = true;
            this.cmbYear.ItemHeight = 21;
            this.cmbYear.Location = new System.Drawing.Point(20, 268);
            this.cmbYear.Name = "cmbYear";
            this.cmbYear.Size = new System.Drawing.Size(142, 27);
            this.cmbYear.TabIndex = 11;
            // 
            // lblVehicleFormTitle
            // 
            this.lblVehicleFormTitle.AutoSize = true;
            this.lblVehicleFormTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblVehicleFormTitle.Location = new System.Drawing.Point(20, 16);
            this.lblVehicleFormTitle.Name = "lblVehicleFormTitle";
            this.lblVehicleFormTitle.Size = new System.Drawing.Size(138, 25);
            this.lblVehicleFormTitle.TabIndex = 0;
            this.lblVehicleFormTitle.Text = "Vehicle Details";
            // 
            // lblVehicleFormHint
            // 
            this.lblVehicleFormHint.AutoSize = true;
            this.lblVehicleFormHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblVehicleFormHint.Location = new System.Drawing.Point(20, 40);
            this.lblVehicleFormHint.Name = "lblVehicleFormHint";
            this.lblVehicleFormHint.Size = new System.Drawing.Size(289, 20);
            this.lblVehicleFormHint.TabIndex = 1;
            this.lblVehicleFormHint.Tag = "muted";
            this.lblVehicleFormHint.Text = "Select a row to edit, or fill the form to add";
            // 
            // lblReg
            // 
            this.lblReg.AutoSize = true;
            this.lblReg.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblReg.Location = new System.Drawing.Point(20, 76);
            this.lblReg.Name = "lblReg";
            this.lblReg.Size = new System.Drawing.Size(157, 17);
            this.lblReg.TabIndex = 2;
            this.lblReg.Tag = "muted";
            this.lblReg.Text = "REGISTRATION NUMBER";
            // 
            // txtReg
            // 
            this.txtReg.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtReg.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtReg.Location = new System.Drawing.Point(20, 94);
            this.txtReg.MaxLength = 20;
            this.txtReg.Name = "txtReg";
            this.txtReg.Size = new System.Drawing.Size(296, 31);
            this.txtReg.TabIndex = 3;
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblType.Location = new System.Drawing.Point(20, 134);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(95, 17);
            this.lblType.TabIndex = 4;
            this.lblType.Tag = "muted";
            this.lblType.Text = "VEHICLE TYPE";
            // 
            // cmbType
            // 
            this.cmbType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.cmbType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbType.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmbType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(232)))), ((int)(((byte)(235)))));
            this.cmbType.FormattingEnabled = true;
            this.cmbType.ItemHeight = 21;
            this.cmbType.Location = new System.Drawing.Point(20, 152);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(296, 27);
            this.cmbType.TabIndex = 5;
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblBrand.Location = new System.Drawing.Point(20, 192);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(53, 17);
            this.lblBrand.TabIndex = 6;
            this.lblBrand.Text = "BRAND";
            // 
            // txtBrand
            // 
            this.txtBrand.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtBrand.Location = new System.Drawing.Point(20, 210);
            this.txtBrand.MaxLength = 50;
            this.txtBrand.Name = "txtBrand";
            this.txtBrand.Size = new System.Drawing.Size(142, 31);
            this.txtBrand.TabIndex = 7;
            // 
            // lblModel
            // 
            this.lblModel.AutoSize = true;
            this.lblModel.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblModel.Location = new System.Drawing.Point(174, 192);
            this.lblModel.Name = "lblModel";
            this.lblModel.Size = new System.Drawing.Size(54, 17);
            this.lblModel.TabIndex = 8;
            this.lblModel.Tag = "muted";
            this.lblModel.Text = "MODEL";
            // 
            // txtModel
            // 
            this.txtModel.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtModel.Location = new System.Drawing.Point(174, 210);
            this.txtModel.MaxLength = 50;
            this.txtModel.Name = "txtModel";
            this.txtModel.Size = new System.Drawing.Size(142, 31);
            this.txtModel.TabIndex = 9;
            // 
            // lblYear
            // 
            this.lblYear.AutoSize = true;
            this.lblYear.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblYear.Location = new System.Drawing.Point(20, 250);
            this.lblYear.Name = "lblYear";
            this.lblYear.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblYear.Size = new System.Drawing.Size(90, 17);
            this.lblYear.TabIndex = 10;
            this.lblYear.Tag = "muted";
            this.lblYear.Text = "MODEL YEAR";
            // 
            // lblVehicleMessage
            // 
            this.lblVehicleMessage.Location = new System.Drawing.Point(20, 312);
            this.lblVehicleMessage.Name = "lblVehicleMessage";
            this.lblVehicleMessage.Size = new System.Drawing.Size(296, 34);
            this.lblVehicleMessage.TabIndex = 12;
            this.lblVehicleMessage.Tag = "error";
            // 
            // btnAddVehicle
            // 
            this.btnAddVehicle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAddVehicle.Location = new System.Drawing.Point(20, 352);
            this.btnAddVehicle.Name = "btnAddVehicle";
            this.btnAddVehicle.Size = new System.Drawing.Size(142, 36);
            this.btnAddVehicle.TabIndex = 13;
            this.btnAddVehicle.Text = "Add Vehicle";
            this.btnAddVehicle.UseVisualStyleBackColor = true;
            this.btnAddVehicle.Click += new System.EventHandler(this.btnAddVehicle_Click);
            // 
            // btnUpdateVehicle
            // 
            this.btnUpdateVehicle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdateVehicle.Location = new System.Drawing.Point(174, 352);
            this.btnUpdateVehicle.Name = "btnUpdateVehicle";
            this.btnUpdateVehicle.Size = new System.Drawing.Size(142, 36);
            this.btnUpdateVehicle.TabIndex = 14;
            this.btnUpdateVehicle.Tag = "outline";
            this.btnUpdateVehicle.Text = "Update";
            this.btnUpdateVehicle.UseVisualStyleBackColor = true;
            this.btnUpdateVehicle.Click += new System.EventHandler(this.btnUpdateVehicle_Click);
            // 
            // btnDeleteVehicle
            // 
            this.btnDeleteVehicle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDeleteVehicle.Location = new System.Drawing.Point(20, 396);
            this.btnDeleteVehicle.Name = "btnDeleteVehicle";
            this.btnDeleteVehicle.Size = new System.Drawing.Size(142, 36);
            this.btnDeleteVehicle.TabIndex = 15;
            this.btnDeleteVehicle.Tag = "dangeroutline";
            this.btnDeleteVehicle.Text = "Delete";
            this.btnDeleteVehicle.UseVisualStyleBackColor = true;
            this.btnDeleteVehicle.Click += new System.EventHandler(this.btnDeleteVehicle_Click);
            // 
            // btnClearVehicle
            // 
            this.btnClearVehicle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClearVehicle.Location = new System.Drawing.Point(174, 396);
            this.btnClearVehicle.Name = "btnClearVehicle";
            this.btnClearVehicle.Size = new System.Drawing.Size(142, 36);
            this.btnClearVehicle.TabIndex = 16;
            this.btnClearVehicle.Tag = "secondary";
            this.btnClearVehicle.Text = "Clear";
            this.btnClearVehicle.UseVisualStyleBackColor = true;
            this.btnClearVehicle.Click += new System.EventHandler(this.btnClearVehicle_Click);
            // 
            // pnlHistory
            // 
            this.pnlHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHistory.Location = new System.Drawing.Point(0, 72);
            this.pnlHistory.Name = "pnlHistory";
            this.pnlHistory.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.pnlHistory.Size = new System.Drawing.Size(958, 574);
            this.pnlHistory.TabIndex = 4;
            this.pnlHistory.Tag = "bg";
            // 
            // pnlProfile
            // 
            this.pnlProfile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlProfile.Location = new System.Drawing.Point(0, 72);
            this.pnlProfile.Name = "pnlProfile";
            this.pnlProfile.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.pnlProfile.Size = new System.Drawing.Size(958, 574);
            this.pnlProfile.TabIndex = 4;
            this.pnlProfile.Tag = "bg";
            // 
            // pnlStatus
            // 
            this.pnlStatus.Controls.Add(this.lblStatus);
            this.pnlStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlStatus.Location = new System.Drawing.Point(0, 646);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Size = new System.Drawing.Size(958, 26);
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
            this.pnlTopBar.Size = new System.Drawing.Size(958, 72);
            this.pnlTopBar.TabIndex = 0;
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnChangePassword.Location = new System.Drawing.Point(812, 20);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(140, 32);
            this.btnChangePassword.TabIndex = 3;
            this.btnChangePassword.Tag = "muted";
            this.btnChangePassword.Text = "Change Password";
            this.btnChangePassword.UseVisualStyleBackColor = true;
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);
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
            this.pnlTopLine.Size = new System.Drawing.Size(958, 1);
            this.pnlTopLine.TabIndex = 0;
            this.pnlTopLine.Tag = "accentline";
            // 
            // CustomerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1178, 672);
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
            ((System.ComponentModel.ISupportInitialize)(this.picBrand)).EndInit();
            this.pnlUser.ResumeLayout(false);
            this.pnlUser.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlTrack.ResumeLayout(false);
            this.pnlTrackDetail.ResumeLayout(false);
            this.pnlTrackDetail.PerformLayout();
            this.pnlTrackList.ResumeLayout(false);
            this.pnlTrackList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrack)).EndInit();
            this.pnlTrackFilter.ResumeLayout(false);
            this.pnlTrackFilter.PerformLayout();
            this.pnlRequest.ResumeLayout(false);
            this.pnlRequestForm.ResumeLayout(false);
            this.pnlRequestForm.PerformLayout();
            this.pnlServiceList.ResumeLayout(false);
            this.pnlServiceList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServices)).EndInit();
            this.pnlOverview.ResumeLayout(false);
            this.pnlOverview.PerformLayout();
            this.pnlQuick.ResumeLayout(false);
            this.pnlQuick.PerformLayout();
            this.pnlVehicles.ResumeLayout(false);
            this.pnlVehicleFilter.ResumeLayout(false);
            this.pnlVehicleFilter.PerformLayout();
            this.pnlVehicleList.ResumeLayout(false);
            this.pnlVehicleList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVehicles)).EndInit();
            this.pnlVehicleForm.ResumeLayout(false);
            this.pnlVehicleForm.PerformLayout();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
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
        private Helpers.CardPanel pnlVehicleFilter;
        private System.Windows.Forms.Label lblSearchCaption;
        private System.Windows.Forms.TextBox txtVehicleSearch;
        private System.Windows.Forms.Label lblTypeCaption;
        private AutoCare.Helpers.DarkComboBox cmbVehicleFilter;
        private Helpers.FlatButton btnSearchVehicle;
        private Helpers.FlatButton btnResetVehicle;
        private Helpers.CardPanel pnlVehicleList;
        private System.Windows.Forms.Label lblListTitle;
        private System.Windows.Forms.Label lblVehicleCount;
        private System.Windows.Forms.DataGridView dgvVehicles;
        private System.Windows.Forms.Label lblNoVehicles;
        private Helpers.CardPanel pnlVehicleForm;
        private System.Windows.Forms.Label lblVehicleFormTitle;
        private System.Windows.Forms.Label lblVehicleFormHint;
        private System.Windows.Forms.Label lblReg;
        private System.Windows.Forms.TextBox txtReg;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.TextBox txtBrand;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.Label lblVehicleMessage;
        private Helpers.FlatButton btnAddVehicle;
        private Helpers.FlatButton btnUpdateVehicle;
        private Helpers.FlatButton btnDeleteVehicle;
        private Helpers.FlatButton btnClearVehicle;
        private Helpers.DarkComboBox cmbYear;
        private Helpers.DarkComboBox cmbType;
        private Helpers.CardPanel pnlServiceList;
        private Helpers.CardPanel pnlRequestForm;
        private System.Windows.Forms.Label lblServiceListTitle;
        private System.Windows.Forms.Label lblServiceCount;
        private System.Windows.Forms.Label lblRequestFormHint;
        private System.Windows.Forms.Label lblRequestFormTitle;
        private System.Windows.Forms.DataGridView dgvServices;
        private System.Windows.Forms.Label lblEstimateCaption;
        private System.Windows.Forms.TextBox txtProblem;
        private System.Windows.Forms.Label lblProblemCaption;
        private Helpers.DarkComboBox cmbRequestVehicle;
        private System.Windows.Forms.Label lblVehicleCaption;
        private System.Windows.Forms.Label lblSelectedPrice;
        private System.Windows.Forms.Label lblSelectedService;
        private System.Windows.Forms.Label lblSelectedCaption;
        private Helpers.FlatButton btnClearRequest;
        private Helpers.FlatButton btnSubmitRequest;
        private System.Windows.Forms.Label lblRequestMessage;
        private System.Windows.Forms.Label lblEstimate;
        private Helpers.CardPanel pnlTrackDetail;
        private Helpers.CardPanel pnlTrackList;
        private Helpers.CardPanel pnlTrackFilter;
        private Helpers.FlatButton btnResetTrack;
        private Helpers.FlatButton btnSearchTrack;
        private Helpers.DarkComboBox cmbTrackFilter;
        private System.Windows.Forms.Label lblTrackStatusCaption;
        private System.Windows.Forms.TextBox txtTrackSearch;
        private System.Windows.Forms.Label lblTrackSearchCaption;
        private System.Windows.Forms.Label lblNoJobs;
        private System.Windows.Forms.DataGridView dgvTrack;
        private System.Windows.Forms.Label lblTrackCount;
        private System.Windows.Forms.Label lblTrackListTitle;
        private System.Windows.Forms.Label lblTrackJobName;
        private System.Windows.Forms.Label lblTrackDetailTitle;
        private System.Windows.Forms.Label lblTrackJobTag;
        private Helpers.FlatButton btnCancelRequest;
        private System.Windows.Forms.Label lblTrackMessage;
        private System.Windows.Forms.Label lblTrackInfo;
        private Helpers.StatusTracker statusTracker;
    }
}
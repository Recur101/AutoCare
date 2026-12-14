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
            this.pnlProfile = new System.Windows.Forms.Panel();
            this.pnlPasswordCard = new AutoCare.Helpers.CardPanel();
            this.btnUpdatePassword = new AutoCare.Helpers.FlatButton();
            this.lblPasswordMessage = new System.Windows.Forms.Label();
            this.chkShowPw = new System.Windows.Forms.CheckBox();
            this.txtConfirmPw = new System.Windows.Forms.TextBox();
            this.lblConfirmPwCaption = new System.Windows.Forms.Label();
            this.txtNewPw = new System.Windows.Forms.TextBox();
            this.lblNewPwCaption = new System.Windows.Forms.Label();
            this.txtCurrentPw = new System.Windows.Forms.TextBox();
            this.lblCurrentPwCaption = new System.Windows.Forms.Label();
            this.lblPasswordHint = new System.Windows.Forms.Label();
            this.lblPasswordTitle = new System.Windows.Forms.Label();
            this.pnlAccountCard = new AutoCare.Helpers.CardPanel();
            this.btnResetProfile = new AutoCare.Helpers.FlatButton();
            this.btnSaveProfile = new AutoCare.Helpers.FlatButton();
            this.lblProfileMessage = new System.Windows.Forms.Label();
            this.txtProfAddress = new System.Windows.Forms.TextBox();
            this.lblProfAddressCaption = new System.Windows.Forms.Label();
            this.lblProfRoleValue = new System.Windows.Forms.Label();
            this.lblProfRoleCaption = new System.Windows.Forms.Label();
            this.txtProfPhone = new System.Windows.Forms.TextBox();
            this.lblProfPhoneCaption = new System.Windows.Forms.Label();
            this.txtProfEmail = new System.Windows.Forms.TextBox();
            this.lblProfEmailCaption = new System.Windows.Forms.Label();
            this.txtProfName = new System.Windows.Forms.TextBox();
            this.lblProfNameCaption = new System.Windows.Forms.Label();
            this.lblAccountHint = new System.Windows.Forms.Label();
            this.lblAccountTitle = new System.Windows.Forms.Label();
            this.pnlHistory = new System.Windows.Forms.Panel();
            this.pnlPayForm = new AutoCare.Helpers.CardPanel();
            this.btnPayNow = new AutoCare.Helpers.FlatButton();
            this.lblPayMessage = new System.Windows.Forms.Label();
            this.txtPayRef = new System.Windows.Forms.TextBox();
            this.lblRefCaption = new System.Windows.Forms.Label();
            this.cmbPayMethod = new AutoCare.Helpers.DarkComboBox();
            this.lblMethodCaption = new System.Windows.Forms.Label();
            this.lblPayStatus = new System.Windows.Forms.Label();
            this.lblAmountDue = new System.Windows.Forms.Label();
            this.lblAmountCaption = new System.Windows.Forms.Label();
            this.lblPayVehicle = new System.Windows.Forms.Label();
            this.lblPayJob = new System.Windows.Forms.Label();
            this.lblPayJobCaption = new System.Windows.Forms.Label();
            this.lblPayFormHint = new System.Windows.Forms.Label();
            this.lblPayFormTitle = new System.Windows.Forms.Label();
            this.pnlHistoryList = new AutoCare.Helpers.CardPanel();
            this.dgvPayments = new System.Windows.Forms.DataGridView();
            this.lblPaymentsTitle = new System.Windows.Forms.Label();
            this.dgvInvoices = new System.Windows.Forms.DataGridView();
            this.lblInvoiceCount = new System.Windows.Forms.Label();
            this.lblInvoiceTitle = new System.Windows.Forms.Label();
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
            this.pnlProfile.SuspendLayout();
            this.pnlPasswordCard.SuspendLayout();
            this.pnlAccountCard.SuspendLayout();
            this.pnlHistory.SuspendLayout();
            this.pnlPayForm.SuspendLayout();
            this.pnlHistoryList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInvoices)).BeginInit();
            this.pnlOverview.SuspendLayout();
            this.pnlQuick.SuspendLayout();
            this.pnlVehicles.SuspendLayout();
            this.pnlVehicleFilter.SuspendLayout();
            this.pnlVehicleList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVehicles)).BeginInit();
            this.pnlVehicleForm.SuspendLayout();
            this.pnlRequest.SuspendLayout();
            this.pnlRequestForm.SuspendLayout();
            this.pnlServiceList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServices)).BeginInit();
            this.pnlTrack.SuspendLayout();
            this.pnlTrackDetail.SuspendLayout();
            this.pnlTrackList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrack)).BeginInit();
            this.pnlTrackFilter.SuspendLayout();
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
            this.pnlMain.Size = new System.Drawing.Size(958, 672);
            this.pnlMain.TabIndex = 1;
            this.pnlMain.Tag = "bg";
            // 
            // pnlProfile
            // 
            this.pnlProfile.Controls.Add(this.pnlPasswordCard);
            this.pnlProfile.Controls.Add(this.pnlAccountCard);
            this.pnlProfile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlProfile.Location = new System.Drawing.Point(0, 72);
            this.pnlProfile.Name = "pnlProfile";
            this.pnlProfile.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.pnlProfile.Size = new System.Drawing.Size(958, 574);
            this.pnlProfile.TabIndex = 4;
            this.pnlProfile.Tag = "bg";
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
            this.pnlPasswordCard.TabIndex = 1;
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
            // lblPasswordMessage
            // 
            this.lblPasswordMessage.Location = new System.Drawing.Point(20, 282);
            this.lblPasswordMessage.Name = "lblPasswordMessage";
            this.lblPasswordMessage.Size = new System.Drawing.Size(296, 36);
            this.lblPasswordMessage.TabIndex = 17;
            this.lblPasswordMessage.Tag = "error";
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
            // pnlAccountCard
            // 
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
            this.pnlAccountCard.Size = new System.Drawing.Size(560, 390);
            this.pnlAccountCard.TabIndex = 0;
            // 
            // btnResetProfile
            // 
            this.btnResetProfile.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnResetProfile.Location = new System.Drawing.Point(212, 334);
            this.btnResetProfile.Name = "btnResetProfile";
            this.btnResetProfile.Size = new System.Drawing.Size(110, 36);
            this.btnResetProfile.TabIndex = 5;
            this.btnResetProfile.Tag = "secondary";
            this.btnResetProfile.Text = "Reset";
            this.btnResetProfile.UseVisualStyleBackColor = true;
            // 
            // btnSaveProfile
            // 
            this.btnSaveProfile.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSaveProfile.Location = new System.Drawing.Point(20, 334);
            this.btnSaveProfile.Name = "btnSaveProfile";
            this.btnSaveProfile.Size = new System.Drawing.Size(180, 36);
            this.btnSaveProfile.TabIndex = 4;
            this.btnSaveProfile.Text = "Save Changes";
            this.btnSaveProfile.UseVisualStyleBackColor = true;
            // 
            // lblProfileMessage
            // 
            this.lblProfileMessage.Location = new System.Drawing.Point(20, 278);
            this.lblProfileMessage.Name = "lblProfileMessage";
            this.lblProfileMessage.Size = new System.Drawing.Size(520, 40);
            this.lblProfileMessage.TabIndex = 12;
            this.lblProfileMessage.Tag = "error";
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
            // lblProfRoleValue
            // 
            this.lblProfRoleValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblProfRoleValue.Location = new System.Drawing.Point(290, 160);
            this.lblProfRoleValue.Name = "lblProfRoleValue";
            this.lblProfRoleValue.Size = new System.Drawing.Size(250, 20);
            this.lblProfRoleValue.TabIndex = 9;
            this.lblProfRoleValue.Tag = "cyan";
            this.lblProfRoleValue.Text = "Customer";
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
            // txtProfPhone
            // 
            this.txtProfPhone.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtProfPhone.Location = new System.Drawing.Point(20, 156);
            this.txtProfPhone.MaxLength = 11;
            this.txtProfPhone.Name = "txtProfPhone";
            this.txtProfPhone.Size = new System.Drawing.Size(250, 31);
            this.txtProfPhone.TabIndex = 2;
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
            this.lblAccountHint.Size = new System.Drawing.Size(226, 20);
            this.lblAccountHint.TabIndex = 1;
            this.lblAccountHint.Tag = "muted";
            this.lblAccountHint.Text = "Update your contact information";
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
            // pnlHistory
            // 
            this.pnlHistory.Controls.Add(this.pnlPayForm);
            this.pnlHistory.Controls.Add(this.pnlHistoryList);
            this.pnlHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHistory.Location = new System.Drawing.Point(0, 72);
            this.pnlHistory.Name = "pnlHistory";
            this.pnlHistory.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.pnlHistory.Size = new System.Drawing.Size(958, 574);
            this.pnlHistory.TabIndex = 4;
            this.pnlHistory.Tag = "bg";
            // 
            // pnlPayForm
            // 
            this.pnlPayForm.Controls.Add(this.btnPayNow);
            this.pnlPayForm.Controls.Add(this.lblPayMessage);
            this.pnlPayForm.Controls.Add(this.txtPayRef);
            this.pnlPayForm.Controls.Add(this.lblRefCaption);
            this.pnlPayForm.Controls.Add(this.cmbPayMethod);
            this.pnlPayForm.Controls.Add(this.lblMethodCaption);
            this.pnlPayForm.Controls.Add(this.lblPayStatus);
            this.pnlPayForm.Controls.Add(this.lblAmountDue);
            this.pnlPayForm.Controls.Add(this.lblAmountCaption);
            this.pnlPayForm.Controls.Add(this.lblPayVehicle);
            this.pnlPayForm.Controls.Add(this.lblPayJob);
            this.pnlPayForm.Controls.Add(this.lblPayJobCaption);
            this.pnlPayForm.Controls.Add(this.lblPayFormHint);
            this.pnlPayForm.Controls.Add(this.lblPayFormTitle);
            this.pnlPayForm.Location = new System.Drawing.Point(600, 20);
            this.pnlPayForm.Name = "pnlPayForm";
            this.pnlPayForm.Size = new System.Drawing.Size(336, 542);
            this.pnlPayForm.TabIndex = 1;
            // 
            // btnPayNow
            // 
            this.btnPayNow.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPayNow.Location = new System.Drawing.Point(20, 482);
            this.btnPayNow.Name = "btnPayNow";
            this.btnPayNow.Size = new System.Drawing.Size(296, 40);
            this.btnPayNow.TabIndex = 3;
            this.btnPayNow.Tag = "success";
            this.btnPayNow.Text = "Pay Now";
            this.btnPayNow.UseVisualStyleBackColor = true;
            // 
            // lblPayMessage
            // 
            this.lblPayMessage.Location = new System.Drawing.Point(20, 434);
            this.lblPayMessage.Name = "lblPayMessage";
            this.lblPayMessage.Size = new System.Drawing.Size(296, 40);
            this.lblPayMessage.TabIndex = 12;
            this.lblPayMessage.Tag = "error";
            // 
            // txtPayRef
            // 
            this.txtPayRef.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtPayRef.Location = new System.Drawing.Point(20, 334);
            this.txtPayRef.MaxLength = 30;
            this.txtPayRef.Name = "txtPayRef";
            this.txtPayRef.Size = new System.Drawing.Size(296, 31);
            this.txtPayRef.TabIndex = 2;
            // 
            // lblRefCaption
            // 
            this.lblRefCaption.AutoSize = true;
            this.lblRefCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblRefCaption.Location = new System.Drawing.Point(20, 316);
            this.lblRefCaption.Name = "lblRefCaption";
            this.lblRefCaption.Size = new System.Drawing.Size(172, 17);
            this.lblRefCaption.TabIndex = 10;
            this.lblRefCaption.Tag = "muted";
            this.lblRefCaption.Text = "TRANSACTION REFERENCE";
            // 
            // cmbPayMethod
            // 
            this.cmbPayMethod.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.cmbPayMethod.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbPayMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPayMethod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbPayMethod.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmbPayMethod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(232)))), ((int)(((byte)(235)))));
            this.cmbPayMethod.FormattingEnabled = true;
            this.cmbPayMethod.ItemHeight = 21;
            this.cmbPayMethod.Location = new System.Drawing.Point(20, 274);
            this.cmbPayMethod.Name = "cmbPayMethod";
            this.cmbPayMethod.Size = new System.Drawing.Size(296, 27);
            this.cmbPayMethod.TabIndex = 1;
            // 
            // lblMethodCaption
            // 
            this.lblMethodCaption.AutoSize = true;
            this.lblMethodCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblMethodCaption.Location = new System.Drawing.Point(20, 256);
            this.lblMethodCaption.Name = "lblMethodCaption";
            this.lblMethodCaption.Size = new System.Drawing.Size(129, 17);
            this.lblMethodCaption.TabIndex = 8;
            this.lblMethodCaption.Tag = "muted";
            this.lblMethodCaption.Text = "PAYMENT METHOD";
            // 
            // lblPayStatus
            // 
            this.lblPayStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPayStatus.Location = new System.Drawing.Point(20, 214);
            this.lblPayStatus.Name = "lblPayStatus";
            this.lblPayStatus.Size = new System.Drawing.Size(296, 20);
            this.lblPayStatus.TabIndex = 7;
            // 
            // lblAmountDue
            // 
            this.lblAmountDue.AutoSize = true;
            this.lblAmountDue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblAmountDue.Location = new System.Drawing.Point(20, 174);
            this.lblAmountDue.Name = "lblAmountDue";
            this.lblAmountDue.Size = new System.Drawing.Size(96, 50);
            this.lblAmountDue.TabIndex = 6;
            this.lblAmountDue.Text = "Tk 0";
            // 
            // lblAmountCaption
            // 
            this.lblAmountCaption.AutoSize = true;
            this.lblAmountCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblAmountCaption.Location = new System.Drawing.Point(20, 156);
            this.lblAmountCaption.Name = "lblAmountCaption";
            this.lblAmountCaption.Size = new System.Drawing.Size(96, 17);
            this.lblAmountCaption.TabIndex = 5;
            this.lblAmountCaption.Tag = "muted";
            this.lblAmountCaption.Text = "AMOUNT DUE";
            // 
            // lblPayVehicle
            // 
            this.lblPayVehicle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblPayVehicle.Location = new System.Drawing.Point(20, 118);
            this.lblPayVehicle.Name = "lblPayVehicle";
            this.lblPayVehicle.Size = new System.Drawing.Size(296, 20);
            this.lblPayVehicle.TabIndex = 4;
            this.lblPayVehicle.Tag = "cyan";
            // 
            // lblPayJob
            // 
            this.lblPayJob.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblPayJob.Location = new System.Drawing.Point(20, 94);
            this.lblPayJob.Name = "lblPayJob";
            this.lblPayJob.Size = new System.Drawing.Size(296, 24);
            this.lblPayJob.TabIndex = 3;
            this.lblPayJob.Text = "No job selected";
            // 
            // lblPayJobCaption
            // 
            this.lblPayJobCaption.AutoSize = true;
            this.lblPayJobCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblPayJobCaption.Location = new System.Drawing.Point(20, 76);
            this.lblPayJobCaption.Name = "lblPayJobCaption";
            this.lblPayJobCaption.Size = new System.Drawing.Size(97, 17);
            this.lblPayJobCaption.TabIndex = 2;
            this.lblPayJobCaption.Tag = "muted";
            this.lblPayJobCaption.Text = "SELECTED JOB";
            // 
            // lblPayFormHint
            // 
            this.lblPayFormHint.AutoSize = true;
            this.lblPayFormHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblPayFormHint.Location = new System.Drawing.Point(20, 40);
            this.lblPayFormHint.Name = "lblPayFormHint";
            this.lblPayFormHint.Size = new System.Drawing.Size(247, 20);
            this.lblPayFormHint.TabIndex = 1;
            this.lblPayFormHint.Tag = "muted";
            this.lblPayFormHint.Text = "Select a completed job from the list";
            // 
            // lblPayFormTitle
            // 
            this.lblPayFormTitle.AutoSize = true;
            this.lblPayFormTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPayFormTitle.Location = new System.Drawing.Point(20, 16);
            this.lblPayFormTitle.Name = "lblPayFormTitle";
            this.lblPayFormTitle.Size = new System.Drawing.Size(159, 25);
            this.lblPayFormTitle.TabIndex = 0;
            this.lblPayFormTitle.Text = "Make a Payment";
            // 
            // pnlHistoryList
            // 
            this.pnlHistoryList.Controls.Add(this.dgvPayments);
            this.pnlHistoryList.Controls.Add(this.lblPaymentsTitle);
            this.pnlHistoryList.Controls.Add(this.dgvInvoices);
            this.pnlHistoryList.Controls.Add(this.lblInvoiceCount);
            this.pnlHistoryList.Controls.Add(this.lblInvoiceTitle);
            this.pnlHistoryList.Location = new System.Drawing.Point(24, 20);
            this.pnlHistoryList.Name = "pnlHistoryList";
            this.pnlHistoryList.Size = new System.Drawing.Size(560, 542);
            this.pnlHistoryList.TabIndex = 0;
            // 
            // dgvPayments
            // 
            this.dgvPayments.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPayments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPayments.Location = new System.Drawing.Point(1, 304);
            this.dgvPayments.Name = "dgvPayments";
            this.dgvPayments.RowHeadersWidth = 51;
            this.dgvPayments.RowTemplate.Height = 27;
            this.dgvPayments.Size = new System.Drawing.Size(558, 237);
            this.dgvPayments.TabIndex = 4;
            // 
            // lblPaymentsTitle
            // 
            this.lblPaymentsTitle.AutoSize = true;
            this.lblPaymentsTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPaymentsTitle.Location = new System.Drawing.Point(16, 272);
            this.lblPaymentsTitle.Name = "lblPaymentsTitle";
            this.lblPaymentsTitle.Size = new System.Drawing.Size(161, 25);
            this.lblPaymentsTitle.TabIndex = 3;
            this.lblPaymentsTitle.Text = "Payment History";
            // 
            // dgvInvoices
            // 
            this.dgvInvoices.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvInvoices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInvoices.Location = new System.Drawing.Point(1, 48);
            this.dgvInvoices.Name = "dgvInvoices";
            this.dgvInvoices.RowHeadersWidth = 51;
            this.dgvInvoices.RowTemplate.Height = 27;
            this.dgvInvoices.Size = new System.Drawing.Size(558, 208);
            this.dgvInvoices.TabIndex = 2;
            // 
            // lblInvoiceCount
            // 
            this.lblInvoiceCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblInvoiceCount.Location = new System.Drawing.Point(444, 17);
            this.lblInvoiceCount.Name = "lblInvoiceCount";
            this.lblInvoiceCount.Size = new System.Drawing.Size(100, 20);
            this.lblInvoiceCount.TabIndex = 1;
            this.lblInvoiceCount.Tag = "muted";
            this.lblInvoiceCount.Text = "0 invoices";
            this.lblInvoiceCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblInvoiceTitle
            // 
            this.lblInvoiceTitle.AutoSize = true;
            this.lblInvoiceTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblInvoiceTitle.Location = new System.Drawing.Point(16, 14);
            this.lblInvoiceTitle.Name = "lblInvoiceTitle";
            this.lblInvoiceTitle.Size = new System.Drawing.Size(168, 25);
            this.lblInvoiceTitle.TabIndex = 0;
            this.lblInvoiceTitle.Text = "Jobs and Invoices";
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
            this.pnlProfile.ResumeLayout(false);
            this.pnlPasswordCard.ResumeLayout(false);
            this.pnlPasswordCard.PerformLayout();
            this.pnlAccountCard.ResumeLayout(false);
            this.pnlAccountCard.PerformLayout();
            this.pnlHistory.ResumeLayout(false);
            this.pnlPayForm.ResumeLayout(false);
            this.pnlPayForm.PerformLayout();
            this.pnlHistoryList.ResumeLayout(false);
            this.pnlHistoryList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInvoices)).EndInit();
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
            this.pnlRequest.ResumeLayout(false);
            this.pnlRequestForm.ResumeLayout(false);
            this.pnlRequestForm.PerformLayout();
            this.pnlServiceList.ResumeLayout(false);
            this.pnlServiceList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServices)).EndInit();
            this.pnlTrack.ResumeLayout(false);
            this.pnlTrackDetail.ResumeLayout(false);
            this.pnlTrackDetail.PerformLayout();
            this.pnlTrackList.ResumeLayout(false);
            this.pnlTrackList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrack)).EndInit();
            this.pnlTrackFilter.ResumeLayout(false);
            this.pnlTrackFilter.PerformLayout();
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
        private Helpers.CardPanel pnlPayForm;
        private Helpers.CardPanel pnlHistoryList;
        private System.Windows.Forms.DataGridView dgvInvoices;
        private System.Windows.Forms.Label lblInvoiceCount;
        private System.Windows.Forms.Label lblInvoiceTitle;
        private System.Windows.Forms.Label lblMethodCaption;
        private System.Windows.Forms.Label lblPayStatus;
        private System.Windows.Forms.Label lblAmountDue;
        private System.Windows.Forms.Label lblAmountCaption;
        private System.Windows.Forms.Label lblPayVehicle;
        private System.Windows.Forms.Label lblPayJob;
        private System.Windows.Forms.Label lblPayJobCaption;
        private System.Windows.Forms.Label lblPayFormHint;
        private System.Windows.Forms.Label lblPayFormTitle;
        private System.Windows.Forms.DataGridView dgvPayments;
        private System.Windows.Forms.Label lblPaymentsTitle;
        private Helpers.DarkComboBox cmbPayMethod;
        private Helpers.FlatButton btnPayNow;
        private System.Windows.Forms.Label lblPayMessage;
        private System.Windows.Forms.TextBox txtPayRef;
        private System.Windows.Forms.Label lblRefCaption;
        private Helpers.CardPanel pnlPasswordCard;
        private Helpers.CardPanel pnlAccountCard;
        private System.Windows.Forms.Label lblProfNameCaption;
        private System.Windows.Forms.Label lblAccountHint;
        private System.Windows.Forms.Label lblAccountTitle;
        private System.Windows.Forms.TextBox txtProfName;
        private System.Windows.Forms.TextBox txtProfPhone;
        private System.Windows.Forms.Label lblProfPhoneCaption;
        private System.Windows.Forms.TextBox txtProfEmail;
        private System.Windows.Forms.Label lblProfEmailCaption;
        private System.Windows.Forms.Label lblProfRoleValue;
        private System.Windows.Forms.Label lblProfRoleCaption;
        private Helpers.FlatButton btnSaveProfile;
        private System.Windows.Forms.Label lblProfileMessage;
        private System.Windows.Forms.TextBox txtProfAddress;
        private System.Windows.Forms.Label lblProfAddressCaption;
        private System.Windows.Forms.TextBox txtCurrentPw;
        private System.Windows.Forms.Label lblCurrentPwCaption;
        private System.Windows.Forms.Label lblPasswordHint;
        private System.Windows.Forms.Label lblPasswordTitle;
        private Helpers.FlatButton btnResetProfile;
        private System.Windows.Forms.TextBox txtConfirmPw;
        private System.Windows.Forms.Label lblConfirmPwCaption;
        private System.Windows.Forms.TextBox txtNewPw;
        private System.Windows.Forms.Label lblNewPwCaption;
        private System.Windows.Forms.Label lblPasswordMessage;
        private System.Windows.Forms.CheckBox chkShowPw;
        private Helpers.FlatButton btnUpdatePassword;
    }
}
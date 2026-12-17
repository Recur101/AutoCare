namespace AutoCare.Forms
{
    partial class AdminForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminForm));
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.picBrand = new System.Windows.Forms.PictureBox();
            this.lblWorkspace = new System.Windows.Forms.Label();
            this.pnlBrandLine = new System.Windows.Forms.Panel();
            this.btnMenuOverview = new AutoCare.Helpers.NavButton();
            this.btnMenuMechanics = new AutoCare.Helpers.NavButton();
            this.btnMenuCustomers = new AutoCare.Helpers.NavButton();
            this.btnMenuServices = new AutoCare.Helpers.NavButton();
            this.pnlUser = new System.Windows.Forms.Panel();
            this.pnlUserLine = new System.Windows.Forms.Panel();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblUserEmail = new System.Windows.Forms.Label();
            this.btnSignOut = new AutoCare.Helpers.FlatButton();
            this.pnlSidebarLine = new System.Windows.Forms.Panel();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlReports = new System.Windows.Forms.Panel();
            this.pnlHistoryDetail = new AutoCare.Helpers.CardPanel();
            this.dgvHistoryParts = new System.Windows.Forms.DataGridView();
            this.lblHistPartsCaption = new System.Windows.Forms.Label();
            this.cardHistValue = new AutoCare.Helpers.StatCard();
            this.cardHistAwaiting = new AutoCare.Helpers.StatCard();
            this.cardHistPaid = new AutoCare.Helpers.StatCard();
            this.cardHistJobs = new AutoCare.Helpers.StatCard();
            this.lblSummaryTitle = new System.Windows.Forms.Label();
            this.pnlHistoryList = new AutoCare.Helpers.CardPanel();
            this.dgvHistory = new System.Windows.Forms.DataGridView();
            this.lblHistoryCount = new System.Windows.Forms.Label();
            this.lblHistoryListTitle = new System.Windows.Forms.Label();
            this.pnlAccount = new System.Windows.Forms.Panel();
            this.pnlAccountCard = new AutoCare.Helpers.CardPanel();
            this.lblSlotInfo = new System.Windows.Forms.Label();
            this.cmbAvailability = new AutoCare.Helpers.DarkComboBox();
            this.lblAvailCaption = new System.Windows.Forms.Label();
            this.txtProfExp = new System.Windows.Forms.TextBox();
            this.lblProfExpCaption = new System.Windows.Forms.Label();
            this.txtProfSpec = new System.Windows.Forms.TextBox();
            this.lblProfSpecCaption = new System.Windows.Forms.Label();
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
            this.pnlJobs = new System.Windows.Forms.Panel();
            this.pnlJobDetail = new AutoCare.Helpers.CardPanel();
            this.btnCompleteJob = new AutoCare.Helpers.FlatButton();
            this.btnStartJob = new AutoCare.Helpers.FlatButton();
            this.lblJobMessage = new System.Windows.Forms.Label();
            this.btnAddPart = new AutoCare.Helpers.FlatButton();
            this.cmbQty = new AutoCare.Helpers.DarkComboBox();
            this.cmbPart = new AutoCare.Helpers.DarkComboBox();
            this.lblAddPartCaption = new System.Windows.Forms.Label();
            this.dgvJobParts = new System.Windows.Forms.DataGridView();
            this.lblPartsCaption = new System.Windows.Forms.Label();
            this.lblJobInfo = new System.Windows.Forms.Label();
            this.lblJobTag = new System.Windows.Forms.Label();
            this.lblJobName = new System.Windows.Forms.Label();
            this.lblJobDetailTitle = new System.Windows.Forms.Label();
            this.pnlJobList = new AutoCare.Helpers.CardPanel();
            this.lblNoJobs = new System.Windows.Forms.Label();
            this.lblJobListTitle = new System.Windows.Forms.Label();
            this.lblJobCount = new System.Windows.Forms.Label();
            this.dgvJobs = new System.Windows.Forms.DataGridView();
            this.pnlJobFilter = new AutoCare.Helpers.CardPanel();
            this.lblJobSearchCaption = new System.Windows.Forms.Label();
            this.txtJobSearch = new System.Windows.Forms.TextBox();
            this.lblJobStatusCaption = new System.Windows.Forms.Label();
            this.cmbJobFilter = new AutoCare.Helpers.DarkComboBox();
            this.btnSearchJob = new AutoCare.Helpers.FlatButton();
            this.btnResetJob = new AutoCare.Helpers.FlatButton();
            this.pnlOverview = new System.Windows.Forms.Panel();
            this.flowJobs = new System.Windows.Forms.FlowLayoutPanel();
            this.lblRecentTitle = new System.Windows.Forms.Label();
            this.pnlQuick = new AutoCare.Helpers.CardPanel();
            this.btnQuickParts = new AutoCare.Helpers.FlatButton();
            this.btnQuickAddMech = new AutoCare.Helpers.FlatButton();
            this.btnQuickAssign = new AutoCare.Helpers.FlatButton();
            this.lblQuick = new System.Windows.Forms.Label();
            this.cardLowStock = new AutoCare.Helpers.StatCard();
            this.cardRevenue = new AutoCare.Helpers.StatCard();
            this.cardActive = new AutoCare.Helpers.StatCard();
            this.cardPending = new AutoCare.Helpers.StatCard();
            this.cardMechanics = new AutoCare.Helpers.StatCard();
            this.cardCustomers = new AutoCare.Helpers.StatCard();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.btnChangePassword = new AutoCare.Helpers.FlatButton();
            this.lblPageSubtitle = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.pnlTopLine = new System.Windows.Forms.Panel();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlParts = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.cardPanel1 = new AutoCare.Helpers.CardPanel();
            this.flatButton1 = new AutoCare.Helpers.FlatButton();
            this.flatButton2 = new AutoCare.Helpers.FlatButton();
            this.flatButton3 = new AutoCare.Helpers.FlatButton();
            this.label2 = new System.Windows.Forms.Label();
            this.statCard1 = new AutoCare.Helpers.StatCard();
            this.statCard2 = new AutoCare.Helpers.StatCard();
            this.statCard3 = new AutoCare.Helpers.StatCard();
            this.statCard4 = new AutoCare.Helpers.StatCard();
            this.statCard5 = new AutoCare.Helpers.StatCard();
            this.statCard6 = new AutoCare.Helpers.StatCard();
            this.pnlServices = new System.Windows.Forms.Panel();
            this.flowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
            this.label3 = new System.Windows.Forms.Label();
            this.cardPanel2 = new AutoCare.Helpers.CardPanel();
            this.flatButton4 = new AutoCare.Helpers.FlatButton();
            this.flatButton5 = new AutoCare.Helpers.FlatButton();
            this.flatButton6 = new AutoCare.Helpers.FlatButton();
            this.label4 = new System.Windows.Forms.Label();
            this.statCard7 = new AutoCare.Helpers.StatCard();
            this.statCard8 = new AutoCare.Helpers.StatCard();
            this.statCard9 = new AutoCare.Helpers.StatCard();
            this.statCard10 = new AutoCare.Helpers.StatCard();
            this.statCard11 = new AutoCare.Helpers.StatCard();
            this.statCard12 = new AutoCare.Helpers.StatCard();
            this.btnMenuParts = new AutoCare.Helpers.NavButton();
            this.btnMenuJobs = new AutoCare.Helpers.NavButton();
            this.btnMenuReports = new AutoCare.Helpers.NavButton();
            this.btnMenuAccount = new AutoCare.Helpers.NavButton();
            this.lblNoPending = new System.Windows.Forms.Label();
            this.pnlMechanics = new System.Windows.Forms.Panel();
            this.pnlMechFilter = new AutoCare.Helpers.CardPanel();
            this.lblMechSearchCaption = new System.Windows.Forms.Label();
            this.txtMechSearch = new System.Windows.Forms.TextBox();
            this.lblMechStatusCaption = new System.Windows.Forms.Label();
            this.cmbMechFilter = new AutoCare.Helpers.DarkComboBox();
            this.btnSearchMech = new AutoCare.Helpers.FlatButton();
            this.btnResetMech = new AutoCare.Helpers.FlatButton();
            this.pnlMechList = new AutoCare.Helpers.CardPanel();
            this.lblNoMechanics = new System.Windows.Forms.Label();
            this.lblMechListTitle = new System.Windows.Forms.Label();
            this.lblMechCount = new System.Windows.Forms.Label();
            this.dgvMechanics = new System.Windows.Forms.DataGridView();
            this.pnlMechForm = new AutoCare.Helpers.CardPanel();
            this.lblMechFormTitle = new System.Windows.Forms.Label();
            this.lblMechFormHint = new System.Windows.Forms.Label();
            this.lblMechNameCaption = new System.Windows.Forms.Label();
            this.txtMechName = new System.Windows.Forms.TextBox();
            this.lblMechEmailCaption = new System.Windows.Forms.Label();
            this.lblMechMessage = new System.Windows.Forms.Label();
            this.btnAddMech = new AutoCare.Helpers.FlatButton();
            this.btnUpdateMech = new AutoCare.Helpers.FlatButton();
            this.btnToggleMech = new AutoCare.Helpers.FlatButton();
            this.btnClearMech = new AutoCare.Helpers.FlatButton();
            this.txtMechEmail = new System.Windows.Forms.TextBox();
            this.txtMechSpec = new System.Windows.Forms.TextBox();
            this.lblMechPhoneCaption = new System.Windows.Forms.Label();
            this.txtMechPhone = new System.Windows.Forms.TextBox();
            this.lblMechSpecCaption = new System.Windows.Forms.Label();
            this.cmbMechExp = new AutoCare.Helpers.DarkComboBox();
            this.lblMechExpCaption = new System.Windows.Forms.Label();
            this.txtMechPw = new System.Windows.Forms.TextBox();
            this.lblMechPwCaption = new System.Windows.Forms.Label();
            this.pnlCustomers = new System.Windows.Forms.Panel();
            this.pnlCustFilter = new AutoCare.Helpers.CardPanel();
            this.lblCustSearchCaption = new System.Windows.Forms.Label();
            this.txtCustSearch = new System.Windows.Forms.TextBox();
            this.lblCustStatusCaption = new System.Windows.Forms.Label();
            this.cmbCustFilter = new AutoCare.Helpers.DarkComboBox();
            this.btnSearchCust = new AutoCare.Helpers.FlatButton();
            this.btnResetCust = new AutoCare.Helpers.FlatButton();
            this.pnlCustList = new AutoCare.Helpers.CardPanel();
            this.lblNoCustomers = new System.Windows.Forms.Label();
            this.lblCustListTitle = new System.Windows.Forms.Label();
            this.lblCustCount = new System.Windows.Forms.Label();
            this.dgvCustomers = new System.Windows.Forms.DataGridView();
            this.pnlCustDetail = new AutoCare.Helpers.CardPanel();
            this.lblCustVehCaption = new System.Windows.Forms.Label();
            this.lblCustDetailTitle = new System.Windows.Forms.Label();
            this.lblCustName = new System.Windows.Forms.Label();
            this.lblCustTag = new System.Windows.Forms.Label();
            this.lblCustInfo = new System.Windows.Forms.Label();
            this.lblCustMessage = new System.Windows.Forms.Label();
            this.btnToggleCust = new AutoCare.Helpers.FlatButton();
            this.dgvCustVehicles = new System.Windows.Forms.DataGridView();
            this.pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBrand)).BeginInit();
            this.pnlUser.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlReports.SuspendLayout();
            this.pnlHistoryDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistoryParts)).BeginInit();
            this.pnlHistoryList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
            this.pnlAccount.SuspendLayout();
            this.pnlAccountCard.SuspendLayout();
            this.pnlPasswordCard.SuspendLayout();
            this.pnlJobs.SuspendLayout();
            this.pnlJobDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJobParts)).BeginInit();
            this.pnlJobList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJobs)).BeginInit();
            this.pnlJobFilter.SuspendLayout();
            this.pnlOverview.SuspendLayout();
            this.pnlQuick.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.pnlParts.SuspendLayout();
            this.cardPanel1.SuspendLayout();
            this.pnlServices.SuspendLayout();
            this.cardPanel2.SuspendLayout();
            this.pnlMechanics.SuspendLayout();
            this.pnlMechFilter.SuspendLayout();
            this.pnlMechList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMechanics)).BeginInit();
            this.pnlMechForm.SuspendLayout();
            this.pnlCustomers.SuspendLayout();
            this.pnlCustFilter.SuspendLayout();
            this.pnlCustList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).BeginInit();
            this.pnlCustDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustVehicles)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.Controls.Add(this.btnMenuParts);
            this.pnlSidebar.Controls.Add(this.btnMenuJobs);
            this.pnlSidebar.Controls.Add(this.btnMenuReports);
            this.pnlSidebar.Controls.Add(this.btnMenuAccount);
            this.pnlSidebar.Controls.Add(this.picBrand);
            this.pnlSidebar.Controls.Add(this.lblWorkspace);
            this.pnlSidebar.Controls.Add(this.pnlBrandLine);
            this.pnlSidebar.Controls.Add(this.btnMenuOverview);
            this.pnlSidebar.Controls.Add(this.btnMenuMechanics);
            this.pnlSidebar.Controls.Add(this.btnMenuCustomers);
            this.pnlSidebar.Controls.Add(this.btnMenuServices);
            this.pnlSidebar.Controls.Add(this.pnlUser);
            this.pnlSidebar.Controls.Add(this.pnlSidebarLine);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(220, 672);
            this.pnlSidebar.TabIndex = 1;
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
            // pnlBrandLine
            // 
            this.pnlBrandLine.Location = new System.Drawing.Point(0, 84);
            this.pnlBrandLine.Name = "pnlBrandLine";
            this.pnlBrandLine.Size = new System.Drawing.Size(219, 1);
            this.pnlBrandLine.TabIndex = 20;
            this.pnlBrandLine.Tag = "line";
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
            // btnMenuMechanics
            // 
            this.btnMenuMechanics.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuMechanics.IsActive = false;
            this.btnMenuMechanics.Location = new System.Drawing.Point(0, 144);
            this.btnMenuMechanics.Name = "btnMenuMechanics";
            this.btnMenuMechanics.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnMenuMechanics.Size = new System.Drawing.Size(219, 40);
            this.btnMenuMechanics.TabIndex = 17;
            this.btnMenuMechanics.Tag = "menu";
            this.btnMenuMechanics.Text = "Mechanics";
            this.btnMenuMechanics.UseVisualStyleBackColor = true;
            // 
            // btnMenuCustomers
            // 
            this.btnMenuCustomers.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuCustomers.IsActive = false;
            this.btnMenuCustomers.Location = new System.Drawing.Point(0, 188);
            this.btnMenuCustomers.Name = "btnMenuCustomers";
            this.btnMenuCustomers.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnMenuCustomers.Size = new System.Drawing.Size(219, 40);
            this.btnMenuCustomers.TabIndex = 18;
            this.btnMenuCustomers.Tag = "menu";
            this.btnMenuCustomers.Text = "Customers";
            this.btnMenuCustomers.UseVisualStyleBackColor = true;
            // 
            // btnMenuServices
            // 
            this.btnMenuServices.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuServices.IsActive = false;
            this.btnMenuServices.Location = new System.Drawing.Point(0, 232);
            this.btnMenuServices.Name = "btnMenuServices";
            this.btnMenuServices.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnMenuServices.Size = new System.Drawing.Size(219, 40);
            this.btnMenuServices.TabIndex = 19;
            this.btnMenuServices.Tag = "menu";
            this.btnMenuServices.Text = "Services";
            this.btnMenuServices.UseVisualStyleBackColor = true;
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
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserName.Location = new System.Drawing.Point(16, 14);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(108, 20);
            this.lblUserName.TabIndex = 11;
            this.lblUserName.Text = "Administrator";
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
            this.pnlMain.Controls.Add(this.pnlMechanics);
            this.pnlMain.Controls.Add(this.pnlCustomers);
            this.pnlMain.Controls.Add(this.pnlOverview);
            this.pnlMain.Controls.Add(this.pnlServices);
            this.pnlMain.Controls.Add(this.pnlParts);
            this.pnlMain.Controls.Add(this.pnlReports);
            this.pnlMain.Controls.Add(this.pnlAccount);
            this.pnlMain.Controls.Add(this.pnlJobs);
            this.pnlMain.Controls.Add(this.pnlTopBar);
            this.pnlMain.Controls.Add(this.pnlStatus);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(220, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(958, 672);
            this.pnlMain.TabIndex = 21;
            this.pnlMain.Tag = "bg";
            // 
            // pnlReports
            // 
            this.pnlReports.Controls.Add(this.pnlHistoryDetail);
            this.pnlReports.Controls.Add(this.pnlHistoryList);
            this.pnlReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReports.Location = new System.Drawing.Point(0, 72);
            this.pnlReports.Name = "pnlReports";
            this.pnlReports.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.pnlReports.Size = new System.Drawing.Size(958, 574);
            this.pnlReports.TabIndex = 3;
            this.pnlReports.Tag = "bg";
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
            // pnlAccount
            // 
            this.pnlAccount.Controls.Add(this.pnlAccountCard);
            this.pnlAccount.Controls.Add(this.pnlPasswordCard);
            this.pnlAccount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAccount.Location = new System.Drawing.Point(0, 72);
            this.pnlAccount.Name = "pnlAccount";
            this.pnlAccount.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.pnlAccount.Size = new System.Drawing.Size(958, 574);
            this.pnlAccount.TabIndex = 3;
            this.pnlAccount.Tag = "bg";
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
            // txtProfSpec
            // 
            this.txtProfSpec.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtProfSpec.Location = new System.Drawing.Point(20, 280);
            this.txtProfSpec.MaxLength = 100;
            this.txtProfSpec.Name = "txtProfSpec";
            this.txtProfSpec.Size = new System.Drawing.Size(250, 31);
            this.txtProfSpec.TabIndex = 14;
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
            this.lblProfRoleValue.Text = "Mechanic";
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
            // lblJobMessage
            // 
            this.lblJobMessage.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblJobMessage.Location = new System.Drawing.Point(20, 378);
            this.lblJobMessage.Name = "lblJobMessage";
            this.lblJobMessage.Size = new System.Drawing.Size(296, 28);
            this.lblJobMessage.TabIndex = 10;
            this.lblJobMessage.Tag = "error";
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
            // lblJobInfo
            // 
            this.lblJobInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblJobInfo.Location = new System.Drawing.Point(20, 88);
            this.lblJobInfo.Name = "lblJobInfo";
            this.lblJobInfo.Size = new System.Drawing.Size(296, 54);
            this.lblJobInfo.TabIndex = 3;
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
            // lblJobName
            // 
            this.lblJobName.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblJobName.Location = new System.Drawing.Point(20, 42);
            this.lblJobName.Name = "lblJobName";
            this.lblJobName.Size = new System.Drawing.Size(296, 22);
            this.lblJobName.TabIndex = 1;
            this.lblJobName.Text = "No job selected";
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
            // pnlOverview
            // 
            this.pnlOverview.Controls.Add(this.lblNoPending);
            this.pnlOverview.Controls.Add(this.flowJobs);
            this.pnlOverview.Controls.Add(this.lblRecentTitle);
            this.pnlOverview.Controls.Add(this.pnlQuick);
            this.pnlOverview.Controls.Add(this.cardLowStock);
            this.pnlOverview.Controls.Add(this.cardRevenue);
            this.pnlOverview.Controls.Add(this.cardActive);
            this.pnlOverview.Controls.Add(this.cardPending);
            this.pnlOverview.Controls.Add(this.cardMechanics);
            this.pnlOverview.Controls.Add(this.cardCustomers);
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
            this.flowJobs.Size = new System.Drawing.Size(912, 220);
            this.flowJobs.TabIndex = 19;
            this.flowJobs.Tag = "bg";
            this.flowJobs.WrapContents = false;
            // 
            // lblRecentTitle
            // 
            this.lblRecentTitle.AutoSize = true;
            this.lblRecentTitle.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecentTitle.Location = new System.Drawing.Point(24, 316);
            this.lblRecentTitle.Name = "lblRecentTitle";
            this.lblRecentTitle.Size = new System.Drawing.Size(163, 25);
            this.lblRecentTitle.TabIndex = 18;
            this.lblRecentTitle.Text = "Pending Requests";
            // 
            // pnlQuick
            // 
            this.pnlQuick.Controls.Add(this.btnQuickParts);
            this.pnlQuick.Controls.Add(this.btnQuickAddMech);
            this.pnlQuick.Controls.Add(this.btnQuickAssign);
            this.pnlQuick.Controls.Add(this.lblQuick);
            this.pnlQuick.Location = new System.Drawing.Point(24, 236);
            this.pnlQuick.Name = "pnlQuick";
            this.pnlQuick.Size = new System.Drawing.Size(912, 64);
            this.pnlQuick.TabIndex = 17;
            // 
            // btnQuickParts
            // 
            this.btnQuickParts.Location = new System.Drawing.Point(482, 16);
            this.btnQuickParts.Name = "btnQuickParts";
            this.btnQuickParts.Size = new System.Drawing.Size(150, 32);
            this.btnQuickParts.TabIndex = 3;
            this.btnQuickParts.Tag = "outline";
            this.btnQuickParts.Text = "Manage Parts";
            this.btnQuickParts.UseVisualStyleBackColor = true;
            // 
            // btnQuickAddMech
            // 
            this.btnQuickAddMech.Location = new System.Drawing.Point(316, 16);
            this.btnQuickAddMech.Name = "btnQuickAddMech";
            this.btnQuickAddMech.Size = new System.Drawing.Size(150, 32);
            this.btnQuickAddMech.TabIndex = 2;
            this.btnQuickAddMech.Tag = "outline";
            this.btnQuickAddMech.Text = "Add Mechanic";
            this.btnQuickAddMech.UseVisualStyleBackColor = true;
            // 
            // btnQuickAssign
            // 
            this.btnQuickAssign.Location = new System.Drawing.Point(150, 16);
            this.btnQuickAssign.Name = "btnQuickAssign";
            this.btnQuickAssign.Size = new System.Drawing.Size(150, 32);
            this.btnQuickAssign.TabIndex = 1;
            this.btnQuickAssign.Text = "Assign Mechanics";
            this.btnQuickAssign.UseVisualStyleBackColor = true;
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
            // cardLowStock
            // 
            this.cardLowStock.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.cardLowStock.Caption = "";
            this.cardLowStock.Location = new System.Drawing.Point(648, 128);
            this.cardLowStock.Name = "cardLowStock";
            this.cardLowStock.Size = new System.Drawing.Size(288, 92);
            this.cardLowStock.TabIndex = 16;
            this.cardLowStock.Title = "TITLE";
            this.cardLowStock.Value = "0";
            // 
            // cardRevenue
            // 
            this.cardRevenue.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.cardRevenue.Caption = "";
            this.cardRevenue.Location = new System.Drawing.Point(336, 128);
            this.cardRevenue.Name = "cardRevenue";
            this.cardRevenue.Size = new System.Drawing.Size(288, 92);
            this.cardRevenue.TabIndex = 15;
            this.cardRevenue.Title = "TITLE";
            this.cardRevenue.Value = "0";
            // 
            // cardActive
            // 
            this.cardActive.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.cardActive.Caption = "";
            this.cardActive.Location = new System.Drawing.Point(24, 128);
            this.cardActive.Name = "cardActive";
            this.cardActive.Size = new System.Drawing.Size(288, 92);
            this.cardActive.TabIndex = 14;
            this.cardActive.Title = "TITLE";
            this.cardActive.Value = "0";
            // 
            // cardPending
            // 
            this.cardPending.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.cardPending.Caption = "";
            this.cardPending.Location = new System.Drawing.Point(648, 20);
            this.cardPending.Name = "cardPending";
            this.cardPending.Size = new System.Drawing.Size(288, 92);
            this.cardPending.TabIndex = 13;
            this.cardPending.Title = "TITLE";
            this.cardPending.Value = "0";
            // 
            // cardMechanics
            // 
            this.cardMechanics.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.cardMechanics.Caption = "";
            this.cardMechanics.Location = new System.Drawing.Point(336, 20);
            this.cardMechanics.Name = "cardMechanics";
            this.cardMechanics.Size = new System.Drawing.Size(288, 92);
            this.cardMechanics.TabIndex = 12;
            this.cardMechanics.Title = "TITLE";
            this.cardMechanics.Value = "0";
            // 
            // cardCustomers
            // 
            this.cardCustomers.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.cardCustomers.Caption = "";
            this.cardCustomers.Location = new System.Drawing.Point(24, 20);
            this.cardCustomers.Name = "cardCustomers";
            this.cardCustomers.Size = new System.Drawing.Size(288, 92);
            this.cardCustomers.TabIndex = 11;
            this.cardCustomers.Title = "TITLE";
            this.cardCustomers.Value = "0";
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
            this.lblPageTitle.Size = new System.Drawing.Size(226, 35);
            this.lblPageTitle.TabIndex = 4;
            this.lblPageTitle.Text = "Admin Dashboard";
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
            // pnlStatus
            // 
            this.pnlStatus.Controls.Add(this.lblStatus);
            this.pnlStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlStatus.Location = new System.Drawing.Point(0, 646);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Size = new System.Drawing.Size(958, 26);
            this.pnlStatus.TabIndex = 0;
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
            // pnlParts
            // 
            this.pnlParts.Controls.Add(this.flowLayoutPanel1);
            this.pnlParts.Controls.Add(this.label1);
            this.pnlParts.Controls.Add(this.cardPanel1);
            this.pnlParts.Controls.Add(this.statCard1);
            this.pnlParts.Controls.Add(this.statCard2);
            this.pnlParts.Controls.Add(this.statCard3);
            this.pnlParts.Controls.Add(this.statCard4);
            this.pnlParts.Controls.Add(this.statCard5);
            this.pnlParts.Controls.Add(this.statCard6);
            this.pnlParts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlParts.Location = new System.Drawing.Point(0, 72);
            this.pnlParts.Name = "pnlParts";
            this.pnlParts.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.pnlParts.Size = new System.Drawing.Size(958, 574);
            this.pnlParts.TabIndex = 4;
            this.pnlParts.Tag = "bg";
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(24, 346);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(912, 220);
            this.flowLayoutPanel1.TabIndex = 19;
            this.flowLayoutPanel1.Tag = "bg";
            this.flowLayoutPanel1.WrapContents = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(24, 316);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(109, 25);
            this.label1.TabIndex = 18;
            this.label1.Text = "Active Jobs";
            // 
            // cardPanel1
            // 
            this.cardPanel1.Controls.Add(this.flatButton1);
            this.cardPanel1.Controls.Add(this.flatButton2);
            this.cardPanel1.Controls.Add(this.flatButton3);
            this.cardPanel1.Controls.Add(this.label2);
            this.cardPanel1.Location = new System.Drawing.Point(24, 236);
            this.cardPanel1.Name = "cardPanel1";
            this.cardPanel1.Size = new System.Drawing.Size(912, 64);
            this.cardPanel1.TabIndex = 17;
            // 
            // flatButton1
            // 
            this.flatButton1.Location = new System.Drawing.Point(482, 16);
            this.flatButton1.Name = "flatButton1";
            this.flatButton1.Size = new System.Drawing.Size(150, 32);
            this.flatButton1.TabIndex = 3;
            this.flatButton1.Tag = "outline";
            this.flatButton1.Text = "Work History";
            this.flatButton1.UseVisualStyleBackColor = true;
            // 
            // flatButton2
            // 
            this.flatButton2.Location = new System.Drawing.Point(316, 16);
            this.flatButton2.Name = "flatButton2";
            this.flatButton2.Size = new System.Drawing.Size(150, 32);
            this.flatButton2.TabIndex = 2;
            this.flatButton2.Tag = "outline";
            this.flatButton2.Text = "My Jobs";
            this.flatButton2.UseVisualStyleBackColor = true;
            // 
            // flatButton3
            // 
            this.flatButton3.Location = new System.Drawing.Point(150, 16);
            this.flatButton3.Name = "flatButton3";
            this.flatButton3.Size = new System.Drawing.Size(150, 32);
            this.flatButton3.TabIndex = 1;
            this.flatButton3.Text = "Start Next Job";
            this.flatButton3.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(16, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 17);
            this.label2.TabIndex = 0;
            this.label2.Tag = "muted";
            this.label2.Text = "QUICK ACTIONS";
            // 
            // statCard1
            // 
            this.statCard1.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.statCard1.Caption = "";
            this.statCard1.Location = new System.Drawing.Point(648, 128);
            this.statCard1.Name = "statCard1";
            this.statCard1.Size = new System.Drawing.Size(288, 92);
            this.statCard1.TabIndex = 16;
            this.statCard1.Title = "TITLE";
            this.statCard1.Value = "0";
            // 
            // statCard2
            // 
            this.statCard2.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.statCard2.Caption = "";
            this.statCard2.Location = new System.Drawing.Point(336, 128);
            this.statCard2.Name = "statCard2";
            this.statCard2.Size = new System.Drawing.Size(288, 92);
            this.statCard2.TabIndex = 15;
            this.statCard2.Title = "TITLE";
            this.statCard2.Value = "0";
            // 
            // statCard3
            // 
            this.statCard3.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.statCard3.Caption = "";
            this.statCard3.Location = new System.Drawing.Point(24, 128);
            this.statCard3.Name = "statCard3";
            this.statCard3.Size = new System.Drawing.Size(288, 92);
            this.statCard3.TabIndex = 14;
            this.statCard3.Title = "TITLE";
            this.statCard3.Value = "0";
            // 
            // statCard4
            // 
            this.statCard4.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.statCard4.Caption = "";
            this.statCard4.Location = new System.Drawing.Point(648, 20);
            this.statCard4.Name = "statCard4";
            this.statCard4.Size = new System.Drawing.Size(288, 92);
            this.statCard4.TabIndex = 13;
            this.statCard4.Title = "TITLE";
            this.statCard4.Value = "0";
            // 
            // statCard5
            // 
            this.statCard5.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.statCard5.Caption = "";
            this.statCard5.Location = new System.Drawing.Point(336, 20);
            this.statCard5.Name = "statCard5";
            this.statCard5.Size = new System.Drawing.Size(288, 92);
            this.statCard5.TabIndex = 12;
            this.statCard5.Title = "TITLE";
            this.statCard5.Value = "0";
            // 
            // statCard6
            // 
            this.statCard6.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.statCard6.Caption = "";
            this.statCard6.Location = new System.Drawing.Point(24, 20);
            this.statCard6.Name = "statCard6";
            this.statCard6.Size = new System.Drawing.Size(288, 92);
            this.statCard6.TabIndex = 11;
            this.statCard6.Title = "TITLE";
            this.statCard6.Value = "0";
            // 
            // pnlServices
            // 
            this.pnlServices.Controls.Add(this.flowLayoutPanel2);
            this.pnlServices.Controls.Add(this.label3);
            this.pnlServices.Controls.Add(this.cardPanel2);
            this.pnlServices.Controls.Add(this.statCard7);
            this.pnlServices.Controls.Add(this.statCard8);
            this.pnlServices.Controls.Add(this.statCard9);
            this.pnlServices.Controls.Add(this.statCard10);
            this.pnlServices.Controls.Add(this.statCard11);
            this.pnlServices.Controls.Add(this.statCard12);
            this.pnlServices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlServices.Location = new System.Drawing.Point(0, 72);
            this.pnlServices.Name = "pnlServices";
            this.pnlServices.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.pnlServices.Size = new System.Drawing.Size(958, 574);
            this.pnlServices.TabIndex = 5;
            this.pnlServices.Tag = "bg";
            // 
            // flowLayoutPanel2
            // 
            this.flowLayoutPanel2.AutoScroll = true;
            this.flowLayoutPanel2.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanel2.Location = new System.Drawing.Point(24, 346);
            this.flowLayoutPanel2.Name = "flowLayoutPanel2";
            this.flowLayoutPanel2.Size = new System.Drawing.Size(912, 220);
            this.flowLayoutPanel2.TabIndex = 19;
            this.flowLayoutPanel2.Tag = "bg";
            this.flowLayoutPanel2.WrapContents = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(24, 316);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(109, 25);
            this.label3.TabIndex = 18;
            this.label3.Text = "Active Jobs";
            // 
            // cardPanel2
            // 
            this.cardPanel2.Controls.Add(this.flatButton4);
            this.cardPanel2.Controls.Add(this.flatButton5);
            this.cardPanel2.Controls.Add(this.flatButton6);
            this.cardPanel2.Controls.Add(this.label4);
            this.cardPanel2.Location = new System.Drawing.Point(24, 236);
            this.cardPanel2.Name = "cardPanel2";
            this.cardPanel2.Size = new System.Drawing.Size(912, 64);
            this.cardPanel2.TabIndex = 17;
            // 
            // flatButton4
            // 
            this.flatButton4.Location = new System.Drawing.Point(482, 16);
            this.flatButton4.Name = "flatButton4";
            this.flatButton4.Size = new System.Drawing.Size(150, 32);
            this.flatButton4.TabIndex = 3;
            this.flatButton4.Tag = "outline";
            this.flatButton4.Text = "Work History";
            this.flatButton4.UseVisualStyleBackColor = true;
            // 
            // flatButton5
            // 
            this.flatButton5.Location = new System.Drawing.Point(316, 16);
            this.flatButton5.Name = "flatButton5";
            this.flatButton5.Size = new System.Drawing.Size(150, 32);
            this.flatButton5.TabIndex = 2;
            this.flatButton5.Tag = "outline";
            this.flatButton5.Text = "My Jobs";
            this.flatButton5.UseVisualStyleBackColor = true;
            // 
            // flatButton6
            // 
            this.flatButton6.Location = new System.Drawing.Point(150, 16);
            this.flatButton6.Name = "flatButton6";
            this.flatButton6.Size = new System.Drawing.Size(150, 32);
            this.flatButton6.TabIndex = 1;
            this.flatButton6.Text = "Start Next Job";
            this.flatButton6.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(16, 25);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(107, 17);
            this.label4.TabIndex = 0;
            this.label4.Tag = "muted";
            this.label4.Text = "QUICK ACTIONS";
            // 
            // statCard7
            // 
            this.statCard7.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.statCard7.Caption = "";
            this.statCard7.Location = new System.Drawing.Point(648, 128);
            this.statCard7.Name = "statCard7";
            this.statCard7.Size = new System.Drawing.Size(288, 92);
            this.statCard7.TabIndex = 16;
            this.statCard7.Title = "TITLE";
            this.statCard7.Value = "0";
            // 
            // statCard8
            // 
            this.statCard8.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.statCard8.Caption = "";
            this.statCard8.Location = new System.Drawing.Point(336, 128);
            this.statCard8.Name = "statCard8";
            this.statCard8.Size = new System.Drawing.Size(288, 92);
            this.statCard8.TabIndex = 15;
            this.statCard8.Title = "TITLE";
            this.statCard8.Value = "0";
            // 
            // statCard9
            // 
            this.statCard9.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.statCard9.Caption = "";
            this.statCard9.Location = new System.Drawing.Point(24, 128);
            this.statCard9.Name = "statCard9";
            this.statCard9.Size = new System.Drawing.Size(288, 92);
            this.statCard9.TabIndex = 14;
            this.statCard9.Title = "TITLE";
            this.statCard9.Value = "0";
            // 
            // statCard10
            // 
            this.statCard10.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.statCard10.Caption = "";
            this.statCard10.Location = new System.Drawing.Point(648, 20);
            this.statCard10.Name = "statCard10";
            this.statCard10.Size = new System.Drawing.Size(288, 92);
            this.statCard10.TabIndex = 13;
            this.statCard10.Title = "TITLE";
            this.statCard10.Value = "0";
            // 
            // statCard11
            // 
            this.statCard11.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.statCard11.Caption = "";
            this.statCard11.Location = new System.Drawing.Point(336, 20);
            this.statCard11.Name = "statCard11";
            this.statCard11.Size = new System.Drawing.Size(288, 92);
            this.statCard11.TabIndex = 12;
            this.statCard11.Title = "TITLE";
            this.statCard11.Value = "0";
            // 
            // statCard12
            // 
            this.statCard12.AccentLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.statCard12.Caption = "";
            this.statCard12.Location = new System.Drawing.Point(24, 20);
            this.statCard12.Name = "statCard12";
            this.statCard12.Size = new System.Drawing.Size(288, 92);
            this.statCard12.TabIndex = 11;
            this.statCard12.Title = "TITLE";
            this.statCard12.Value = "0";
            // 
            // btnMenuParts
            // 
            this.btnMenuParts.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuParts.IsActive = false;
            this.btnMenuParts.Location = new System.Drawing.Point(0, 276);
            this.btnMenuParts.Name = "btnMenuParts";
            this.btnMenuParts.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnMenuParts.Size = new System.Drawing.Size(219, 40);
            this.btnMenuParts.TabIndex = 21;
            this.btnMenuParts.Tag = "menu";
            this.btnMenuParts.Text = "Spare Parts";
            this.btnMenuParts.UseVisualStyleBackColor = true;
            // 
            // btnMenuJobs
            // 
            this.btnMenuJobs.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuJobs.IsActive = false;
            this.btnMenuJobs.Location = new System.Drawing.Point(0, 320);
            this.btnMenuJobs.Name = "btnMenuJobs";
            this.btnMenuJobs.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnMenuJobs.Size = new System.Drawing.Size(219, 40);
            this.btnMenuJobs.TabIndex = 22;
            this.btnMenuJobs.Tag = "menu";
            this.btnMenuJobs.Text = "Repair Jobs";
            this.btnMenuJobs.UseVisualStyleBackColor = true;
            // 
            // btnMenuReports
            // 
            this.btnMenuReports.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuReports.IsActive = false;
            this.btnMenuReports.Location = new System.Drawing.Point(0, 364);
            this.btnMenuReports.Name = "btnMenuReports";
            this.btnMenuReports.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnMenuReports.Size = new System.Drawing.Size(219, 40);
            this.btnMenuReports.TabIndex = 23;
            this.btnMenuReports.Tag = "menu";
            this.btnMenuReports.Text = "Reports";
            this.btnMenuReports.UseVisualStyleBackColor = true;
            // 
            // btnMenuAccount
            // 
            this.btnMenuAccount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuAccount.IsActive = false;
            this.btnMenuAccount.Location = new System.Drawing.Point(0, 408);
            this.btnMenuAccount.Name = "btnMenuAccount";
            this.btnMenuAccount.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnMenuAccount.Size = new System.Drawing.Size(219, 40);
            this.btnMenuAccount.TabIndex = 24;
            this.btnMenuAccount.Tag = "menu";
            this.btnMenuAccount.Text = "My Account";
            this.btnMenuAccount.UseVisualStyleBackColor = true;
            // 
            // lblNoPending
            // 
            this.lblNoPending.Location = new System.Drawing.Point(24, 356);
            this.lblNoPending.Name = "lblNoPending";
            this.lblNoPending.Size = new System.Drawing.Size(912, 40);
            this.lblNoPending.TabIndex = 20;
            this.lblNoPending.Tag = "muted";
            this.lblNoPending.Text = "No pending requests. Every job has a mechanic.";
            this.lblNoPending.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblNoPending.Visible = false;
            // 
            // pnlMechanics
            // 
            this.pnlMechanics.Controls.Add(this.pnlMechFilter);
            this.pnlMechanics.Controls.Add(this.pnlMechList);
            this.pnlMechanics.Controls.Add(this.pnlMechForm);
            this.pnlMechanics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMechanics.Location = new System.Drawing.Point(0, 72);
            this.pnlMechanics.Name = "pnlMechanics";
            this.pnlMechanics.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.pnlMechanics.Size = new System.Drawing.Size(958, 574);
            this.pnlMechanics.TabIndex = 7;
            this.pnlMechanics.Tag = "bg";
            // 
            // pnlMechFilter
            // 
            this.pnlMechFilter.Controls.Add(this.lblMechSearchCaption);
            this.pnlMechFilter.Controls.Add(this.txtMechSearch);
            this.pnlMechFilter.Controls.Add(this.lblMechStatusCaption);
            this.pnlMechFilter.Controls.Add(this.cmbMechFilter);
            this.pnlMechFilter.Controls.Add(this.btnSearchMech);
            this.pnlMechFilter.Controls.Add(this.btnResetMech);
            this.pnlMechFilter.Location = new System.Drawing.Point(24, 20);
            this.pnlMechFilter.Name = "pnlMechFilter";
            this.pnlMechFilter.Size = new System.Drawing.Size(912, 64);
            this.pnlMechFilter.TabIndex = 0;
            // 
            // lblMechSearchCaption
            // 
            this.lblMechSearchCaption.AutoSize = true;
            this.lblMechSearchCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblMechSearchCaption.Location = new System.Drawing.Point(16, 8);
            this.lblMechSearchCaption.Name = "lblMechSearchCaption";
            this.lblMechSearchCaption.Size = new System.Drawing.Size(57, 17);
            this.lblMechSearchCaption.TabIndex = 0;
            this.lblMechSearchCaption.Tag = "muted";
            this.lblMechSearchCaption.Text = "SEARCH";
            // 
            // txtMechSearch
            // 
            this.txtMechSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtMechSearch.Location = new System.Drawing.Point(16, 26);
            this.txtMechSearch.MaxLength = 50;
            this.txtMechSearch.Name = "txtMechSearch";
            this.txtMechSearch.Size = new System.Drawing.Size(300, 31);
            this.txtMechSearch.TabIndex = 1;
            // 
            // lblMechStatusCaption
            // 
            this.lblMechStatusCaption.AutoSize = true;
            this.lblMechStatusCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblMechStatusCaption.Location = new System.Drawing.Point(332, 8);
            this.lblMechStatusCaption.Name = "lblMechStatusCaption";
            this.lblMechStatusCaption.Size = new System.Drawing.Size(54, 17);
            this.lblMechStatusCaption.TabIndex = 2;
            this.lblMechStatusCaption.Tag = "muted";
            this.lblMechStatusCaption.Text = "STATUS";
            // 
            // cmbMechFilter
            // 
            this.cmbMechFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.cmbMechFilter.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbMechFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMechFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbMechFilter.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmbMechFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(232)))), ((int)(((byte)(235)))));
            this.cmbMechFilter.FormattingEnabled = true;
            this.cmbMechFilter.ItemHeight = 21;
            this.cmbMechFilter.Location = new System.Drawing.Point(332, 26);
            this.cmbMechFilter.Name = "cmbMechFilter";
            this.cmbMechFilter.Size = new System.Drawing.Size(160, 27);
            this.cmbMechFilter.TabIndex = 2;
            // 
            // btnSearchMech
            // 
            this.btnSearchMech.Location = new System.Drawing.Point(508, 24);
            this.btnSearchMech.Name = "btnSearchMech";
            this.btnSearchMech.Size = new System.Drawing.Size(100, 30);
            this.btnSearchMech.TabIndex = 3;
            this.btnSearchMech.Text = "Search";
            this.btnSearchMech.UseVisualStyleBackColor = true;
            // 
            // btnResetMech
            // 
            this.btnResetMech.Location = new System.Drawing.Point(620, 24);
            this.btnResetMech.Name = "btnResetMech";
            this.btnResetMech.Size = new System.Drawing.Size(100, 30);
            this.btnResetMech.TabIndex = 4;
            this.btnResetMech.Tag = "secondary";
            this.btnResetMech.Text = "Reset";
            this.btnResetMech.UseVisualStyleBackColor = true;
            // 
            // pnlMechList
            // 
            this.pnlMechList.Controls.Add(this.lblNoMechanics);
            this.pnlMechList.Controls.Add(this.lblMechListTitle);
            this.pnlMechList.Controls.Add(this.lblMechCount);
            this.pnlMechList.Controls.Add(this.dgvMechanics);
            this.pnlMechList.Location = new System.Drawing.Point(24, 100);
            this.pnlMechList.Name = "pnlMechList";
            this.pnlMechList.Size = new System.Drawing.Size(560, 462);
            this.pnlMechList.TabIndex = 2;
            // 
            // lblNoMechanics
            // 
            this.lblNoMechanics.Location = new System.Drawing.Point(16, 150);
            this.lblNoMechanics.Name = "lblNoMechanics";
            this.lblNoMechanics.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblNoMechanics.Size = new System.Drawing.Size(528, 60);
            this.lblNoMechanics.TabIndex = 3;
            this.lblNoMechanics.Tag = "muted";
            this.lblNoMechanics.Text = "No mechanics found.";
            this.lblNoMechanics.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblNoMechanics.Visible = false;
            // 
            // lblMechListTitle
            // 
            this.lblMechListTitle.AutoSize = true;
            this.lblMechListTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblMechListTitle.Location = new System.Drawing.Point(16, 14);
            this.lblMechListTitle.Name = "lblMechListTitle";
            this.lblMechListTitle.Size = new System.Drawing.Size(132, 25);
            this.lblMechListTitle.TabIndex = 0;
            this.lblMechListTitle.Text = "All Mechanics";
            // 
            // lblMechCount
            // 
            this.lblMechCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMechCount.Location = new System.Drawing.Point(444, 17);
            this.lblMechCount.Name = "lblMechCount";
            this.lblMechCount.Size = new System.Drawing.Size(100, 20);
            this.lblMechCount.TabIndex = 1;
            this.lblMechCount.Tag = "muted";
            this.lblMechCount.Text = "0 mechanics";
            this.lblMechCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dgvMechanics
            // 
            this.dgvMechanics.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMechanics.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMechanics.Location = new System.Drawing.Point(1, 48);
            this.dgvMechanics.Name = "dgvMechanics";
            this.dgvMechanics.RowHeadersWidth = 51;
            this.dgvMechanics.RowTemplate.Height = 27;
            this.dgvMechanics.Size = new System.Drawing.Size(558, 413);
            this.dgvMechanics.TabIndex = 2;
            // 
            // pnlMechForm
            // 
            this.pnlMechForm.Controls.Add(this.txtMechPw);
            this.pnlMechForm.Controls.Add(this.lblMechPwCaption);
            this.pnlMechForm.Controls.Add(this.lblMechExpCaption);
            this.pnlMechForm.Controls.Add(this.cmbMechExp);
            this.pnlMechForm.Controls.Add(this.txtMechSpec);
            this.pnlMechForm.Controls.Add(this.lblMechPhoneCaption);
            this.pnlMechForm.Controls.Add(this.txtMechPhone);
            this.pnlMechForm.Controls.Add(this.lblMechSpecCaption);
            this.pnlMechForm.Controls.Add(this.txtMechEmail);
            this.pnlMechForm.Controls.Add(this.lblMechFormTitle);
            this.pnlMechForm.Controls.Add(this.lblMechFormHint);
            this.pnlMechForm.Controls.Add(this.lblMechNameCaption);
            this.pnlMechForm.Controls.Add(this.txtMechName);
            this.pnlMechForm.Controls.Add(this.lblMechEmailCaption);
            this.pnlMechForm.Controls.Add(this.lblMechMessage);
            this.pnlMechForm.Controls.Add(this.btnAddMech);
            this.pnlMechForm.Controls.Add(this.btnUpdateMech);
            this.pnlMechForm.Controls.Add(this.btnToggleMech);
            this.pnlMechForm.Controls.Add(this.btnClearMech);
            this.pnlMechForm.Location = new System.Drawing.Point(600, 100);
            this.pnlMechForm.Name = "pnlMechForm";
            this.pnlMechForm.Size = new System.Drawing.Size(336, 462);
            this.pnlMechForm.TabIndex = 1;
            // 
            // lblMechFormTitle
            // 
            this.lblMechFormTitle.AutoSize = true;
            this.lblMechFormTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblMechFormTitle.Location = new System.Drawing.Point(20, 14);
            this.lblMechFormTitle.Name = "lblMechFormTitle";
            this.lblMechFormTitle.Size = new System.Drawing.Size(160, 25);
            this.lblMechFormTitle.TabIndex = 0;
            this.lblMechFormTitle.Text = "Mechanic Details";
            // 
            // lblMechFormHint
            // 
            this.lblMechFormHint.AutoSize = true;
            this.lblMechFormHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblMechFormHint.Location = new System.Drawing.Point(20, 38);
            this.lblMechFormHint.Name = "lblMechFormHint";
            this.lblMechFormHint.Size = new System.Drawing.Size(289, 20);
            this.lblMechFormHint.TabIndex = 1;
            this.lblMechFormHint.Tag = "muted";
            this.lblMechFormHint.Text = "Select a row to edit, or fill the form to add";
            // 
            // lblMechNameCaption
            // 
            this.lblMechNameCaption.AutoSize = true;
            this.lblMechNameCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblMechNameCaption.Location = new System.Drawing.Point(20, 66);
            this.lblMechNameCaption.Name = "lblMechNameCaption";
            this.lblMechNameCaption.Size = new System.Drawing.Size(80, 17);
            this.lblMechNameCaption.TabIndex = 2;
            this.lblMechNameCaption.Tag = "muted";
            this.lblMechNameCaption.Text = "FULL NAME";
            // 
            // txtMechName
            // 
            this.txtMechName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMechName.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtMechName.Location = new System.Drawing.Point(20, 84);
            this.txtMechName.MaxLength = 100;
            this.txtMechName.Name = "txtMechName";
            this.txtMechName.Size = new System.Drawing.Size(296, 31);
            this.txtMechName.TabIndex = 1;
            // 
            // lblMechEmailCaption
            // 
            this.lblMechEmailCaption.AutoSize = true;
            this.lblMechEmailCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblMechEmailCaption.Location = new System.Drawing.Point(20, 120);
            this.lblMechEmailCaption.Name = "lblMechEmailCaption";
            this.lblMechEmailCaption.Size = new System.Drawing.Size(101, 17);
            this.lblMechEmailCaption.TabIndex = 4;
            this.lblMechEmailCaption.Tag = "muted";
            this.lblMechEmailCaption.Text = "EMAIL (LOGIN)";
            // 
            // lblMechMessage
            // 
            this.lblMechMessage.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblMechMessage.Location = new System.Drawing.Point(20, 334);
            this.lblMechMessage.Name = "lblMechMessage";
            this.lblMechMessage.Size = new System.Drawing.Size(296, 26);
            this.lblMechMessage.TabIndex = 12;
            this.lblMechMessage.Tag = "error";
            // 
            // btnAddMech
            // 
            this.btnAddMech.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAddMech.Location = new System.Drawing.Point(20, 364);
            this.btnAddMech.Name = "btnAddMech";
            this.btnAddMech.Size = new System.Drawing.Size(142, 36);
            this.btnAddMech.TabIndex = 7;
            this.btnAddMech.Text = "Add Mechanic";
            this.btnAddMech.UseVisualStyleBackColor = true;
            // 
            // btnUpdateMech
            // 
            this.btnUpdateMech.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdateMech.Location = new System.Drawing.Point(174, 364);
            this.btnUpdateMech.Name = "btnUpdateMech";
            this.btnUpdateMech.Size = new System.Drawing.Size(142, 36);
            this.btnUpdateMech.TabIndex = 8;
            this.btnUpdateMech.Tag = "outline";
            this.btnUpdateMech.Text = "Update";
            this.btnUpdateMech.UseVisualStyleBackColor = true;
            // 
            // btnToggleMech
            // 
            this.btnToggleMech.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnToggleMech.Location = new System.Drawing.Point(20, 406);
            this.btnToggleMech.Name = "btnToggleMech";
            this.btnToggleMech.Size = new System.Drawing.Size(142, 36);
            this.btnToggleMech.TabIndex = 9;
            this.btnToggleMech.Tag = "dangeroutline";
            this.btnToggleMech.Text = "Deactivate";
            this.btnToggleMech.UseVisualStyleBackColor = true;
            // 
            // btnClearMech
            // 
            this.btnClearMech.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClearMech.Location = new System.Drawing.Point(174, 406);
            this.btnClearMech.Name = "btnClearMech";
            this.btnClearMech.Size = new System.Drawing.Size(142, 36);
            this.btnClearMech.TabIndex = 10;
            this.btnClearMech.Tag = "secondary";
            this.btnClearMech.Text = "Clear";
            this.btnClearMech.UseVisualStyleBackColor = true;
            // 
            // txtMechEmail
            // 
            this.txtMechEmail.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMechEmail.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtMechEmail.Location = new System.Drawing.Point(20, 138);
            this.txtMechEmail.MaxLength = 150;
            this.txtMechEmail.Name = "txtMechEmail";
            this.txtMechEmail.Size = new System.Drawing.Size(296, 31);
            this.txtMechEmail.TabIndex = 2;
            // 
            // txtMechSpec
            // 
            this.txtMechSpec.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMechSpec.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtMechSpec.Location = new System.Drawing.Point(20, 246);
            this.txtMechSpec.MaxLength = 100;
            this.txtMechSpec.Name = "txtMechSpec";
            this.txtMechSpec.Size = new System.Drawing.Size(296, 31);
            this.txtMechSpec.TabIndex = 4;
            // 
            // lblMechPhoneCaption
            // 
            this.lblMechPhoneCaption.AutoSize = true;
            this.lblMechPhoneCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblMechPhoneCaption.Location = new System.Drawing.Point(20, 174);
            this.lblMechPhoneCaption.Name = "lblMechPhoneCaption";
            this.lblMechPhoneCaption.Size = new System.Drawing.Size(53, 17);
            this.lblMechPhoneCaption.TabIndex = 18;
            this.lblMechPhoneCaption.Tag = "muted";
            this.lblMechPhoneCaption.Text = "PHONE";
            // 
            // txtMechPhone
            // 
            this.txtMechPhone.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMechPhone.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtMechPhone.Location = new System.Drawing.Point(20, 192);
            this.txtMechPhone.MaxLength = 11;
            this.txtMechPhone.Name = "txtMechPhone";
            this.txtMechPhone.Size = new System.Drawing.Size(296, 31);
            this.txtMechPhone.TabIndex = 3;
            // 
            // lblMechSpecCaption
            // 
            this.lblMechSpecCaption.AutoSize = true;
            this.lblMechSpecCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblMechSpecCaption.Location = new System.Drawing.Point(20, 228);
            this.lblMechSpecCaption.Name = "lblMechSpecCaption";
            this.lblMechSpecCaption.Size = new System.Drawing.Size(110, 17);
            this.lblMechSpecCaption.TabIndex = 20;
            this.lblMechSpecCaption.Tag = "muted";
            this.lblMechSpecCaption.Text = "SPECIALIZATION";
            // 
            // cmbMechExp
            // 
            this.cmbMechExp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.cmbMechExp.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbMechExp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMechExp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbMechExp.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmbMechExp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(232)))), ((int)(((byte)(235)))));
            this.cmbMechExp.FormattingEnabled = true;
            this.cmbMechExp.ItemHeight = 21;
            this.cmbMechExp.Location = new System.Drawing.Point(20, 300);
            this.cmbMechExp.Name = "cmbMechExp";
            this.cmbMechExp.Size = new System.Drawing.Size(142, 27);
            this.cmbMechExp.TabIndex = 5;
            // 
            // lblMechExpCaption
            // 
            this.lblMechExpCaption.AutoSize = true;
            this.lblMechExpCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblMechExpCaption.Location = new System.Drawing.Point(20, 282);
            this.lblMechExpCaption.Name = "lblMechExpCaption";
            this.lblMechExpCaption.Size = new System.Drawing.Size(136, 17);
            this.lblMechExpCaption.TabIndex = 23;
            this.lblMechExpCaption.Tag = "muted";
            this.lblMechExpCaption.Text = "EXPERIENCE (YEARS)";
            // 
            // txtMechPw
            // 
            this.txtMechPw.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMechPw.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtMechPw.Location = new System.Drawing.Point(174, 300);
            this.txtMechPw.MaxLength = 50;
            this.txtMechPw.Name = "txtMechPw";
            this.txtMechPw.Size = new System.Drawing.Size(142, 31);
            this.txtMechPw.TabIndex = 6;
            this.txtMechPw.UseSystemPasswordChar = true;
            // 
            // lblMechPwCaption
            // 
            this.lblMechPwCaption.AutoSize = true;
            this.lblMechPwCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblMechPwCaption.Location = new System.Drawing.Point(174, 282);
            this.lblMechPwCaption.Name = "lblMechPwCaption";
            this.lblMechPwCaption.Size = new System.Drawing.Size(129, 17);
            this.lblMechPwCaption.TabIndex = 24;
            this.lblMechPwCaption.Tag = "muted";
            this.lblMechPwCaption.Text = "INITIAL PASSWORD";
            // 
            // pnlCustomers
            // 
            this.pnlCustomers.Controls.Add(this.pnlCustFilter);
            this.pnlCustomers.Controls.Add(this.pnlCustList);
            this.pnlCustomers.Controls.Add(this.pnlCustDetail);
            this.pnlCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCustomers.Location = new System.Drawing.Point(0, 72);
            this.pnlCustomers.Name = "pnlCustomers";
            this.pnlCustomers.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.pnlCustomers.Size = new System.Drawing.Size(958, 574);
            this.pnlCustomers.TabIndex = 8;
            this.pnlCustomers.Tag = "bg";
            // 
            // pnlCustFilter
            // 
            this.pnlCustFilter.Controls.Add(this.lblCustSearchCaption);
            this.pnlCustFilter.Controls.Add(this.txtCustSearch);
            this.pnlCustFilter.Controls.Add(this.lblCustStatusCaption);
            this.pnlCustFilter.Controls.Add(this.cmbCustFilter);
            this.pnlCustFilter.Controls.Add(this.btnSearchCust);
            this.pnlCustFilter.Controls.Add(this.btnResetCust);
            this.pnlCustFilter.Location = new System.Drawing.Point(24, 20);
            this.pnlCustFilter.Name = "pnlCustFilter";
            this.pnlCustFilter.Size = new System.Drawing.Size(912, 64);
            this.pnlCustFilter.TabIndex = 0;
            // 
            // lblCustSearchCaption
            // 
            this.lblCustSearchCaption.AutoSize = true;
            this.lblCustSearchCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblCustSearchCaption.Location = new System.Drawing.Point(16, 8);
            this.lblCustSearchCaption.Name = "lblCustSearchCaption";
            this.lblCustSearchCaption.Size = new System.Drawing.Size(57, 17);
            this.lblCustSearchCaption.TabIndex = 0;
            this.lblCustSearchCaption.Tag = "muted";
            this.lblCustSearchCaption.Text = "SEARCH";
            // 
            // txtCustSearch
            // 
            this.txtCustSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtCustSearch.Location = new System.Drawing.Point(16, 26);
            this.txtCustSearch.MaxLength = 50;
            this.txtCustSearch.Name = "txtCustSearch";
            this.txtCustSearch.Size = new System.Drawing.Size(300, 31);
            this.txtCustSearch.TabIndex = 1;
            // 
            // lblCustStatusCaption
            // 
            this.lblCustStatusCaption.AutoSize = true;
            this.lblCustStatusCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblCustStatusCaption.Location = new System.Drawing.Point(332, 8);
            this.lblCustStatusCaption.Name = "lblCustStatusCaption";
            this.lblCustStatusCaption.Size = new System.Drawing.Size(70, 17);
            this.lblCustStatusCaption.TabIndex = 2;
            this.lblCustStatusCaption.Tag = "muted";
            this.lblCustStatusCaption.Text = "ACCOUNT";
            // 
            // cmbCustFilter
            // 
            this.cmbCustFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.cmbCustFilter.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbCustFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCustFilter.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmbCustFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(232)))), ((int)(((byte)(235)))));
            this.cmbCustFilter.FormattingEnabled = true;
            this.cmbCustFilter.ItemHeight = 21;
            this.cmbCustFilter.Location = new System.Drawing.Point(332, 26);
            this.cmbCustFilter.Name = "cmbCustFilter";
            this.cmbCustFilter.Size = new System.Drawing.Size(160, 27);
            this.cmbCustFilter.TabIndex = 2;
            // 
            // btnSearchCust
            // 
            this.btnSearchCust.Location = new System.Drawing.Point(508, 24);
            this.btnSearchCust.Name = "btnSearchCust";
            this.btnSearchCust.Size = new System.Drawing.Size(100, 30);
            this.btnSearchCust.TabIndex = 3;
            this.btnSearchCust.Text = "Search";
            this.btnSearchCust.UseVisualStyleBackColor = true;
            // 
            // btnResetCust
            // 
            this.btnResetCust.Location = new System.Drawing.Point(620, 24);
            this.btnResetCust.Name = "btnResetCust";
            this.btnResetCust.Size = new System.Drawing.Size(100, 30);
            this.btnResetCust.TabIndex = 4;
            this.btnResetCust.Tag = "secondary";
            this.btnResetCust.Text = "Reset";
            this.btnResetCust.UseVisualStyleBackColor = true;
            // 
            // pnlCustList
            // 
            this.pnlCustList.Controls.Add(this.lblNoCustomers);
            this.pnlCustList.Controls.Add(this.lblCustListTitle);
            this.pnlCustList.Controls.Add(this.lblCustCount);
            this.pnlCustList.Controls.Add(this.dgvCustomers);
            this.pnlCustList.Location = new System.Drawing.Point(24, 100);
            this.pnlCustList.Name = "pnlCustList";
            this.pnlCustList.Size = new System.Drawing.Size(560, 462);
            this.pnlCustList.TabIndex = 2;
            // 
            // lblNoCustomers
            // 
            this.lblNoCustomers.Location = new System.Drawing.Point(16, 150);
            this.lblNoCustomers.Name = "lblNoCustomers";
            this.lblNoCustomers.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblNoCustomers.Size = new System.Drawing.Size(528, 60);
            this.lblNoCustomers.TabIndex = 3;
            this.lblNoCustomers.Tag = "muted";
            this.lblNoCustomers.Text = "No customers found.";
            this.lblNoCustomers.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblNoCustomers.Visible = false;
            // 
            // lblCustListTitle
            // 
            this.lblCustListTitle.AutoSize = true;
            this.lblCustListTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCustListTitle.Location = new System.Drawing.Point(16, 14);
            this.lblCustListTitle.Name = "lblCustListTitle";
            this.lblCustListTitle.Size = new System.Drawing.Size(134, 25);
            this.lblCustListTitle.TabIndex = 0;
            this.lblCustListTitle.Text = "All Customers";
            // 
            // lblCustCount
            // 
            this.lblCustCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCustCount.Location = new System.Drawing.Point(444, 17);
            this.lblCustCount.Name = "lblCustCount";
            this.lblCustCount.Size = new System.Drawing.Size(100, 20);
            this.lblCustCount.TabIndex = 1;
            this.lblCustCount.Tag = "muted";
            this.lblCustCount.Text = "0 customers";
            this.lblCustCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dgvCustomers
            // 
            this.dgvCustomers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCustomers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCustomers.Location = new System.Drawing.Point(1, 48);
            this.dgvCustomers.Name = "dgvCustomers";
            this.dgvCustomers.RowHeadersWidth = 51;
            this.dgvCustomers.RowTemplate.Height = 27;
            this.dgvCustomers.Size = new System.Drawing.Size(558, 413);
            this.dgvCustomers.TabIndex = 2;
            // 
            // pnlCustDetail
            // 
            this.pnlCustDetail.Controls.Add(this.dgvCustVehicles);
            this.pnlCustDetail.Controls.Add(this.lblCustVehCaption);
            this.pnlCustDetail.Controls.Add(this.lblCustDetailTitle);
            this.pnlCustDetail.Controls.Add(this.lblCustName);
            this.pnlCustDetail.Controls.Add(this.lblCustTag);
            this.pnlCustDetail.Controls.Add(this.lblCustInfo);
            this.pnlCustDetail.Controls.Add(this.lblCustMessage);
            this.pnlCustDetail.Controls.Add(this.btnToggleCust);
            this.pnlCustDetail.Location = new System.Drawing.Point(600, 100);
            this.pnlCustDetail.Name = "pnlCustDetail";
            this.pnlCustDetail.Size = new System.Drawing.Size(336, 462);
            this.pnlCustDetail.TabIndex = 1;
            // 
            // lblCustVehCaption
            // 
            this.lblCustVehCaption.AutoSize = true;
            this.lblCustVehCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblCustVehCaption.Location = new System.Drawing.Point(20, 168);
            this.lblCustVehCaption.Name = "lblCustVehCaption";
            this.lblCustVehCaption.Size = new System.Drawing.Size(67, 17);
            this.lblCustVehCaption.TabIndex = 18;
            this.lblCustVehCaption.Tag = "muted";
            this.lblCustVehCaption.Text = "VEHICLES";
            // 
            // lblCustDetailTitle
            // 
            this.lblCustDetailTitle.AutoSize = true;
            this.lblCustDetailTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCustDetailTitle.Location = new System.Drawing.Point(20, 16);
            this.lblCustDetailTitle.Name = "lblCustDetailTitle";
            this.lblCustDetailTitle.Size = new System.Drawing.Size(162, 25);
            this.lblCustDetailTitle.TabIndex = 0;
            this.lblCustDetailTitle.Text = "Customer Details";
            // 
            // lblCustName
            // 
            this.lblCustName.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblCustName.Location = new System.Drawing.Point(20, 42);
            this.lblCustName.Name = "lblCustName";
            this.lblCustName.Size = new System.Drawing.Size(296, 22);
            this.lblCustName.TabIndex = 1;
            this.lblCustName.Tag = "";
            this.lblCustName.Text = "No customer selected";
            // 
            // lblCustTag
            // 
            this.lblCustTag.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCustTag.Location = new System.Drawing.Point(20, 64);
            this.lblCustTag.Name = "lblCustTag";
            this.lblCustTag.Size = new System.Drawing.Size(296, 18);
            this.lblCustTag.TabIndex = 2;
            this.lblCustTag.Tag = "cyan";
            // 
            // lblCustInfo
            // 
            this.lblCustInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCustInfo.Location = new System.Drawing.Point(20, 88);
            this.lblCustInfo.Name = "lblCustInfo";
            this.lblCustInfo.Size = new System.Drawing.Size(296, 74);
            this.lblCustInfo.TabIndex = 4;
            this.lblCustInfo.Tag = "";
            // 
            // lblCustMessage
            // 
            this.lblCustMessage.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCustMessage.Location = new System.Drawing.Point(20, 380);
            this.lblCustMessage.Name = "lblCustMessage";
            this.lblCustMessage.Size = new System.Drawing.Size(296, 28);
            this.lblCustMessage.TabIndex = 12;
            this.lblCustMessage.Tag = "error";
            // 
            // btnToggleCust
            // 
            this.btnToggleCust.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnToggleCust.Location = new System.Drawing.Point(20, 414);
            this.btnToggleCust.Name = "btnToggleCust";
            this.btnToggleCust.Size = new System.Drawing.Size(296, 36);
            this.btnToggleCust.TabIndex = 9;
            this.btnToggleCust.Tag = "dangeroutline";
            this.btnToggleCust.Text = "Deactivate Account";
            this.btnToggleCust.UseVisualStyleBackColor = true;
            // 
            // dgvCustVehicles
            // 
            this.dgvCustVehicles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCustVehicles.Location = new System.Drawing.Point(20, 186);
            this.dgvCustVehicles.Name = "dgvCustVehicles";
            this.dgvCustVehicles.RowHeadersWidth = 51;
            this.dgvCustVehicles.RowTemplate.Height = 27;
            this.dgvCustVehicles.Size = new System.Drawing.Size(296, 184);
            this.dgvCustVehicles.TabIndex = 19;
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1178, 672);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "AdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AutoCare | Admin Dashboard";
            this.pnlSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picBrand)).EndInit();
            this.pnlUser.ResumeLayout(false);
            this.pnlUser.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlReports.ResumeLayout(false);
            this.pnlHistoryDetail.ResumeLayout(false);
            this.pnlHistoryDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistoryParts)).EndInit();
            this.pnlHistoryList.ResumeLayout(false);
            this.pnlHistoryList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
            this.pnlAccount.ResumeLayout(false);
            this.pnlAccountCard.ResumeLayout(false);
            this.pnlAccountCard.PerformLayout();
            this.pnlPasswordCard.ResumeLayout(false);
            this.pnlPasswordCard.PerformLayout();
            this.pnlJobs.ResumeLayout(false);
            this.pnlJobDetail.ResumeLayout(false);
            this.pnlJobDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJobParts)).EndInit();
            this.pnlJobList.ResumeLayout(false);
            this.pnlJobList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJobs)).EndInit();
            this.pnlJobFilter.ResumeLayout(false);
            this.pnlJobFilter.PerformLayout();
            this.pnlOverview.ResumeLayout(false);
            this.pnlOverview.PerformLayout();
            this.pnlQuick.ResumeLayout(false);
            this.pnlQuick.PerformLayout();
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.pnlParts.ResumeLayout(false);
            this.pnlParts.PerformLayout();
            this.cardPanel1.ResumeLayout(false);
            this.cardPanel1.PerformLayout();
            this.pnlServices.ResumeLayout(false);
            this.pnlServices.PerformLayout();
            this.cardPanel2.ResumeLayout(false);
            this.cardPanel2.PerformLayout();
            this.pnlMechanics.ResumeLayout(false);
            this.pnlMechFilter.ResumeLayout(false);
            this.pnlMechFilter.PerformLayout();
            this.pnlMechList.ResumeLayout(false);
            this.pnlMechList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMechanics)).EndInit();
            this.pnlMechForm.ResumeLayout(false);
            this.pnlMechForm.PerformLayout();
            this.pnlCustomers.ResumeLayout(false);
            this.pnlCustFilter.ResumeLayout(false);
            this.pnlCustFilter.PerformLayout();
            this.pnlCustList.ResumeLayout(false);
            this.pnlCustList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).EndInit();
            this.pnlCustDetail.ResumeLayout(false);
            this.pnlCustDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustVehicles)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.PictureBox picBrand;
        private System.Windows.Forms.Label lblWorkspace;
        private System.Windows.Forms.Panel pnlBrandLine;
        private Helpers.NavButton btnMenuOverview;
        private Helpers.NavButton btnMenuMechanics;
        private Helpers.NavButton btnMenuCustomers;
        private Helpers.NavButton btnMenuServices;
        private System.Windows.Forms.Panel pnlUser;
        private System.Windows.Forms.Panel pnlUserLine;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblUserEmail;
        private Helpers.FlatButton btnSignOut;
        private System.Windows.Forms.Panel pnlSidebarLine;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlReports;
        private Helpers.CardPanel pnlHistoryDetail;
        private System.Windows.Forms.DataGridView dgvHistoryParts;
        private System.Windows.Forms.Label lblHistPartsCaption;
        private Helpers.StatCard cardHistValue;
        private Helpers.StatCard cardHistAwaiting;
        private Helpers.StatCard cardHistPaid;
        private Helpers.StatCard cardHistJobs;
        private System.Windows.Forms.Label lblSummaryTitle;
        private Helpers.CardPanel pnlHistoryList;
        private System.Windows.Forms.DataGridView dgvHistory;
        private System.Windows.Forms.Label lblHistoryCount;
        private System.Windows.Forms.Label lblHistoryListTitle;
        private System.Windows.Forms.Panel pnlAccount;
        private Helpers.CardPanel pnlAccountCard;
        private System.Windows.Forms.Label lblSlotInfo;
        private Helpers.DarkComboBox cmbAvailability;
        private System.Windows.Forms.Label lblAvailCaption;
        private System.Windows.Forms.TextBox txtProfExp;
        private System.Windows.Forms.Label lblProfExpCaption;
        private System.Windows.Forms.TextBox txtProfSpec;
        private System.Windows.Forms.Label lblProfSpecCaption;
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
        private System.Windows.Forms.Panel pnlJobs;
        private Helpers.CardPanel pnlJobDetail;
        private Helpers.FlatButton btnCompleteJob;
        private Helpers.FlatButton btnStartJob;
        private System.Windows.Forms.Label lblJobMessage;
        private Helpers.FlatButton btnAddPart;
        private Helpers.DarkComboBox cmbQty;
        private Helpers.DarkComboBox cmbPart;
        private System.Windows.Forms.Label lblAddPartCaption;
        private System.Windows.Forms.DataGridView dgvJobParts;
        private System.Windows.Forms.Label lblPartsCaption;
        private System.Windows.Forms.Label lblJobInfo;
        private System.Windows.Forms.Label lblJobTag;
        private System.Windows.Forms.Label lblJobName;
        private System.Windows.Forms.Label lblJobDetailTitle;
        private Helpers.CardPanel pnlJobList;
        private System.Windows.Forms.Label lblNoJobs;
        private System.Windows.Forms.Label lblJobListTitle;
        private System.Windows.Forms.Label lblJobCount;
        private System.Windows.Forms.DataGridView dgvJobs;
        private Helpers.CardPanel pnlJobFilter;
        private System.Windows.Forms.Label lblJobSearchCaption;
        private System.Windows.Forms.TextBox txtJobSearch;
        private System.Windows.Forms.Label lblJobStatusCaption;
        private Helpers.DarkComboBox cmbJobFilter;
        private Helpers.FlatButton btnSearchJob;
        private Helpers.FlatButton btnResetJob;
        private System.Windows.Forms.Panel pnlOverview;
        private System.Windows.Forms.FlowLayoutPanel flowJobs;
        private System.Windows.Forms.Label lblRecentTitle;
        private Helpers.CardPanel pnlQuick;
        private Helpers.FlatButton btnQuickParts;
        private Helpers.FlatButton btnQuickAddMech;
        private Helpers.FlatButton btnQuickAssign;
        private System.Windows.Forms.Label lblQuick;
        private Helpers.StatCard cardLowStock;
        private Helpers.StatCard cardRevenue;
        private Helpers.StatCard cardActive;
        private Helpers.StatCard cardPending;
        private Helpers.StatCard cardMechanics;
        private Helpers.StatCard cardCustomers;
        private System.Windows.Forms.Panel pnlTopBar;
        private Helpers.FlatButton btnChangePassword;
        private System.Windows.Forms.Label lblPageSubtitle;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Panel pnlTopLine;
        private System.Windows.Forms.Panel pnlStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Panel pnlServices;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2;
        private System.Windows.Forms.Label label3;
        private Helpers.CardPanel cardPanel2;
        private Helpers.FlatButton flatButton4;
        private Helpers.FlatButton flatButton5;
        private Helpers.FlatButton flatButton6;
        private System.Windows.Forms.Label label4;
        private Helpers.StatCard statCard7;
        private Helpers.StatCard statCard8;
        private Helpers.StatCard statCard9;
        private Helpers.StatCard statCard10;
        private Helpers.StatCard statCard11;
        private Helpers.StatCard statCard12;
        private System.Windows.Forms.Panel pnlParts;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label label1;
        private Helpers.CardPanel cardPanel1;
        private Helpers.FlatButton flatButton1;
        private Helpers.FlatButton flatButton2;
        private Helpers.FlatButton flatButton3;
        private System.Windows.Forms.Label label2;
        private Helpers.StatCard statCard1;
        private Helpers.StatCard statCard2;
        private Helpers.StatCard statCard3;
        private Helpers.StatCard statCard4;
        private Helpers.StatCard statCard5;
        private Helpers.StatCard statCard6;
        private Helpers.NavButton btnMenuParts;
        private Helpers.NavButton btnMenuJobs;
        private Helpers.NavButton btnMenuReports;
        private Helpers.NavButton btnMenuAccount;
        private System.Windows.Forms.Label lblNoPending;
        private System.Windows.Forms.Panel pnlMechanics;
        private Helpers.CardPanel pnlMechFilter;
        private System.Windows.Forms.Label lblMechSearchCaption;
        private System.Windows.Forms.TextBox txtMechSearch;
        private System.Windows.Forms.Label lblMechStatusCaption;
        private Helpers.DarkComboBox cmbMechFilter;
        private Helpers.FlatButton btnSearchMech;
        private Helpers.FlatButton btnResetMech;
        private Helpers.CardPanel pnlMechList;
        private System.Windows.Forms.Label lblNoMechanics;
        private System.Windows.Forms.Label lblMechListTitle;
        private System.Windows.Forms.Label lblMechCount;
        private System.Windows.Forms.DataGridView dgvMechanics;
        private Helpers.CardPanel pnlMechForm;
        private System.Windows.Forms.Label lblMechFormTitle;
        private System.Windows.Forms.Label lblMechFormHint;
        private System.Windows.Forms.Label lblMechNameCaption;
        private System.Windows.Forms.TextBox txtMechName;
        private System.Windows.Forms.Label lblMechEmailCaption;
        private System.Windows.Forms.Label lblMechMessage;
        private Helpers.FlatButton btnAddMech;
        private Helpers.FlatButton btnUpdateMech;
        private Helpers.FlatButton btnToggleMech;
        private Helpers.FlatButton btnClearMech;
        private System.Windows.Forms.TextBox txtMechEmail;
        private System.Windows.Forms.TextBox txtMechSpec;
        private System.Windows.Forms.Label lblMechPhoneCaption;
        private System.Windows.Forms.TextBox txtMechPhone;
        private System.Windows.Forms.Label lblMechSpecCaption;
        private Helpers.DarkComboBox cmbMechExp;
        private System.Windows.Forms.TextBox txtMechPw;
        private System.Windows.Forms.Label lblMechPwCaption;
        private System.Windows.Forms.Label lblMechExpCaption;
        private System.Windows.Forms.Panel pnlCustomers;
        private Helpers.CardPanel pnlCustFilter;
        private System.Windows.Forms.Label lblCustSearchCaption;
        private System.Windows.Forms.TextBox txtCustSearch;
        private System.Windows.Forms.Label lblCustStatusCaption;
        private Helpers.DarkComboBox cmbCustFilter;
        private Helpers.FlatButton btnSearchCust;
        private Helpers.FlatButton btnResetCust;
        private Helpers.CardPanel pnlCustList;
        private System.Windows.Forms.Label lblNoCustomers;
        private System.Windows.Forms.Label lblCustListTitle;
        private System.Windows.Forms.Label lblCustCount;
        private System.Windows.Forms.DataGridView dgvCustomers;
        private Helpers.CardPanel pnlCustDetail;
        private System.Windows.Forms.Label lblCustVehCaption;
        private System.Windows.Forms.Label lblCustDetailTitle;
        private System.Windows.Forms.Label lblCustName;
        private System.Windows.Forms.Label lblCustTag;
        private System.Windows.Forms.Label lblCustInfo;
        private System.Windows.Forms.Label lblCustMessage;
        private Helpers.FlatButton btnToggleCust;
        private System.Windows.Forms.DataGridView dgvCustVehicles;
    }
}
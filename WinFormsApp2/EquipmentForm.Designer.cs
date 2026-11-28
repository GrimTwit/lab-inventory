namespace WinFormsApp2
{
    partial class EquipmentForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.borderlessForm = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.pnlSide = new Guna.UI2.WinForms.Guna2GradientPanel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblLogoSub = new System.Windows.Forms.Label();
            this.btnNavDashboard = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavEquipment = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavBorrow = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavMaintenance = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavBorrowers = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavReports = new Guna.UI2.WinForms.Guna2Button();
            this.lblUser = new System.Windows.Forms.Label();
            this.btnLogout = new Guna.UI2.WinForms.Guna2Button();
            this.ctlClose = new Guna.UI2.WinForms.Guna2ControlBox();
            this.ctlMin = new Guna.UI2.WinForms.Guna2ControlBox();
            this.lblHeader = new System.Windows.Forms.Label();
            this.txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
            this.cboCategory = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cboStatus = new Guna.UI2.WinForms.Guna2ComboBox();
            this.dgvEquipment = new Guna.UI2.WinForms.Guna2DataGridView();
            this.colTag = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLocation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblCount = new System.Windows.Forms.Label();
            this.pnlDetails = new Guna.UI2.WinForms.Guna2Panel();
            this.lblDetailsTitle = new System.Windows.Forms.Label();
            this.lblTag = new System.Windows.Forms.Label();
            this.txtTag = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblItemCategory = new System.Windows.Forms.Label();
            this.cboItemCategory = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblItemLocation = new System.Windows.Forms.Label();
            this.cboItemLocation = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblItemStatus = new System.Windows.Forms.Label();
            this.cboItemStatus = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblItemCondition = new System.Windows.Forms.Label();
            this.cboItemCondition = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btnAdd = new Guna.UI2.WinForms.Guna2Button();
            this.btnUpdate = new Guna.UI2.WinForms.Guna2Button();
            this.btnDelete = new Guna.UI2.WinForms.Guna2Button();
            this.btnClear = new Guna.UI2.WinForms.Guna2Button();
            this.btnImport = new Guna.UI2.WinForms.Guna2Button();
            this.btnTemplate = new Guna.UI2.WinForms.Guna2Button();
            this.btnLists = new Guna.UI2.WinForms.Guna2Button();
            this.pnlSide.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEquipment)).BeginInit();
            this.pnlDetails.SuspendLayout();
            this.SuspendLayout();
            //
            // borderlessForm
            //
            this.borderlessForm.BorderRadius = 18;
            this.borderlessForm.ContainerControl = this;
            this.borderlessForm.DockIndicatorTransparencyValue = 0.6D;
            this.borderlessForm.TransparentWhileDrag = true;
            //
            // pnlSide
            //
            this.pnlSide.Controls.Add(this.lblLogo);
            this.pnlSide.Controls.Add(this.lblLogoSub);
            this.pnlSide.Controls.Add(this.btnNavDashboard);
            this.pnlSide.Controls.Add(this.btnNavEquipment);
            this.pnlSide.Controls.Add(this.btnNavBorrow);
            this.pnlSide.Controls.Add(this.btnNavMaintenance);
            this.pnlSide.Controls.Add(this.btnNavBorrowers);
            this.pnlSide.Controls.Add(this.btnNavReports);
            this.pnlSide.Controls.Add(this.lblUser);
            this.pnlSide.Controls.Add(this.btnLogout);
            this.pnlSide.FillColor = System.Drawing.Color.FromArgb(22, 101, 52);
            this.pnlSide.FillColor2 = System.Drawing.Color.FromArgb(20, 83, 45);
            this.pnlSide.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.pnlSide.Location = new System.Drawing.Point(0, 0);
            this.pnlSide.Name = "pnlSide";
            this.pnlSide.Size = new System.Drawing.Size(229, 669);
            this.pnlSide.TabIndex = 0;
            //
            // lblLogo
            //
            this.lblLogo.BackColor = System.Drawing.Color.Transparent;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(19, 25);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(194, 32);
            this.lblLogo.Text = "Lab Inventory";
            //
            // lblLogoSub
            //
            this.lblLogoSub.BackColor = System.Drawing.Color.Transparent;
            this.lblLogoSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLogoSub.ForeColor = System.Drawing.Color.FromArgb(220, 252, 231);
            this.lblLogoSub.Location = new System.Drawing.Point(21, 58);
            this.lblLogoSub.Name = "lblLogoSub";
            this.lblLogoSub.Size = new System.Drawing.Size(194, 21);
            this.lblLogoSub.Text = "Equipment management";
            //
            // btnNavDashboard
            //
            this.btnNavDashboard.BorderRadius = 9;
            this.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavDashboard.FillColor = System.Drawing.Color.Transparent;
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnNavDashboard.ForeColor = System.Drawing.Color.White;
            this.btnNavDashboard.HoverState.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnNavDashboard.Location = new System.Drawing.Point(14, 106);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Size = new System.Drawing.Size(201, 42);
            this.btnNavDashboard.TabIndex = 0;
            this.btnNavDashboard.Text = "Dashboard";
            this.btnNavDashboard.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavDashboard.TextOffset = new System.Drawing.Point(14, 0);
            //
            // btnNavEquipment
            //
            this.btnNavEquipment.BorderRadius = 9;
            this.btnNavEquipment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavEquipment.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnNavEquipment.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnNavEquipment.ForeColor = System.Drawing.Color.White;
            this.btnNavEquipment.HoverState.FillColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnNavEquipment.Location = new System.Drawing.Point(14, 155);
            this.btnNavEquipment.Name = "btnNavEquipment";
            this.btnNavEquipment.Size = new System.Drawing.Size(201, 42);
            this.btnNavEquipment.TabIndex = 1;
            this.btnNavEquipment.Text = "Equipment";
            this.btnNavEquipment.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavEquipment.TextOffset = new System.Drawing.Point(14, 0);
            //
            // btnNavBorrow
            //
            this.btnNavBorrow.BorderRadius = 9;
            this.btnNavBorrow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavBorrow.FillColor = System.Drawing.Color.Transparent;
            this.btnNavBorrow.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnNavBorrow.ForeColor = System.Drawing.Color.White;
            this.btnNavBorrow.HoverState.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnNavBorrow.Location = new System.Drawing.Point(14, 204);
            this.btnNavBorrow.Name = "btnNavBorrow";
            this.btnNavBorrow.Size = new System.Drawing.Size(201, 42);
            this.btnNavBorrow.TabIndex = 2;
            this.btnNavBorrow.Text = "Borrow / return";
            this.btnNavBorrow.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavBorrow.TextOffset = new System.Drawing.Point(14, 0);
            //
            // btnNavMaintenance
            //
            this.btnNavMaintenance.BorderRadius = 9;
            this.btnNavMaintenance.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavMaintenance.FillColor = System.Drawing.Color.Transparent;
            this.btnNavMaintenance.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnNavMaintenance.ForeColor = System.Drawing.Color.White;
            this.btnNavMaintenance.HoverState.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnNavMaintenance.Location = new System.Drawing.Point(14, 253);
            this.btnNavMaintenance.Name = "btnNavMaintenance";
            this.btnNavMaintenance.Size = new System.Drawing.Size(201, 42);
            this.btnNavMaintenance.TabIndex = 3;
            this.btnNavMaintenance.Text = "Maintenance";
            this.btnNavMaintenance.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavMaintenance.TextOffset = new System.Drawing.Point(14, 0);
            //
            // btnNavBorrowers
            //
            this.btnNavBorrowers.BorderRadius = 9;
            this.btnNavBorrowers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavBorrowers.FillColor = System.Drawing.Color.Transparent;
            this.btnNavBorrowers.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnNavBorrowers.ForeColor = System.Drawing.Color.White;
            this.btnNavBorrowers.HoverState.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnNavBorrowers.Location = new System.Drawing.Point(14, 302);
            this.btnNavBorrowers.Name = "btnNavBorrowers";
            this.btnNavBorrowers.Size = new System.Drawing.Size(201, 42);
            this.btnNavBorrowers.TabIndex = 4;
            this.btnNavBorrowers.Text = "Borrowers";
            this.btnNavBorrowers.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavBorrowers.TextOffset = new System.Drawing.Point(14, 0);
            //
            // btnNavReports
            //
            this.btnNavReports.BorderRadius = 9;
            this.btnNavReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavReports.FillColor = System.Drawing.Color.Transparent;
            this.btnNavReports.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnNavReports.ForeColor = System.Drawing.Color.White;
            this.btnNavReports.HoverState.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnNavReports.Location = new System.Drawing.Point(14, 351);
            this.btnNavReports.Name = "btnNavReports";
            this.btnNavReports.Size = new System.Drawing.Size(201, 42);
            this.btnNavReports.TabIndex = 5;
            this.btnNavReports.Text = "Reports";
            this.btnNavReports.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavReports.TextOffset = new System.Drawing.Point(14, 0);
            //
            // lblUser
            //
            this.lblUser.BackColor = System.Drawing.Color.Transparent;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(220, 252, 231);
            this.lblUser.Location = new System.Drawing.Point(21, 584);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(194, 23);
            this.lblUser.Text = "Signed in: Admin";
            //
            // btnLogout
            //
            this.btnLogout.BorderRadius = 9;
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FillColor = System.Drawing.Color.FromArgb(14, 60, 34);
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.HoverState.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnLogout.Location = new System.Drawing.Point(14, 614);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(201, 39);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = "Log out";
            //
            // ctlClose
            //
            this.ctlClose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.ctlClose.FillColor = System.Drawing.Color.Transparent;
            this.ctlClose.HoverState.FillColor = System.Drawing.Color.Transparent;
            this.ctlClose.HoverState.IconColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.ctlClose.IconColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.ctlClose.Location = new System.Drawing.Point(1081, 9);
            this.ctlClose.Name = "ctlClose";
            this.ctlClose.Size = new System.Drawing.Size(37, 28);
            this.ctlClose.TabStop = false;
            //
            // ctlMin
            //
            this.ctlMin.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.ctlMin.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MinimizeBox;
            this.ctlMin.FillColor = System.Drawing.Color.Transparent;
            this.ctlMin.HoverState.FillColor = System.Drawing.Color.Transparent;
            this.ctlMin.IconColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.ctlMin.Location = new System.Drawing.Point(1044, 9);
            this.ctlMin.Name = "ctlMin";
            this.ctlMin.Size = new System.Drawing.Size(37, 28);
            this.ctlMin.TabStop = false;
            //
            // lblHeader
            //
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblHeader.Location = new System.Drawing.Point(252, 23);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Text = "Equipment";
            //
            // txtSearch
            //
            this.txtSearch.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.txtSearch.BorderRadius = 9;
            this.txtSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearch.DefaultText = "";
            this.txtSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtSearch.Location = new System.Drawing.Point(255, 84);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search name or tag";
            this.txtSearch.SelectedText = "";
            this.txtSearch.Size = new System.Drawing.Size(225, 38);
            this.txtSearch.TabIndex = 0;
            //
            // cboCategory
            //
            this.cboCategory.BackColor = System.Drawing.Color.Transparent;
            this.cboCategory.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.cboCategory.BorderRadius = 9;
            this.cboCategory.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategory.FocusedColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboCategory.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboCategory.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboCategory.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cboCategory.ItemHeight = 30;
            this.cboCategory.Items.AddRange(new object[] { "All categories", "Optics", "Measuring", "Prep", "Heating", "Glassware", "Sterilizing" });
            this.cboCategory.Location = new System.Drawing.Point(490, 84);
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.Size = new System.Drawing.Size(150, 36);
            this.cboCategory.StartIndex = 0;
            this.cboCategory.TabIndex = 1;
            //
            // cboStatus
            //
            this.cboStatus.BackColor = System.Drawing.Color.Transparent;
            this.cboStatus.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.cboStatus.BorderRadius = 9;
            this.cboStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.FocusedColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboStatus.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboStatus.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cboStatus.ItemHeight = 30;
            this.cboStatus.Items.AddRange(new object[] { "All status", "Available", "Borrowed", "Under repair", "Damaged", "Disposed", "Transferred" });
            this.cboStatus.Location = new System.Drawing.Point(650, 84);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(150, 36);
            this.cboStatus.StartIndex = 0;
            this.cboStatus.TabIndex = 2;
            //
            // dgvEquipment
            //
            this.dgvEquipment.AllowUserToAddRows = false;
            this.dgvEquipment.AllowUserToDeleteRows = false;
            this.dgvEquipment.AllowUserToResizeRows = false;
            this.dgvEquipment.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEquipment.ColumnHeadersHeight = 36;
            this.dgvEquipment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvEquipment.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colTag, this.colName, this.colCategory, this.colLocation, this.colStatus });
            this.dgvEquipment.Location = new System.Drawing.Point(255, 136);
            this.dgvEquipment.Name = "dgvEquipment";
            this.dgvEquipment.ReadOnly = true;
            this.dgvEquipment.RowHeadersVisible = false;
            this.dgvEquipment.RowTemplate.Height = 38;
            this.dgvEquipment.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEquipment.Size = new System.Drawing.Size(545, 480);
            this.dgvEquipment.TabIndex = 3;
            this.dgvEquipment.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.dgvEquipment.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvEquipment.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvEquipment.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(22, 101, 52);
            this.dgvEquipment.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvEquipment.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvEquipment.ThemeStyle.HeaderStyle.Height = 36;
            this.dgvEquipment.ThemeStyle.ReadOnly = true;
            this.dgvEquipment.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvEquipment.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvEquipment.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.dgvEquipment.ThemeStyle.RowsStyle.Height = 38;
            this.dgvEquipment.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(220, 252, 231);
            this.dgvEquipment.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(20, 83, 45);
            //
            // colTag
            //
            this.colTag.FillWeight = 70F;
            this.colTag.HeaderText = "Tag";
            this.colTag.Name = "colTag";
            this.colTag.ReadOnly = true;
            //
            // colName
            //
            this.colName.FillWeight = 130F;
            this.colName.HeaderText = "Name";
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            //
            // colCategory
            //
            this.colCategory.FillWeight = 85F;
            this.colCategory.HeaderText = "Category";
            this.colCategory.Name = "colCategory";
            this.colCategory.ReadOnly = true;
            //
            // colLocation
            //
            this.colLocation.FillWeight = 80F;
            this.colLocation.HeaderText = "Location";
            this.colLocation.Name = "colLocation";
            this.colLocation.ReadOnly = true;
            //
            // colStatus
            //
            this.colStatus.FillWeight = 90F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            //
            // lblCount
            //
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCount.Location = new System.Drawing.Point(255, 626);
            this.lblCount.Name = "lblCount";
            this.lblCount.Text = "7 items";
            //
            // pnlDetails
            //
            this.pnlDetails.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlDetails.BorderRadius = 12;
            this.pnlDetails.BorderThickness = 1;
            this.pnlDetails.Controls.Add(this.lblDetailsTitle);
            this.pnlDetails.Controls.Add(this.lblTag);
            this.pnlDetails.Controls.Add(this.txtTag);
            this.pnlDetails.Controls.Add(this.lblName);
            this.pnlDetails.Controls.Add(this.txtName);
            this.pnlDetails.Controls.Add(this.lblItemCategory);
            this.pnlDetails.Controls.Add(this.cboItemCategory);
            this.pnlDetails.Controls.Add(this.lblItemLocation);
            this.pnlDetails.Controls.Add(this.cboItemLocation);
            this.pnlDetails.Controls.Add(this.lblItemStatus);
            this.pnlDetails.Controls.Add(this.cboItemStatus);
            this.pnlDetails.Controls.Add(this.lblItemCondition);
            this.pnlDetails.Controls.Add(this.cboItemCondition);
            this.pnlDetails.Controls.Add(this.btnAdd);
            this.pnlDetails.Controls.Add(this.btnUpdate);
            this.pnlDetails.Controls.Add(this.btnDelete);
            this.pnlDetails.Controls.Add(this.btnClear);
            this.pnlDetails.FillColor = System.Drawing.Color.White;
            this.pnlDetails.Location = new System.Drawing.Point(815, 84);
            this.pnlDetails.Name = "pnlDetails";
            this.pnlDetails.Size = new System.Drawing.Size(281, 545);
            //
            // lblDetailsTitle
            //
            this.lblDetailsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblDetailsTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblDetailsTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblDetailsTitle.Location = new System.Drawing.Point(16, 12);
            this.lblDetailsTitle.Name = "lblDetailsTitle";
            this.lblDetailsTitle.Size = new System.Drawing.Size(249, 26);
            this.lblDetailsTitle.Text = "Item details";
            //
            // lblTag
            //
            this.lblTag.BackColor = System.Drawing.Color.Transparent;
            this.lblTag.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTag.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblTag.Location = new System.Drawing.Point(16, 46);
            this.lblTag.Name = "lblTag";
            this.lblTag.Size = new System.Drawing.Size(249, 20);
            this.lblTag.Text = "Asset tag";
            //
            // txtTag
            //
            this.txtTag.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.txtTag.BorderRadius = 9;
            this.txtTag.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTag.DefaultText = "";
            this.txtTag.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.txtTag.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtTag.Location = new System.Drawing.Point(16, 68);
            this.txtTag.Name = "txtTag";
            this.txtTag.PlaceholderText = "LAB-008";
            this.txtTag.SelectedText = "";
            this.txtTag.Size = new System.Drawing.Size(249, 36);
            this.txtTag.TabIndex = 0;
            //
            // lblName
            //
            this.lblName.BackColor = System.Drawing.Color.Transparent;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblName.Location = new System.Drawing.Point(16, 110);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(249, 20);
            this.lblName.Text = "Equipment name";
            //
            // txtName
            //
            this.txtName.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.txtName.BorderRadius = 9;
            this.txtName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtName.DefaultText = "";
            this.txtName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtName.Location = new System.Drawing.Point(16, 132);
            this.txtName.Name = "txtName";
            this.txtName.PlaceholderText = "Name";
            this.txtName.SelectedText = "";
            this.txtName.Size = new System.Drawing.Size(249, 36);
            this.txtName.TabIndex = 1;
            //
            // lblItemCategory
            //
            this.lblItemCategory.BackColor = System.Drawing.Color.Transparent;
            this.lblItemCategory.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblItemCategory.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblItemCategory.Location = new System.Drawing.Point(16, 174);
            this.lblItemCategory.Name = "lblItemCategory";
            this.lblItemCategory.Size = new System.Drawing.Size(249, 20);
            this.lblItemCategory.Text = "Category";
            //
            // cboItemCategory
            //
            this.cboItemCategory.BackColor = System.Drawing.Color.Transparent;
            this.cboItemCategory.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.cboItemCategory.BorderRadius = 9;
            this.cboItemCategory.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboItemCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboItemCategory.FocusedColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboItemCategory.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboItemCategory.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboItemCategory.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cboItemCategory.ItemHeight = 30;
            this.cboItemCategory.Items.AddRange(new object[] { "Optics", "Measuring", "Prep", "Heating", "Glassware", "Sterilizing" });
            this.cboItemCategory.Location = new System.Drawing.Point(16, 196);
            this.cboItemCategory.Name = "cboItemCategory";
            this.cboItemCategory.Size = new System.Drawing.Size(249, 36);
            this.cboItemCategory.StartIndex = 0;
            this.cboItemCategory.TabIndex = 2;
            //
            // lblItemLocation
            //
            this.lblItemLocation.BackColor = System.Drawing.Color.Transparent;
            this.lblItemLocation.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblItemLocation.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblItemLocation.Location = new System.Drawing.Point(16, 238);
            this.lblItemLocation.Name = "lblItemLocation";
            this.lblItemLocation.Size = new System.Drawing.Size(249, 20);
            this.lblItemLocation.Text = "Location";
            //
            // cboItemLocation
            //
            this.cboItemLocation.BackColor = System.Drawing.Color.Transparent;
            this.cboItemLocation.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.cboItemLocation.BorderRadius = 9;
            this.cboItemLocation.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboItemLocation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboItemLocation.FocusedColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboItemLocation.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboItemLocation.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboItemLocation.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cboItemLocation.ItemHeight = 30;
            this.cboItemLocation.Items.AddRange(new object[] { "Bio lab", "Chem lab", "Store A", "Cabinet B" });
            this.cboItemLocation.Location = new System.Drawing.Point(16, 260);
            this.cboItemLocation.Name = "cboItemLocation";
            this.cboItemLocation.Size = new System.Drawing.Size(249, 36);
            this.cboItemLocation.StartIndex = 0;
            this.cboItemLocation.TabIndex = 3;
            //
            // lblItemStatus
            //
            this.lblItemStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblItemStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblItemStatus.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblItemStatus.Location = new System.Drawing.Point(16, 302);
            this.lblItemStatus.Name = "lblItemStatus";
            this.lblItemStatus.Size = new System.Drawing.Size(249, 20);
            this.lblItemStatus.Text = "Status";
            //
            // cboItemStatus
            //
            this.cboItemStatus.BackColor = System.Drawing.Color.Transparent;
            this.cboItemStatus.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.cboItemStatus.BorderRadius = 9;
            this.cboItemStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboItemStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboItemStatus.FocusedColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboItemStatus.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboItemStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboItemStatus.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cboItemStatus.ItemHeight = 30;
            this.cboItemStatus.Items.AddRange(new object[] { "Available", "Borrowed", "Under repair", "Damaged", "Disposed" });
            this.cboItemStatus.Location = new System.Drawing.Point(16, 324);
            this.cboItemStatus.Name = "cboItemStatus";
            this.cboItemStatus.Size = new System.Drawing.Size(249, 36);
            this.cboItemStatus.StartIndex = 0;
            this.cboItemStatus.TabIndex = 4;
            //
            // lblItemCondition
            //
            this.lblItemCondition.BackColor = System.Drawing.Color.Transparent;
            this.lblItemCondition.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblItemCondition.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblItemCondition.Location = new System.Drawing.Point(16, 366);
            this.lblItemCondition.Name = "lblItemCondition";
            this.lblItemCondition.Size = new System.Drawing.Size(249, 20);
            this.lblItemCondition.Text = "Condition";
            //
            // cboItemCondition
            //
            this.cboItemCondition.BackColor = System.Drawing.Color.Transparent;
            this.cboItemCondition.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.cboItemCondition.BorderRadius = 9;
            this.cboItemCondition.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboItemCondition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboItemCondition.FocusedColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboItemCondition.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboItemCondition.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboItemCondition.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cboItemCondition.ItemHeight = 30;
            this.cboItemCondition.Items.AddRange(new object[] { "Good", "Fair", "Poor" });
            this.cboItemCondition.Location = new System.Drawing.Point(16, 388);
            this.cboItemCondition.Name = "cboItemCondition";
            this.cboItemCondition.Size = new System.Drawing.Size(249, 36);
            this.cboItemCondition.StartIndex = 0;
            this.cboItemCondition.TabIndex = 5;
            //
            // btnAdd
            //
            this.btnAdd.BorderRadius = 9;
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.HoverState.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnAdd.Location = new System.Drawing.Point(16, 450);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(119, 40);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Text = "Add";
            //
            // btnUpdate
            //
            this.btnUpdate.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnUpdate.BorderRadius = 9;
            this.btnUpdate.BorderThickness = 1;
            this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdate.FillColor = System.Drawing.Color.White;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnUpdate.HoverState.FillColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(146, 450);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(119, 40);
            this.btnUpdate.TabIndex = 7;
            this.btnUpdate.Text = "Update";
            //
            // btnDelete
            //
            this.btnDelete.BorderColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnDelete.BorderRadius = 9;
            this.btnDelete.BorderThickness = 1;
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FillColor = System.Drawing.Color.White;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnDelete.HoverState.FillColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(16, 498);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(119, 40);
            this.btnDelete.TabIndex = 8;
            this.btnDelete.Text = "Delete";
            //
            // btnClear
            //
            this.btnClear.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnClear.BorderRadius = 9;
            this.btnClear.BorderThickness = 1;
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FillColor = System.Drawing.Color.White;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnClear.HoverState.FillColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(146, 498);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(119, 40);
            this.btnClear.TabIndex = 9;
            this.btnClear.Text = "Clear";
            //
            // btnImport
            //
            this.btnImport.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnImport.BorderRadius = 9;
            this.btnImport.BorderThickness = 1;
            this.btnImport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImport.FillColor = System.Drawing.Color.White;
            this.btnImport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnImport.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnImport.HoverState.FillColor = System.Drawing.Color.White;
            this.btnImport.Location = new System.Drawing.Point(895, 34);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(118, 34);
            this.btnImport.TabIndex = 10;
            this.btnImport.Text = "Import file";
            //
            // btnTemplate
            //
            this.btnTemplate.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnTemplate.BorderRadius = 9;
            this.btnTemplate.BorderThickness = 1;
            this.btnTemplate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTemplate.FillColor = System.Drawing.Color.White;
            this.btnTemplate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnTemplate.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnTemplate.HoverState.FillColor = System.Drawing.Color.White;
            this.btnTemplate.Location = new System.Drawing.Point(772, 34);
            this.btnTemplate.Name = "btnTemplate";
            this.btnTemplate.Size = new System.Drawing.Size(113, 34);
            this.btnTemplate.TabIndex = 11;
            this.btnTemplate.Text = "Template";
            //
            // btnLists
            //
            this.btnLists.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnLists.BorderRadius = 9;
            this.btnLists.BorderThickness = 1;
            this.btnLists.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLists.FillColor = System.Drawing.Color.White;
            this.btnLists.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLists.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnLists.HoverState.FillColor = System.Drawing.Color.White;
            this.btnLists.Location = new System.Drawing.Point(560, 34);
            this.btnLists.Name = "btnLists";
            this.btnLists.Size = new System.Drawing.Size(200, 34);
            this.btnLists.TabIndex = 12;
            this.btnLists.Text = "Categories / Locations";
            //
            // EquipmentForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1126, 669);
            this.Controls.Add(this.pnlSide);
            this.Controls.Add(this.ctlClose);
            this.Controls.Add(this.ctlMin);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.cboCategory);
            this.Controls.Add(this.cboStatus);
            this.Controls.Add(this.dgvEquipment);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.pnlDetails);
            this.Controls.Add(this.btnImport);
            this.Controls.Add(this.btnTemplate);
            this.Controls.Add(this.btnLists);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "EquipmentForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Equipment";
            this.pnlSide.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEquipment)).EndInit();
            this.pnlDetails.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm borderlessForm;
        private Guna.UI2.WinForms.Guna2GradientPanel pnlSide;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblLogoSub;
        private Guna.UI2.WinForms.Guna2Button btnNavDashboard;
        private Guna.UI2.WinForms.Guna2Button btnNavEquipment;
        private Guna.UI2.WinForms.Guna2Button btnNavBorrow;
        private Guna.UI2.WinForms.Guna2Button btnNavMaintenance;
        private Guna.UI2.WinForms.Guna2Button btnNavBorrowers;
        private Guna.UI2.WinForms.Guna2Button btnNavReports;
        private System.Windows.Forms.Label lblUser;
        private Guna.UI2.WinForms.Guna2Button btnLogout;
        private Guna.UI2.WinForms.Guna2ControlBox ctlClose;
        private Guna.UI2.WinForms.Guna2ControlBox ctlMin;
        private System.Windows.Forms.Label lblHeader;
        private Guna.UI2.WinForms.Guna2TextBox txtSearch;
        private Guna.UI2.WinForms.Guna2ComboBox cboCategory;
        private Guna.UI2.WinForms.Guna2ComboBox cboStatus;
        private Guna.UI2.WinForms.Guna2DataGridView dgvEquipment;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTag;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLocation;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.Label lblCount;
        private Guna.UI2.WinForms.Guna2Panel pnlDetails;
        private System.Windows.Forms.Label lblDetailsTitle;
        private System.Windows.Forms.Label lblTag;
        private Guna.UI2.WinForms.Guna2TextBox txtTag;
        private System.Windows.Forms.Label lblName;
        private Guna.UI2.WinForms.Guna2TextBox txtName;
        private System.Windows.Forms.Label lblItemCategory;
        private Guna.UI2.WinForms.Guna2ComboBox cboItemCategory;
        private System.Windows.Forms.Label lblItemLocation;
        private Guna.UI2.WinForms.Guna2ComboBox cboItemLocation;
        private System.Windows.Forms.Label lblItemStatus;
        private Guna.UI2.WinForms.Guna2ComboBox cboItemStatus;
        private System.Windows.Forms.Label lblItemCondition;
        private Guna.UI2.WinForms.Guna2ComboBox cboItemCondition;
        private Guna.UI2.WinForms.Guna2Button btnAdd;
        private Guna.UI2.WinForms.Guna2Button btnUpdate;
        private Guna.UI2.WinForms.Guna2Button btnDelete;
        private Guna.UI2.WinForms.Guna2Button btnClear;
        private Guna.UI2.WinForms.Guna2Button btnImport;
        private Guna.UI2.WinForms.Guna2Button btnTemplate;
        private Guna.UI2.WinForms.Guna2Button btnLists;
    }
}

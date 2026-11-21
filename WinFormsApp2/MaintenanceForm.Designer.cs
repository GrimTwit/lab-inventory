namespace WinFormsApp2
{
    partial class MaintenanceForm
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
            this.cboFilterType = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cboFilterState = new Guna.UI2.WinForms.Guna2ComboBox();
            this.dgvMaintenance = new Guna.UI2.WinForms.Guna2DataGridView();
            this.colMEquipment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMLast = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMNext = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMState = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblCount = new System.Windows.Forms.Label();
            this.pnlLog = new Guna.UI2.WinForms.Guna2Panel();
            this.lblLogTitle = new System.Windows.Forms.Label();
            this.lblEquipment = new System.Windows.Forms.Label();
            this.cboEquipment = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cboType = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblServiceDate = new System.Windows.Forms.Label();
            this.dtpService = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblNextDue = new System.Windows.Forms.Label();
            this.dtpNext = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblBy = new System.Windows.Forms.Label();
            this.txtBy = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblCost = new System.Windows.Forms.Label();
            this.txtCost = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();
            this.btnClear = new Guna.UI2.WinForms.Guna2Button();
            this.pnlSide.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaintenance)).BeginInit();
            this.pnlLog.SuspendLayout();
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
            this.btnNavEquipment.FillColor = System.Drawing.Color.Transparent;
            this.btnNavEquipment.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnNavEquipment.ForeColor = System.Drawing.Color.White;
            this.btnNavEquipment.HoverState.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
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
            this.btnNavMaintenance.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnNavMaintenance.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnNavMaintenance.ForeColor = System.Drawing.Color.White;
            this.btnNavMaintenance.HoverState.FillColor = System.Drawing.Color.FromArgb(22, 163, 74);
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
            this.ctlClose.HoverState.FillColor = System.Drawing.Color.FromArgb(232, 17, 35);
            this.ctlClose.HoverState.IconColor = System.Drawing.Color.White;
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
            this.ctlMin.HoverState.FillColor = System.Drawing.Color.FromArgb(220, 252, 231);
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
            this.lblHeader.Text = "Maintenance";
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
            this.txtSearch.PlaceholderText = "Search equipment";
            this.txtSearch.SelectedText = "";
            this.txtSearch.Size = new System.Drawing.Size(225, 38);
            this.txtSearch.TabIndex = 0;
            //
            // cboFilterType
            //
            this.cboFilterType.BackColor = System.Drawing.Color.Transparent;
            this.cboFilterType.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.cboFilterType.BorderRadius = 9;
            this.cboFilterType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboFilterType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterType.FocusedColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboFilterType.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboFilterType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboFilterType.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cboFilterType.ItemHeight = 30;
            this.cboFilterType.Items.AddRange(new object[] { "All types", "Maintenance", "Calibration", "Repair" });
            this.cboFilterType.Location = new System.Drawing.Point(490, 84);
            this.cboFilterType.Name = "cboFilterType";
            this.cboFilterType.Size = new System.Drawing.Size(150, 36);
            this.cboFilterType.StartIndex = 0;
            this.cboFilterType.TabIndex = 1;
            //
            // cboFilterState
            //
            this.cboFilterState.BackColor = System.Drawing.Color.Transparent;
            this.cboFilterState.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.cboFilterState.BorderRadius = 9;
            this.cboFilterState.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboFilterState.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterState.FocusedColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboFilterState.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboFilterState.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboFilterState.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cboFilterState.ItemHeight = 30;
            this.cboFilterState.Items.AddRange(new object[] { "All status", "Overdue", "Due soon", "OK", "In repair" });
            this.cboFilterState.Location = new System.Drawing.Point(650, 84);
            this.cboFilterState.Name = "cboFilterState";
            this.cboFilterState.Size = new System.Drawing.Size(150, 36);
            this.cboFilterState.StartIndex = 0;
            this.cboFilterState.TabIndex = 2;
            //
            // dgvMaintenance
            //
            this.dgvMaintenance.AllowUserToAddRows = false;
            this.dgvMaintenance.AllowUserToDeleteRows = false;
            this.dgvMaintenance.AllowUserToResizeRows = false;
            this.dgvMaintenance.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMaintenance.ColumnHeadersHeight = 36;
            this.dgvMaintenance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvMaintenance.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colMEquipment, this.colMType, this.colMLast, this.colMNext, this.colMState });
            this.dgvMaintenance.Location = new System.Drawing.Point(255, 136);
            this.dgvMaintenance.Name = "dgvMaintenance";
            this.dgvMaintenance.ReadOnly = true;
            this.dgvMaintenance.RowHeadersVisible = false;
            this.dgvMaintenance.RowTemplate.Height = 38;
            this.dgvMaintenance.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMaintenance.Size = new System.Drawing.Size(545, 480);
            this.dgvMaintenance.TabIndex = 3;
            this.dgvMaintenance.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.dgvMaintenance.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvMaintenance.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvMaintenance.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(22, 101, 52);
            this.dgvMaintenance.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvMaintenance.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvMaintenance.ThemeStyle.HeaderStyle.Height = 36;
            this.dgvMaintenance.ThemeStyle.ReadOnly = true;
            this.dgvMaintenance.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvMaintenance.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvMaintenance.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.dgvMaintenance.ThemeStyle.RowsStyle.Height = 38;
            this.dgvMaintenance.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(220, 252, 231);
            this.dgvMaintenance.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(20, 83, 45);
            //
            // colMEquipment
            //
            this.colMEquipment.FillWeight = 120F;
            this.colMEquipment.HeaderText = "Equipment";
            this.colMEquipment.Name = "colMEquipment";
            this.colMEquipment.ReadOnly = true;
            //
            // colMType
            //
            this.colMType.FillWeight = 90F;
            this.colMType.HeaderText = "Type";
            this.colMType.Name = "colMType";
            this.colMType.ReadOnly = true;
            //
            // colMLast
            //
            this.colMLast.FillWeight = 70F;
            this.colMLast.HeaderText = "Last done";
            this.colMLast.Name = "colMLast";
            this.colMLast.ReadOnly = true;
            //
            // colMNext
            //
            this.colMNext.FillWeight = 70F;
            this.colMNext.HeaderText = "Next due";
            this.colMNext.Name = "colMNext";
            this.colMNext.ReadOnly = true;
            //
            // colMState
            //
            this.colMState.FillWeight = 100F;
            this.colMState.HeaderText = "Status";
            this.colMState.Name = "colMState";
            this.colMState.ReadOnly = true;
            //
            // lblCount
            //
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCount.Location = new System.Drawing.Point(255, 626);
            this.lblCount.Name = "lblCount";
            this.lblCount.Text = "5 records";
            //
            // pnlLog
            //
            this.pnlLog.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlLog.BorderRadius = 12;
            this.pnlLog.BorderThickness = 1;
            this.pnlLog.Controls.Add(this.lblLogTitle);
            this.pnlLog.Controls.Add(this.lblEquipment);
            this.pnlLog.Controls.Add(this.cboEquipment);
            this.pnlLog.Controls.Add(this.lblType);
            this.pnlLog.Controls.Add(this.cboType);
            this.pnlLog.Controls.Add(this.lblServiceDate);
            this.pnlLog.Controls.Add(this.dtpService);
            this.pnlLog.Controls.Add(this.lblNextDue);
            this.pnlLog.Controls.Add(this.dtpNext);
            this.pnlLog.Controls.Add(this.lblBy);
            this.pnlLog.Controls.Add(this.txtBy);
            this.pnlLog.Controls.Add(this.lblCost);
            this.pnlLog.Controls.Add(this.txtCost);
            this.pnlLog.Controls.Add(this.lblNotes);
            this.pnlLog.Controls.Add(this.txtNotes);
            this.pnlLog.Controls.Add(this.btnSave);
            this.pnlLog.Controls.Add(this.btnClear);
            this.pnlLog.FillColor = System.Drawing.Color.White;
            this.pnlLog.Location = new System.Drawing.Point(815, 84);
            this.pnlLog.Name = "pnlLog";
            this.pnlLog.Size = new System.Drawing.Size(281, 530);
            //
            // lblLogTitle
            //
            this.lblLogTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblLogTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblLogTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblLogTitle.Location = new System.Drawing.Point(16, 12);
            this.lblLogTitle.Name = "lblLogTitle";
            this.lblLogTitle.Size = new System.Drawing.Size(249, 26);
            this.lblLogTitle.Text = "Log a service";
            //
            // lblEquipment
            //
            this.lblEquipment.BackColor = System.Drawing.Color.Transparent;
            this.lblEquipment.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEquipment.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblEquipment.Location = new System.Drawing.Point(16, 44);
            this.lblEquipment.Name = "lblEquipment";
            this.lblEquipment.Size = new System.Drawing.Size(249, 20);
            this.lblEquipment.Text = "Equipment";
            //
            // cboEquipment
            //
            this.cboEquipment.BackColor = System.Drawing.Color.Transparent;
            this.cboEquipment.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.cboEquipment.BorderRadius = 9;
            this.cboEquipment.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboEquipment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEquipment.FocusedColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboEquipment.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboEquipment.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboEquipment.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cboEquipment.ItemHeight = 30;
            this.cboEquipment.Items.AddRange(new object[] { "LAB-002  -  Analytical balance", "LAB-003  -  Centrifuge C-01", "LAB-004  -  Hot plate H-02", "LAB-006  -  Autoclave A-01", "LAB-007  -  Spectrophotometer S-07" });
            this.cboEquipment.Location = new System.Drawing.Point(16, 64);
            this.cboEquipment.Name = "cboEquipment";
            this.cboEquipment.Size = new System.Drawing.Size(249, 36);
            this.cboEquipment.StartIndex = 0;
            this.cboEquipment.TabIndex = 0;
            //
            // lblType
            //
            this.lblType.BackColor = System.Drawing.Color.Transparent;
            this.lblType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblType.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblType.Location = new System.Drawing.Point(16, 102);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(249, 20);
            this.lblType.Text = "Type";
            //
            // cboType
            //
            this.cboType.BackColor = System.Drawing.Color.Transparent;
            this.cboType.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.cboType.BorderRadius = 9;
            this.cboType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboType.FocusedColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboType.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboType.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cboType.ItemHeight = 30;
            this.cboType.Items.AddRange(new object[] { "Maintenance", "Calibration", "Repair" });
            this.cboType.Location = new System.Drawing.Point(16, 122);
            this.cboType.Name = "cboType";
            this.cboType.Size = new System.Drawing.Size(249, 36);
            this.cboType.StartIndex = 0;
            this.cboType.TabIndex = 1;
            //
            // lblServiceDate
            //
            this.lblServiceDate.BackColor = System.Drawing.Color.Transparent;
            this.lblServiceDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblServiceDate.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblServiceDate.Location = new System.Drawing.Point(16, 160);
            this.lblServiceDate.Name = "lblServiceDate";
            this.lblServiceDate.Size = new System.Drawing.Size(249, 20);
            this.lblServiceDate.Text = "Service date";
            //
            // dtpService
            //
            this.dtpService.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.dtpService.BorderRadius = 9;
            this.dtpService.BorderThickness = 1;
            this.dtpService.Checked = true;
            this.dtpService.CustomFormat = "MMM dd, yyyy";
            this.dtpService.FillColor = System.Drawing.Color.White;
            this.dtpService.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpService.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpService.Location = new System.Drawing.Point(16, 180);
            this.dtpService.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpService.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpService.Name = "dtpService";
            this.dtpService.Size = new System.Drawing.Size(249, 36);
            this.dtpService.TabIndex = 2;
            this.dtpService.Value = new System.DateTime(2026, 11, 22, 0, 0, 0, 0);
            //
            // lblNextDue
            //
            this.lblNextDue.BackColor = System.Drawing.Color.Transparent;
            this.lblNextDue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNextDue.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblNextDue.Location = new System.Drawing.Point(16, 218);
            this.lblNextDue.Name = "lblNextDue";
            this.lblNextDue.Size = new System.Drawing.Size(249, 20);
            this.lblNextDue.Text = "Next due date";
            //
            // dtpNext
            //
            this.dtpNext.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.dtpNext.BorderRadius = 9;
            this.dtpNext.BorderThickness = 1;
            this.dtpNext.Checked = true;
            this.dtpNext.CustomFormat = "MMM dd, yyyy";
            this.dtpNext.FillColor = System.Drawing.Color.White;
            this.dtpNext.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpNext.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNext.Location = new System.Drawing.Point(16, 238);
            this.dtpNext.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpNext.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpNext.Name = "dtpNext";
            this.dtpNext.Size = new System.Drawing.Size(249, 36);
            this.dtpNext.TabIndex = 3;
            this.dtpNext.Value = new System.DateTime(2027, 5, 22, 0, 0, 0, 0);
            //
            // lblBy
            //
            this.lblBy.BackColor = System.Drawing.Color.Transparent;
            this.lblBy.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBy.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblBy.Location = new System.Drawing.Point(16, 276);
            this.lblBy.Name = "lblBy";
            this.lblBy.Size = new System.Drawing.Size(249, 20);
            this.lblBy.Text = "Performed by (technician or vendor)";
            //
            // txtBy
            //
            this.txtBy.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.txtBy.BorderRadius = 9;
            this.txtBy.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtBy.DefaultText = "";
            this.txtBy.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.txtBy.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtBy.Location = new System.Drawing.Point(16, 296);
            this.txtBy.Name = "txtBy";
            this.txtBy.PlaceholderText = "Name";
            this.txtBy.SelectedText = "";
            this.txtBy.Size = new System.Drawing.Size(249, 36);
            this.txtBy.TabIndex = 4;
            //
            // lblCost
            //
            this.lblCost.BackColor = System.Drawing.Color.Transparent;
            this.lblCost.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCost.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCost.Location = new System.Drawing.Point(16, 334);
            this.lblCost.Name = "lblCost";
            this.lblCost.Size = new System.Drawing.Size(249, 20);
            this.lblCost.Text = "Cost";
            //
            // txtCost
            //
            this.txtCost.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.txtCost.BorderRadius = 9;
            this.txtCost.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCost.DefaultText = "";
            this.txtCost.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.txtCost.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtCost.Location = new System.Drawing.Point(16, 354);
            this.txtCost.Name = "txtCost";
            this.txtCost.PlaceholderText = "0.00";
            this.txtCost.SelectedText = "";
            this.txtCost.Size = new System.Drawing.Size(249, 36);
            this.txtCost.TabIndex = 5;
            //
            // lblNotes
            //
            this.lblNotes.BackColor = System.Drawing.Color.Transparent;
            this.lblNotes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNotes.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblNotes.Location = new System.Drawing.Point(16, 392);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(249, 20);
            this.lblNotes.Text = "Notes";
            //
            // txtNotes
            //
            this.txtNotes.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.txtNotes.BorderRadius = 9;
            this.txtNotes.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNotes.DefaultText = "";
            this.txtNotes.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.txtNotes.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtNotes.Location = new System.Drawing.Point(16, 412);
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.PlaceholderText = "Optional";
            this.txtNotes.SelectedText = "";
            this.txtNotes.Size = new System.Drawing.Size(249, 36);
            this.txtNotes.TabIndex = 6;
            //
            // btnSave
            //
            this.btnSave.BorderRadius = 9;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.HoverState.FillColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnSave.Location = new System.Drawing.Point(16, 470);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(119, 40);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Save";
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
            this.btnClear.HoverState.FillColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnClear.Location = new System.Drawing.Point(146, 470);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(119, 40);
            this.btnClear.TabIndex = 8;
            this.btnClear.Text = "Clear";
            //
            // MaintenanceForm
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
            this.Controls.Add(this.cboFilterType);
            this.Controls.Add(this.cboFilterState);
            this.Controls.Add(this.dgvMaintenance);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.pnlLog);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MaintenanceForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Maintenance";
            this.pnlSide.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaintenance)).EndInit();
            this.pnlLog.ResumeLayout(false);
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
        private Guna.UI2.WinForms.Guna2ComboBox cboFilterType;
        private Guna.UI2.WinForms.Guna2ComboBox cboFilterState;
        private Guna.UI2.WinForms.Guna2DataGridView dgvMaintenance;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMEquipment;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMLast;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMNext;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMState;
        private System.Windows.Forms.Label lblCount;
        private Guna.UI2.WinForms.Guna2Panel pnlLog;
        private System.Windows.Forms.Label lblLogTitle;
        private System.Windows.Forms.Label lblEquipment;
        private Guna.UI2.WinForms.Guna2ComboBox cboEquipment;
        private System.Windows.Forms.Label lblType;
        private Guna.UI2.WinForms.Guna2ComboBox cboType;
        private System.Windows.Forms.Label lblServiceDate;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpService;
        private System.Windows.Forms.Label lblNextDue;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpNext;
        private System.Windows.Forms.Label lblBy;
        private Guna.UI2.WinForms.Guna2TextBox txtBy;
        private System.Windows.Forms.Label lblCost;
        private Guna.UI2.WinForms.Guna2TextBox txtCost;
        private System.Windows.Forms.Label lblNotes;
        private Guna.UI2.WinForms.Guna2TextBox txtNotes;
        private Guna.UI2.WinForms.Guna2Button btnSave;
        private Guna.UI2.WinForms.Guna2Button btnClear;
    }
}

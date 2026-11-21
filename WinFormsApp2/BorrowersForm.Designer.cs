namespace WinFormsApp2
{
    partial class BorrowersForm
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
            this.cboFilterLoans = new Guna.UI2.WinForms.Guna2ComboBox();
            this.dgvBorrowers = new Guna.UI2.WinForms.Guna2DataGridView();
            this.colBId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBDepartment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBLoans = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblCount = new System.Windows.Forms.Label();
            this.pnlDetails = new Guna.UI2.WinForms.Guna2Panel();
            this.lblDetailsTitle = new System.Windows.Forms.Label();
            this.lblIdNumber = new System.Windows.Forms.Label();
            this.txtIdNumber = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cboType = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.txtDepartment = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblContact = new System.Windows.Forms.Label();
            this.txtContact = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnAdd = new Guna.UI2.WinForms.Guna2Button();
            this.btnUpdate = new Guna.UI2.WinForms.Guna2Button();
            this.btnDelete = new Guna.UI2.WinForms.Guna2Button();
            this.btnClear = new Guna.UI2.WinForms.Guna2Button();
            this.pnlSide.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBorrowers)).BeginInit();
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
            this.btnNavBorrowers.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnNavBorrowers.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnNavBorrowers.ForeColor = System.Drawing.Color.White;
            this.btnNavBorrowers.HoverState.FillColor = System.Drawing.Color.FromArgb(22, 163, 74);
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
            this.lblHeader.Text = "Borrowers";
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
            this.txtSearch.PlaceholderText = "Search name or ID";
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
            this.cboFilterType.Items.AddRange(new object[] { "All types", "Student", "Teacher", "Staff" });
            this.cboFilterType.Location = new System.Drawing.Point(490, 84);
            this.cboFilterType.Name = "cboFilterType";
            this.cboFilterType.Size = new System.Drawing.Size(150, 36);
            this.cboFilterType.StartIndex = 0;
            this.cboFilterType.TabIndex = 1;
            //
            // cboFilterLoans
            //
            this.cboFilterLoans.BackColor = System.Drawing.Color.Transparent;
            this.cboFilterLoans.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.cboFilterLoans.BorderRadius = 9;
            this.cboFilterLoans.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboFilterLoans.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterLoans.FocusedColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboFilterLoans.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboFilterLoans.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboFilterLoans.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cboFilterLoans.ItemHeight = 30;
            this.cboFilterLoans.Items.AddRange(new object[] { "All borrowers", "With open loans", "No open loans" });
            this.cboFilterLoans.Location = new System.Drawing.Point(650, 84);
            this.cboFilterLoans.Name = "cboFilterLoans";
            this.cboFilterLoans.Size = new System.Drawing.Size(150, 36);
            this.cboFilterLoans.StartIndex = 0;
            this.cboFilterLoans.TabIndex = 2;
            //
            // dgvBorrowers
            //
            this.dgvBorrowers.AllowUserToAddRows = false;
            this.dgvBorrowers.AllowUserToDeleteRows = false;
            this.dgvBorrowers.AllowUserToResizeRows = false;
            this.dgvBorrowers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBorrowers.ColumnHeadersHeight = 36;
            this.dgvBorrowers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvBorrowers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colBId, this.colBName, this.colBType, this.colBDepartment, this.colBLoans });
            this.dgvBorrowers.Location = new System.Drawing.Point(255, 136);
            this.dgvBorrowers.Name = "dgvBorrowers";
            this.dgvBorrowers.ReadOnly = true;
            this.dgvBorrowers.RowHeadersVisible = false;
            this.dgvBorrowers.RowTemplate.Height = 38;
            this.dgvBorrowers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBorrowers.Size = new System.Drawing.Size(545, 480);
            this.dgvBorrowers.TabIndex = 3;
            this.dgvBorrowers.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.dgvBorrowers.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvBorrowers.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvBorrowers.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(22, 101, 52);
            this.dgvBorrowers.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvBorrowers.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvBorrowers.ThemeStyle.HeaderStyle.Height = 36;
            this.dgvBorrowers.ThemeStyle.ReadOnly = true;
            this.dgvBorrowers.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvBorrowers.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvBorrowers.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.dgvBorrowers.ThemeStyle.RowsStyle.Height = 38;
            this.dgvBorrowers.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(220, 252, 231);
            this.dgvBorrowers.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(20, 83, 45);
            //
            // colBId
            //
            this.colBId.FillWeight = 85F;
            this.colBId.HeaderText = "ID number";
            this.colBId.Name = "colBId";
            this.colBId.ReadOnly = true;
            //
            // colBName
            //
            this.colBName.FillWeight = 100F;
            this.colBName.HeaderText = "Name";
            this.colBName.Name = "colBName";
            this.colBName.ReadOnly = true;
            //
            // colBType
            //
            this.colBType.FillWeight = 70F;
            this.colBType.HeaderText = "Type";
            this.colBType.Name = "colBType";
            this.colBType.ReadOnly = true;
            //
            // colBDepartment
            //
            this.colBDepartment.FillWeight = 90F;
            this.colBDepartment.HeaderText = "Department";
            this.colBDepartment.Name = "colBDepartment";
            this.colBDepartment.ReadOnly = true;
            //
            // colBLoans
            //
            this.colBLoans.FillWeight = 65F;
            this.colBLoans.HeaderText = "Loans";
            this.colBLoans.Name = "colBLoans";
            this.colBLoans.ReadOnly = true;
            //
            // lblCount
            //
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCount.Location = new System.Drawing.Point(255, 626);
            this.lblCount.Name = "lblCount";
            this.lblCount.Text = "5 borrowers";
            //
            // pnlDetails
            //
            this.pnlDetails.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlDetails.BorderRadius = 12;
            this.pnlDetails.BorderThickness = 1;
            this.pnlDetails.Controls.Add(this.lblDetailsTitle);
            this.pnlDetails.Controls.Add(this.lblIdNumber);
            this.pnlDetails.Controls.Add(this.txtIdNumber);
            this.pnlDetails.Controls.Add(this.lblFullName);
            this.pnlDetails.Controls.Add(this.txtFullName);
            this.pnlDetails.Controls.Add(this.lblType);
            this.pnlDetails.Controls.Add(this.cboType);
            this.pnlDetails.Controls.Add(this.lblDepartment);
            this.pnlDetails.Controls.Add(this.txtDepartment);
            this.pnlDetails.Controls.Add(this.lblContact);
            this.pnlDetails.Controls.Add(this.txtContact);
            this.pnlDetails.Controls.Add(this.btnAdd);
            this.pnlDetails.Controls.Add(this.btnUpdate);
            this.pnlDetails.Controls.Add(this.btnDelete);
            this.pnlDetails.Controls.Add(this.btnClear);
            this.pnlDetails.FillColor = System.Drawing.Color.White;
            this.pnlDetails.Location = new System.Drawing.Point(815, 84);
            this.pnlDetails.Name = "pnlDetails";
            this.pnlDetails.Size = new System.Drawing.Size(281, 490);
            //
            // lblDetailsTitle
            //
            this.lblDetailsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblDetailsTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblDetailsTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblDetailsTitle.Location = new System.Drawing.Point(16, 12);
            this.lblDetailsTitle.Name = "lblDetailsTitle";
            this.lblDetailsTitle.Size = new System.Drawing.Size(249, 26);
            this.lblDetailsTitle.Text = "Borrower details";
            //
            // lblIdNumber
            //
            this.lblIdNumber.BackColor = System.Drawing.Color.Transparent;
            this.lblIdNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblIdNumber.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblIdNumber.Location = new System.Drawing.Point(16, 46);
            this.lblIdNumber.Name = "lblIdNumber";
            this.lblIdNumber.Size = new System.Drawing.Size(249, 20);
            this.lblIdNumber.Text = "ID number (student or employee)";
            //
            // txtIdNumber
            //
            this.txtIdNumber.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.txtIdNumber.BorderRadius = 9;
            this.txtIdNumber.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtIdNumber.DefaultText = "";
            this.txtIdNumber.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.txtIdNumber.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtIdNumber.Location = new System.Drawing.Point(16, 68);
            this.txtIdNumber.Name = "txtIdNumber";
            this.txtIdNumber.PlaceholderText = "2024-0001";
            this.txtIdNumber.SelectedText = "";
            this.txtIdNumber.Size = new System.Drawing.Size(249, 36);
            this.txtIdNumber.TabIndex = 0;
            //
            // lblFullName
            //
            this.lblFullName.BackColor = System.Drawing.Color.Transparent;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblFullName.Location = new System.Drawing.Point(16, 110);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(249, 20);
            this.lblFullName.Text = "Full name";
            //
            // txtFullName
            //
            this.txtFullName.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.txtFullName.BorderRadius = 9;
            this.txtFullName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFullName.DefaultText = "";
            this.txtFullName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtFullName.Location = new System.Drawing.Point(16, 132);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.PlaceholderText = "Name";
            this.txtFullName.SelectedText = "";
            this.txtFullName.Size = new System.Drawing.Size(249, 36);
            this.txtFullName.TabIndex = 1;
            //
            // lblType
            //
            this.lblType.BackColor = System.Drawing.Color.Transparent;
            this.lblType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblType.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblType.Location = new System.Drawing.Point(16, 174);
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
            this.cboType.Items.AddRange(new object[] { "Student", "Teacher", "Staff" });
            this.cboType.Location = new System.Drawing.Point(16, 196);
            this.cboType.Name = "cboType";
            this.cboType.Size = new System.Drawing.Size(249, 36);
            this.cboType.StartIndex = 0;
            this.cboType.TabIndex = 2;
            //
            // lblDepartment
            //
            this.lblDepartment.BackColor = System.Drawing.Color.Transparent;
            this.lblDepartment.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDepartment.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblDepartment.Location = new System.Drawing.Point(16, 238);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(249, 20);
            this.lblDepartment.Text = "Department";
            //
            // txtDepartment
            //
            this.txtDepartment.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.txtDepartment.BorderRadius = 9;
            this.txtDepartment.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDepartment.DefaultText = "";
            this.txtDepartment.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.txtDepartment.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtDepartment.Location = new System.Drawing.Point(16, 260);
            this.txtDepartment.Name = "txtDepartment";
            this.txtDepartment.PlaceholderText = "Biology";
            this.txtDepartment.SelectedText = "";
            this.txtDepartment.Size = new System.Drawing.Size(249, 36);
            this.txtDepartment.TabIndex = 3;
            //
            // lblContact
            //
            this.lblContact.BackColor = System.Drawing.Color.Transparent;
            this.lblContact.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblContact.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblContact.Location = new System.Drawing.Point(16, 302);
            this.lblContact.Name = "lblContact";
            this.lblContact.Size = new System.Drawing.Size(249, 20);
            this.lblContact.Text = "Contact number";
            //
            // txtContact
            //
            this.txtContact.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.txtContact.BorderRadius = 9;
            this.txtContact.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtContact.DefaultText = "";
            this.txtContact.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.txtContact.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtContact.Location = new System.Drawing.Point(16, 324);
            this.txtContact.Name = "txtContact";
            this.txtContact.PlaceholderText = "Optional";
            this.txtContact.SelectedText = "";
            this.txtContact.Size = new System.Drawing.Size(249, 36);
            this.txtContact.TabIndex = 4;
            //
            // btnAdd
            //
            this.btnAdd.BorderRadius = 9;
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.HoverState.FillColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnAdd.Location = new System.Drawing.Point(16, 390);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(119, 40);
            this.btnAdd.TabIndex = 5;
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
            this.btnUpdate.HoverState.FillColor = System.Drawing.Color.FromArgb(240, 253, 244);
            this.btnUpdate.Location = new System.Drawing.Point(146, 390);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(119, 40);
            this.btnUpdate.TabIndex = 6;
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
            this.btnDelete.HoverState.FillColor = System.Drawing.Color.FromArgb(254, 242, 242);
            this.btnDelete.Location = new System.Drawing.Point(16, 438);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(119, 40);
            this.btnDelete.TabIndex = 7;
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
            this.btnClear.HoverState.FillColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnClear.Location = new System.Drawing.Point(146, 438);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(119, 40);
            this.btnClear.TabIndex = 8;
            this.btnClear.Text = "Clear";
            //
            // BorrowersForm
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
            this.Controls.Add(this.cboFilterLoans);
            this.Controls.Add(this.dgvBorrowers);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.pnlDetails);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "BorrowersForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Borrowers";
            this.pnlSide.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBorrowers)).EndInit();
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
        private Guna.UI2.WinForms.Guna2ComboBox cboFilterType;
        private Guna.UI2.WinForms.Guna2ComboBox cboFilterLoans;
        private Guna.UI2.WinForms.Guna2DataGridView dgvBorrowers;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBDepartment;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBLoans;
        private System.Windows.Forms.Label lblCount;
        private Guna.UI2.WinForms.Guna2Panel pnlDetails;
        private System.Windows.Forms.Label lblDetailsTitle;
        private System.Windows.Forms.Label lblIdNumber;
        private Guna.UI2.WinForms.Guna2TextBox txtIdNumber;
        private System.Windows.Forms.Label lblFullName;
        private Guna.UI2.WinForms.Guna2TextBox txtFullName;
        private System.Windows.Forms.Label lblType;
        private Guna.UI2.WinForms.Guna2ComboBox cboType;
        private System.Windows.Forms.Label lblDepartment;
        private Guna.UI2.WinForms.Guna2TextBox txtDepartment;
        private System.Windows.Forms.Label lblContact;
        private Guna.UI2.WinForms.Guna2TextBox txtContact;
        private Guna.UI2.WinForms.Guna2Button btnAdd;
        private Guna.UI2.WinForms.Guna2Button btnUpdate;
        private Guna.UI2.WinForms.Guna2Button btnDelete;
        private Guna.UI2.WinForms.Guna2Button btnClear;
    }
}

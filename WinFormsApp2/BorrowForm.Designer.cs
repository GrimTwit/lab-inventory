namespace WinFormsApp2
{
    partial class BorrowForm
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
            this.pnlIssue = new Guna.UI2.WinForms.Guna2Panel();
            this.lblIssueTitle = new System.Windows.Forms.Label();
            this.lblBorrower = new System.Windows.Forms.Label();
            this.cboBorrower = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblIssueEquipment = new System.Windows.Forms.Label();
            this.cboIssueEquipment = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblDue = new System.Windows.Forms.Label();
            this.dtpDue = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblIssueRemarks = new System.Windows.Forms.Label();
            this.txtIssueRemarks = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnIssue = new Guna.UI2.WinForms.Guna2Button();
            this.pnlReturn = new Guna.UI2.WinForms.Guna2Panel();
            this.lblReturnTitle = new System.Windows.Forms.Label();
            this.lblLoan = new System.Windows.Forms.Label();
            this.cboLoan = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblReturnCondition = new System.Windows.Forms.Label();
            this.cboReturnCondition = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblReturnRemarks = new System.Windows.Forms.Label();
            this.txtReturnRemarks = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblLoanInfo = new System.Windows.Forms.Label();
            this.btnReturn = new Guna.UI2.WinForms.Guna2Button();
            this.lblLoansTitle = new System.Windows.Forms.Label();
            this.dgvLoans = new Guna.UI2.WinForms.Guna2DataGridView();
            this.colLoanItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoanBorrower = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoanOut = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoanDue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoanState = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlSide.SuspendLayout();
            this.pnlIssue.SuspendLayout();
            this.pnlReturn.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoans)).BeginInit();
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
            this.btnNavBorrow.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnNavBorrow.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnNavBorrow.ForeColor = System.Drawing.Color.White;
            this.btnNavBorrow.HoverState.FillColor = System.Drawing.Color.FromArgb(22, 163, 74);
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
            this.lblHeader.Text = "Borrow / return";
            //
            // pnlIssue
            //
            this.pnlIssue.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlIssue.BorderRadius = 12;
            this.pnlIssue.BorderThickness = 1;
            this.pnlIssue.Controls.Add(this.lblIssueTitle);
            this.pnlIssue.Controls.Add(this.lblBorrower);
            this.pnlIssue.Controls.Add(this.cboBorrower);
            this.pnlIssue.Controls.Add(this.lblIssueEquipment);
            this.pnlIssue.Controls.Add(this.cboIssueEquipment);
            this.pnlIssue.Controls.Add(this.lblDue);
            this.pnlIssue.Controls.Add(this.dtpDue);
            this.pnlIssue.Controls.Add(this.lblIssueRemarks);
            this.pnlIssue.Controls.Add(this.txtIssueRemarks);
            this.pnlIssue.Controls.Add(this.btnIssue);
            this.pnlIssue.FillColor = System.Drawing.Color.White;
            this.pnlIssue.Location = new System.Drawing.Point(255, 84);
            this.pnlIssue.Name = "pnlIssue";
            this.pnlIssue.Size = new System.Drawing.Size(410, 370);
            //
            // lblIssueTitle
            //
            this.lblIssueTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblIssueTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblIssueTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblIssueTitle.Location = new System.Drawing.Point(16, 12);
            this.lblIssueTitle.Name = "lblIssueTitle";
            this.lblIssueTitle.Size = new System.Drawing.Size(378, 26);
            this.lblIssueTitle.Text = "Issue equipment";
            //
            // lblBorrower
            //
            this.lblBorrower.BackColor = System.Drawing.Color.Transparent;
            this.lblBorrower.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBorrower.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblBorrower.Location = new System.Drawing.Point(16, 46);
            this.lblBorrower.Name = "lblBorrower";
            this.lblBorrower.Size = new System.Drawing.Size(378, 20);
            this.lblBorrower.Text = "Borrower (ID number and name)";
            //
            // cboBorrower
            //
            this.cboBorrower.BackColor = System.Drawing.Color.Transparent;
            this.cboBorrower.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.cboBorrower.BorderRadius = 9;
            this.cboBorrower.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboBorrower.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBorrower.FocusedColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboBorrower.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboBorrower.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboBorrower.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cboBorrower.ItemHeight = 30;
            this.cboBorrower.Items.AddRange(new object[] { "2024-0153  -  R. Santos", "2024-0207  -  L. Reyes", "T-0031  -  T. Lim", "S-0004  -  M. Cruz" });
            this.cboBorrower.Location = new System.Drawing.Point(16, 68);
            this.cboBorrower.Name = "cboBorrower";
            this.cboBorrower.Size = new System.Drawing.Size(378, 36);
            this.cboBorrower.StartIndex = 0;
            this.cboBorrower.TabIndex = 0;
            //
            // lblIssueEquipment
            //
            this.lblIssueEquipment.BackColor = System.Drawing.Color.Transparent;
            this.lblIssueEquipment.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblIssueEquipment.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblIssueEquipment.Location = new System.Drawing.Point(16, 112);
            this.lblIssueEquipment.Name = "lblIssueEquipment";
            this.lblIssueEquipment.Size = new System.Drawing.Size(378, 20);
            this.lblIssueEquipment.Text = "Equipment (available items only)";
            //
            // cboIssueEquipment
            //
            this.cboIssueEquipment.BackColor = System.Drawing.Color.Transparent;
            this.cboIssueEquipment.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.cboIssueEquipment.BorderRadius = 9;
            this.cboIssueEquipment.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboIssueEquipment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboIssueEquipment.FocusedColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboIssueEquipment.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboIssueEquipment.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboIssueEquipment.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cboIssueEquipment.ItemHeight = 30;
            this.cboIssueEquipment.Items.AddRange(new object[] { "LAB-002  -  Analytical balance", "LAB-006  -  Autoclave A-01", "LAB-007  -  Spectrophotometer S-07" });
            this.cboIssueEquipment.Location = new System.Drawing.Point(16, 134);
            this.cboIssueEquipment.Name = "cboIssueEquipment";
            this.cboIssueEquipment.Size = new System.Drawing.Size(378, 36);
            this.cboIssueEquipment.StartIndex = 0;
            this.cboIssueEquipment.TabIndex = 1;
            //
            // lblDue
            //
            this.lblDue.BackColor = System.Drawing.Color.Transparent;
            this.lblDue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDue.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblDue.Location = new System.Drawing.Point(16, 178);
            this.lblDue.Name = "lblDue";
            this.lblDue.Size = new System.Drawing.Size(378, 20);
            this.lblDue.Text = "Due date and time";
            //
            // dtpDue
            //
            this.dtpDue.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.dtpDue.BorderRadius = 9;
            this.dtpDue.BorderThickness = 1;
            this.dtpDue.Checked = true;
            this.dtpDue.CustomFormat = "MMM dd, yyyy   h:mm tt";
            this.dtpDue.FillColor = System.Drawing.Color.White;
            this.dtpDue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpDue.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDue.Location = new System.Drawing.Point(16, 200);
            this.dtpDue.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpDue.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpDue.Name = "dtpDue";
            this.dtpDue.Size = new System.Drawing.Size(378, 36);
            this.dtpDue.TabIndex = 2;
            this.dtpDue.Value = new System.DateTime(2026, 11, 25, 16, 0, 0, 0);
            //
            // lblIssueRemarks
            //
            this.lblIssueRemarks.BackColor = System.Drawing.Color.Transparent;
            this.lblIssueRemarks.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblIssueRemarks.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblIssueRemarks.Location = new System.Drawing.Point(16, 244);
            this.lblIssueRemarks.Name = "lblIssueRemarks";
            this.lblIssueRemarks.Size = new System.Drawing.Size(378, 20);
            this.lblIssueRemarks.Text = "Remarks (optional)";
            //
            // txtIssueRemarks
            //
            this.txtIssueRemarks.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.txtIssueRemarks.BorderRadius = 9;
            this.txtIssueRemarks.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtIssueRemarks.DefaultText = "";
            this.txtIssueRemarks.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.txtIssueRemarks.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtIssueRemarks.Location = new System.Drawing.Point(16, 266);
            this.txtIssueRemarks.Name = "txtIssueRemarks";
            this.txtIssueRemarks.PlaceholderText = "For example: for Chem 101 experiment";
            this.txtIssueRemarks.SelectedText = "";
            this.txtIssueRemarks.Size = new System.Drawing.Size(378, 36);
            this.txtIssueRemarks.TabIndex = 3;
            //
            // btnIssue
            //
            this.btnIssue.BorderRadius = 9;
            this.btnIssue.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIssue.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnIssue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnIssue.ForeColor = System.Drawing.Color.White;
            this.btnIssue.HoverState.FillColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnIssue.Location = new System.Drawing.Point(16, 314);
            this.btnIssue.Name = "btnIssue";
            this.btnIssue.Size = new System.Drawing.Size(378, 42);
            this.btnIssue.TabIndex = 4;
            this.btnIssue.Text = "Issue equipment";
            //
            // pnlReturn
            //
            this.pnlReturn.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlReturn.BorderRadius = 12;
            this.pnlReturn.BorderThickness = 1;
            this.pnlReturn.Controls.Add(this.lblReturnTitle);
            this.pnlReturn.Controls.Add(this.lblLoan);
            this.pnlReturn.Controls.Add(this.cboLoan);
            this.pnlReturn.Controls.Add(this.lblReturnCondition);
            this.pnlReturn.Controls.Add(this.cboReturnCondition);
            this.pnlReturn.Controls.Add(this.lblReturnRemarks);
            this.pnlReturn.Controls.Add(this.txtReturnRemarks);
            this.pnlReturn.Controls.Add(this.lblLoanInfo);
            this.pnlReturn.Controls.Add(this.btnReturn);
            this.pnlReturn.FillColor = System.Drawing.Color.White;
            this.pnlReturn.Location = new System.Drawing.Point(686, 84);
            this.pnlReturn.Name = "pnlReturn";
            this.pnlReturn.Size = new System.Drawing.Size(410, 370);
            //
            // lblReturnTitle
            //
            this.lblReturnTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblReturnTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblReturnTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblReturnTitle.Location = new System.Drawing.Point(16, 12);
            this.lblReturnTitle.Name = "lblReturnTitle";
            this.lblReturnTitle.Size = new System.Drawing.Size(378, 26);
            this.lblReturnTitle.Text = "Return equipment";
            //
            // lblLoan
            //
            this.lblLoan.BackColor = System.Drawing.Color.Transparent;
            this.lblLoan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLoan.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblLoan.Location = new System.Drawing.Point(16, 46);
            this.lblLoan.Name = "lblLoan";
            this.lblLoan.Size = new System.Drawing.Size(378, 20);
            this.lblLoan.Text = "Open loan (select item being returned)";
            //
            // cboLoan
            //
            this.cboLoan.BackColor = System.Drawing.Color.Transparent;
            this.cboLoan.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.cboLoan.BorderRadius = 9;
            this.cboLoan.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboLoan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoan.FocusedColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboLoan.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboLoan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboLoan.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cboLoan.ItemHeight = 30;
            this.cboLoan.Items.AddRange(new object[] { "LAB-001  -  Microscope M-04", "LAB-003  -  Centrifuge C-01", "LAB-008  -  Beaker set 12" });
            this.cboLoan.Location = new System.Drawing.Point(16, 68);
            this.cboLoan.Name = "cboLoan";
            this.cboLoan.Size = new System.Drawing.Size(378, 36);
            this.cboLoan.StartIndex = 0;
            this.cboLoan.TabIndex = 0;
            //
            // lblReturnCondition
            //
            this.lblReturnCondition.BackColor = System.Drawing.Color.Transparent;
            this.lblReturnCondition.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReturnCondition.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblReturnCondition.Location = new System.Drawing.Point(16, 112);
            this.lblReturnCondition.Name = "lblReturnCondition";
            this.lblReturnCondition.Size = new System.Drawing.Size(378, 20);
            this.lblReturnCondition.Text = "Condition on return";
            //
            // cboReturnCondition
            //
            this.cboReturnCondition.BackColor = System.Drawing.Color.Transparent;
            this.cboReturnCondition.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.cboReturnCondition.BorderRadius = 9;
            this.cboReturnCondition.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboReturnCondition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboReturnCondition.FocusedColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboReturnCondition.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboReturnCondition.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboReturnCondition.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cboReturnCondition.ItemHeight = 30;
            this.cboReturnCondition.Items.AddRange(new object[] { "Good", "Fair", "Poor", "Damaged" });
            this.cboReturnCondition.Location = new System.Drawing.Point(16, 134);
            this.cboReturnCondition.Name = "cboReturnCondition";
            this.cboReturnCondition.Size = new System.Drawing.Size(378, 36);
            this.cboReturnCondition.StartIndex = 0;
            this.cboReturnCondition.TabIndex = 1;
            //
            // lblReturnRemarks
            //
            this.lblReturnRemarks.BackColor = System.Drawing.Color.Transparent;
            this.lblReturnRemarks.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReturnRemarks.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblReturnRemarks.Location = new System.Drawing.Point(16, 178);
            this.lblReturnRemarks.Name = "lblReturnRemarks";
            this.lblReturnRemarks.Size = new System.Drawing.Size(378, 20);
            this.lblReturnRemarks.Text = "Remarks (optional)";
            //
            // txtReturnRemarks
            //
            this.txtReturnRemarks.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.txtReturnRemarks.BorderRadius = 9;
            this.txtReturnRemarks.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtReturnRemarks.DefaultText = "";
            this.txtReturnRemarks.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.txtReturnRemarks.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtReturnRemarks.Location = new System.Drawing.Point(16, 200);
            this.txtReturnRemarks.Name = "txtReturnRemarks";
            this.txtReturnRemarks.PlaceholderText = "For example: lens cap missing";
            this.txtReturnRemarks.SelectedText = "";
            this.txtReturnRemarks.Size = new System.Drawing.Size(378, 36);
            this.txtReturnRemarks.TabIndex = 2;
            //
            // lblLoanInfo
            //
            this.lblLoanInfo.BackColor = System.Drawing.Color.Transparent;
            this.lblLoanInfo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLoanInfo.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.lblLoanInfo.Location = new System.Drawing.Point(16, 250);
            this.lblLoanInfo.Name = "lblLoanInfo";
            this.lblLoanInfo.Size = new System.Drawing.Size(378, 50);
            this.lblLoanInfo.Text = "Borrowed by R. Santos, due Nov 19\r\n3 days late";
            //
            // btnReturn
            //
            this.btnReturn.BorderRadius = 9;
            this.btnReturn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReturn.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnReturn.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnReturn.ForeColor = System.Drawing.Color.White;
            this.btnReturn.HoverState.FillColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnReturn.Location = new System.Drawing.Point(16, 314);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(378, 42);
            this.btnReturn.TabIndex = 3;
            this.btnReturn.Text = "Mark as returned";
            //
            // lblLoansTitle
            //
            this.lblLoansTitle.AutoSize = true;
            this.lblLoansTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblLoansTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblLoansTitle.Location = new System.Drawing.Point(255, 466);
            this.lblLoansTitle.Name = "lblLoansTitle";
            this.lblLoansTitle.Text = "Open loans";
            //
            // dgvLoans
            //
            this.dgvLoans.AllowUserToAddRows = false;
            this.dgvLoans.AllowUserToDeleteRows = false;
            this.dgvLoans.AllowUserToResizeRows = false;
            this.dgvLoans.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLoans.ColumnHeadersHeight = 36;
            this.dgvLoans.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvLoans.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colLoanItem, this.colLoanBorrower, this.colLoanOut, this.colLoanDue, this.colLoanState });
            this.dgvLoans.Location = new System.Drawing.Point(255, 498);
            this.dgvLoans.Name = "dgvLoans";
            this.dgvLoans.ReadOnly = true;
            this.dgvLoans.RowHeadersVisible = false;
            this.dgvLoans.RowTemplate.Height = 38;
            this.dgvLoans.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLoans.Size = new System.Drawing.Size(841, 152);
            this.dgvLoans.TabIndex = 5;
            this.dgvLoans.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.dgvLoans.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvLoans.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvLoans.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(22, 101, 52);
            this.dgvLoans.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvLoans.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvLoans.ThemeStyle.HeaderStyle.Height = 36;
            this.dgvLoans.ThemeStyle.ReadOnly = true;
            this.dgvLoans.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvLoans.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvLoans.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.dgvLoans.ThemeStyle.RowsStyle.Height = 38;
            this.dgvLoans.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(220, 252, 231);
            this.dgvLoans.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(20, 83, 45);
            //
            // colLoanItem
            //
            this.colLoanItem.FillWeight = 130F;
            this.colLoanItem.HeaderText = "Equipment";
            this.colLoanItem.Name = "colLoanItem";
            this.colLoanItem.ReadOnly = true;
            //
            // colLoanBorrower
            //
            this.colLoanBorrower.FillWeight = 100F;
            this.colLoanBorrower.HeaderText = "Borrower";
            this.colLoanBorrower.Name = "colLoanBorrower";
            this.colLoanBorrower.ReadOnly = true;
            //
            // colLoanOut
            //
            this.colLoanOut.FillWeight = 70F;
            this.colLoanOut.HeaderText = "Borrowed";
            this.colLoanOut.Name = "colLoanOut";
            this.colLoanOut.ReadOnly = true;
            //
            // colLoanDue
            //
            this.colLoanDue.FillWeight = 70F;
            this.colLoanDue.HeaderText = "Due";
            this.colLoanDue.Name = "colLoanDue";
            this.colLoanDue.ReadOnly = true;
            //
            // colLoanState
            //
            this.colLoanState.FillWeight = 90F;
            this.colLoanState.HeaderText = "Status";
            this.colLoanState.Name = "colLoanState";
            this.colLoanState.ReadOnly = true;
            //
            // BorrowForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1126, 669);
            this.Controls.Add(this.pnlSide);
            this.Controls.Add(this.ctlClose);
            this.Controls.Add(this.ctlMin);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.pnlIssue);
            this.Controls.Add(this.pnlReturn);
            this.Controls.Add(this.lblLoansTitle);
            this.Controls.Add(this.dgvLoans);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "BorrowForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Borrow / return";
            this.pnlSide.ResumeLayout(false);
            this.pnlIssue.ResumeLayout(false);
            this.pnlReturn.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoans)).EndInit();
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
        private Guna.UI2.WinForms.Guna2Panel pnlIssue;
        private System.Windows.Forms.Label lblIssueTitle;
        private System.Windows.Forms.Label lblBorrower;
        private Guna.UI2.WinForms.Guna2ComboBox cboBorrower;
        private System.Windows.Forms.Label lblIssueEquipment;
        private Guna.UI2.WinForms.Guna2ComboBox cboIssueEquipment;
        private System.Windows.Forms.Label lblDue;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpDue;
        private System.Windows.Forms.Label lblIssueRemarks;
        private Guna.UI2.WinForms.Guna2TextBox txtIssueRemarks;
        private Guna.UI2.WinForms.Guna2Button btnIssue;
        private Guna.UI2.WinForms.Guna2Panel pnlReturn;
        private System.Windows.Forms.Label lblReturnTitle;
        private System.Windows.Forms.Label lblLoan;
        private Guna.UI2.WinForms.Guna2ComboBox cboLoan;
        private System.Windows.Forms.Label lblReturnCondition;
        private Guna.UI2.WinForms.Guna2ComboBox cboReturnCondition;
        private System.Windows.Forms.Label lblReturnRemarks;
        private Guna.UI2.WinForms.Guna2TextBox txtReturnRemarks;
        private System.Windows.Forms.Label lblLoanInfo;
        private Guna.UI2.WinForms.Guna2Button btnReturn;
        private System.Windows.Forms.Label lblLoansTitle;
        private Guna.UI2.WinForms.Guna2DataGridView dgvLoans;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoanItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoanBorrower;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoanOut;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoanDue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoanState;
    }
}

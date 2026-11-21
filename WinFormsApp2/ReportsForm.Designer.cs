namespace WinFormsApp2
{
    partial class ReportsForm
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
            this.lblReportType = new System.Windows.Forms.Label();
            this.cboReport = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.btnGenerate = new Guna.UI2.WinForms.Guna2Button();
            this.pnlResult = new Guna.UI2.WinForms.Guna2Panel();
            this.lblResultTitle = new System.Windows.Forms.Label();
            this.dgvReport = new Guna.UI2.WinForms.Guna2DataGridView();
            this.colRItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRBorrower = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colROut = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRDue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRLate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblResultCount = new System.Windows.Forms.Label();
            this.btnPrint = new Guna.UI2.WinForms.Guna2Button();
            this.btnExcel = new Guna.UI2.WinForms.Guna2Button();
            this.btnCsv = new Guna.UI2.WinForms.Guna2Button();
            this.pnlSide.SuspendLayout();
            this.pnlResult.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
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
            this.btnNavReports.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnNavReports.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnNavReports.ForeColor = System.Drawing.Color.White;
            this.btnNavReports.HoverState.FillColor = System.Drawing.Color.FromArgb(22, 163, 74);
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
            this.lblHeader.Text = "Reports";
            //
            // lblReportType
            //
            this.lblReportType.BackColor = System.Drawing.Color.Transparent;
            this.lblReportType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReportType.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblReportType.Location = new System.Drawing.Point(255, 84);
            this.lblReportType.Name = "lblReportType";
            this.lblReportType.Size = new System.Drawing.Size(300, 20);
            this.lblReportType.Text = "Report";
            //
            // cboReport
            //
            this.cboReport.BackColor = System.Drawing.Color.Transparent;
            this.cboReport.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.cboReport.BorderRadius = 9;
            this.cboReport.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboReport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboReport.FocusedColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboReport.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboReport.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboReport.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cboReport.ItemHeight = 30;
            this.cboReport.Items.AddRange(new object[] { "Overdue loans", "Currently borrowed", "Maintenance due", "Equipment by status", "Borrow history", "Audit log (admin only)" });
            this.cboReport.Location = new System.Drawing.Point(255, 106);
            this.cboReport.Name = "cboReport";
            this.cboReport.Size = new System.Drawing.Size(300, 36);
            this.cboReport.StartIndex = 0;
            this.cboReport.TabIndex = 0;
            //
            // lblFrom
            //
            this.lblFrom.BackColor = System.Drawing.Color.Transparent;
            this.lblFrom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFrom.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblFrom.Location = new System.Drawing.Point(570, 84);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(170, 20);
            this.lblFrom.Text = "From";
            //
            // dtpFrom
            //
            this.dtpFrom.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.dtpFrom.BorderRadius = 9;
            this.dtpFrom.BorderThickness = 1;
            this.dtpFrom.Checked = true;
            this.dtpFrom.CustomFormat = "MMM dd, yyyy";
            this.dtpFrom.FillColor = System.Drawing.Color.White;
            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Location = new System.Drawing.Point(570, 106);
            this.dtpFrom.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpFrom.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(165, 36);
            this.dtpFrom.TabIndex = 1;
            this.dtpFrom.Value = new System.DateTime(2026, 11, 1, 0, 0, 0, 0);
            //
            // lblTo
            //
            this.lblTo.BackColor = System.Drawing.Color.Transparent;
            this.lblTo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTo.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblTo.Location = new System.Drawing.Point(748, 84);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(170, 20);
            this.lblTo.Text = "To";
            //
            // dtpTo
            //
            this.dtpTo.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.dtpTo.BorderRadius = 9;
            this.dtpTo.BorderThickness = 1;
            this.dtpTo.Checked = true;
            this.dtpTo.CustomFormat = "MMM dd, yyyy";
            this.dtpTo.FillColor = System.Drawing.Color.White;
            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Location = new System.Drawing.Point(748, 106);
            this.dtpTo.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpTo.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(165, 36);
            this.dtpTo.TabIndex = 2;
            this.dtpTo.Value = new System.DateTime(2026, 11, 22, 0, 0, 0, 0);
            //
            // btnGenerate
            //
            this.btnGenerate.BorderRadius = 9;
            this.btnGenerate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerate.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnGenerate.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnGenerate.ForeColor = System.Drawing.Color.White;
            this.btnGenerate.HoverState.FillColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnGenerate.Location = new System.Drawing.Point(930, 106);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(166, 36);
            this.btnGenerate.TabIndex = 3;
            this.btnGenerate.Text = "Generate";
            //
            // pnlResult
            //
            this.pnlResult.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlResult.BorderRadius = 12;
            this.pnlResult.BorderThickness = 1;
            this.pnlResult.Controls.Add(this.lblResultTitle);
            this.pnlResult.Controls.Add(this.dgvReport);
            this.pnlResult.Controls.Add(this.lblResultCount);
            this.pnlResult.Controls.Add(this.btnPrint);
            this.pnlResult.Controls.Add(this.btnExcel);
            this.pnlResult.Controls.Add(this.btnCsv);
            this.pnlResult.FillColor = System.Drawing.Color.White;
            this.pnlResult.Location = new System.Drawing.Point(255, 164);
            this.pnlResult.Name = "pnlResult";
            this.pnlResult.Size = new System.Drawing.Size(841, 486);
            //
            // lblResultTitle
            //
            this.lblResultTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblResultTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblResultTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblResultTitle.Location = new System.Drawing.Point(16, 12);
            this.lblResultTitle.Name = "lblResultTitle";
            this.lblResultTitle.Size = new System.Drawing.Size(809, 26);
            this.lblResultTitle.Text = "Overdue loans  |  Nov 01, 2026 to Nov 22, 2026";
            //
            // dgvReport
            //
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AllowUserToDeleteRows = false;
            this.dgvReport.AllowUserToResizeRows = false;
            this.dgvReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReport.ColumnHeadersHeight = 36;
            this.dgvReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvReport.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colRItem, this.colRBorrower, this.colROut, this.colRDue, this.colRLate });
            this.dgvReport.Location = new System.Drawing.Point(16, 48);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.ReadOnly = true;
            this.dgvReport.RowHeadersVisible = false;
            this.dgvReport.RowTemplate.Height = 38;
            this.dgvReport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReport.Size = new System.Drawing.Size(809, 370);
            this.dgvReport.TabIndex = 0;
            this.dgvReport.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.dgvReport.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvReport.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvReport.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(22, 101, 52);
            this.dgvReport.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvReport.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvReport.ThemeStyle.HeaderStyle.Height = 36;
            this.dgvReport.ThemeStyle.ReadOnly = true;
            this.dgvReport.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvReport.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvReport.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.dgvReport.ThemeStyle.RowsStyle.Height = 38;
            this.dgvReport.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(220, 252, 231);
            this.dgvReport.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(20, 83, 45);
            //
            // colRItem
            //
            this.colRItem.FillWeight = 130F;
            this.colRItem.HeaderText = "Equipment";
            this.colRItem.Name = "colRItem";
            this.colRItem.ReadOnly = true;
            //
            // colRBorrower
            //
            this.colRBorrower.FillWeight = 100F;
            this.colRBorrower.HeaderText = "Borrower";
            this.colRBorrower.Name = "colRBorrower";
            this.colRBorrower.ReadOnly = true;
            //
            // colROut
            //
            this.colROut.FillWeight = 80F;
            this.colROut.HeaderText = "Borrowed";
            this.colROut.Name = "colROut";
            this.colROut.ReadOnly = true;
            //
            // colRDue
            //
            this.colRDue.FillWeight = 80F;
            this.colRDue.HeaderText = "Due";
            this.colRDue.Name = "colRDue";
            this.colRDue.ReadOnly = true;
            //
            // colRLate
            //
            this.colRLate.FillWeight = 70F;
            this.colRLate.HeaderText = "Days late";
            this.colRLate.Name = "colRLate";
            this.colRLate.ReadOnly = true;
            //
            // lblResultCount
            //
            this.lblResultCount.BackColor = System.Drawing.Color.Transparent;
            this.lblResultCount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblResultCount.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblResultCount.Location = new System.Drawing.Point(18, 444);
            this.lblResultCount.Name = "lblResultCount";
            this.lblResultCount.Size = new System.Drawing.Size(300, 22);
            this.lblResultCount.Text = "2 records";
            //
            // btnPrint
            //
            this.btnPrint.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnPrint.BorderRadius = 9;
            this.btnPrint.BorderThickness = 1;
            this.btnPrint.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrint.FillColor = System.Drawing.Color.White;
            this.btnPrint.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnPrint.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnPrint.HoverState.FillColor = System.Drawing.Color.FromArgb(240, 253, 244);
            this.btnPrint.Location = new System.Drawing.Point(475, 436);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(100, 38);
            this.btnPrint.TabIndex = 1;
            this.btnPrint.Text = "Print";
            //
            // btnExcel
            //
            this.btnExcel.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnExcel.BorderRadius = 9;
            this.btnExcel.BorderThickness = 1;
            this.btnExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExcel.FillColor = System.Drawing.Color.White;
            this.btnExcel.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnExcel.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnExcel.HoverState.FillColor = System.Drawing.Color.FromArgb(240, 253, 244);
            this.btnExcel.Location = new System.Drawing.Point(585, 436);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(120, 38);
            this.btnExcel.TabIndex = 2;
            this.btnExcel.Text = "Export Excel";
            //
            // btnCsv
            //
            this.btnCsv.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnCsv.BorderRadius = 9;
            this.btnCsv.BorderThickness = 1;
            this.btnCsv.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCsv.FillColor = System.Drawing.Color.White;
            this.btnCsv.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnCsv.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnCsv.HoverState.FillColor = System.Drawing.Color.FromArgb(240, 253, 244);
            this.btnCsv.Location = new System.Drawing.Point(715, 436);
            this.btnCsv.Name = "btnCsv";
            this.btnCsv.Size = new System.Drawing.Size(110, 38);
            this.btnCsv.TabIndex = 3;
            this.btnCsv.Text = "Export CSV";
            //
            // ReportsForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1126, 669);
            this.Controls.Add(this.pnlSide);
            this.Controls.Add(this.ctlClose);
            this.Controls.Add(this.ctlMin);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.lblReportType);
            this.Controls.Add(this.cboReport);
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.pnlResult);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reports";
            this.pnlSide.ResumeLayout(false);
            this.pnlResult.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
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
        private System.Windows.Forms.Label lblReportType;
        private Guna.UI2.WinForms.Guna2ComboBox cboReport;
        private System.Windows.Forms.Label lblFrom;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpTo;
        private Guna.UI2.WinForms.Guna2Button btnGenerate;
        private Guna.UI2.WinForms.Guna2Panel pnlResult;
        private System.Windows.Forms.Label lblResultTitle;
        private Guna.UI2.WinForms.Guna2DataGridView dgvReport;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRBorrower;
        private System.Windows.Forms.DataGridViewTextBoxColumn colROut;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRDue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRLate;
        private System.Windows.Forms.Label lblResultCount;
        private Guna.UI2.WinForms.Guna2Button btnPrint;
        private Guna.UI2.WinForms.Guna2Button btnExcel;
        private Guna.UI2.WinForms.Guna2Button btnCsv;
    }
}

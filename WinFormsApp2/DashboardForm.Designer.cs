namespace WinFormsApp2
{
    partial class DashboardForm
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
            this.pnlStat1 = new Guna.UI2.WinForms.Guna2Panel();
            this.lblStat1Value = new System.Windows.Forms.Label();
            this.lblStat1Caption = new System.Windows.Forms.Label();
            this.pnlStat2 = new Guna.UI2.WinForms.Guna2Panel();
            this.lblStat2Value = new System.Windows.Forms.Label();
            this.lblStat2Caption = new System.Windows.Forms.Label();
            this.pnlStat3 = new Guna.UI2.WinForms.Guna2Panel();
            this.lblStat3Value = new System.Windows.Forms.Label();
            this.lblStat3Caption = new System.Windows.Forms.Label();
            this.pnlStat4 = new Guna.UI2.WinForms.Guna2Panel();
            this.lblStat4Value = new System.Windows.Forms.Label();
            this.lblStat4Caption = new System.Windows.Forms.Label();
            this.pnlOverdue = new Guna.UI2.WinForms.Guna2Panel();
            this.lblOverdueTitle = new System.Windows.Forms.Label();
            this.dgvOverdue = new Guna.UI2.WinForms.Guna2DataGridView();
            this.colOvItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOvBorrower = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOvDays = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlRecent = new Guna.UI2.WinForms.Guna2Panel();
            this.lblRecentTitle = new System.Windows.Forms.Label();
            this.lblRecentText = new System.Windows.Forms.Label();
            this.pnlSide.SuspendLayout();
            this.pnlStat1.SuspendLayout();
            this.pnlStat2.SuspendLayout();
            this.pnlStat3.SuspendLayout();
            this.pnlStat4.SuspendLayout();
            this.pnlOverdue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOverdue)).BeginInit();
            this.pnlRecent.SuspendLayout();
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
            this.btnNavDashboard.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnNavDashboard.ForeColor = System.Drawing.Color.White;
            this.btnNavDashboard.HoverState.FillColor = System.Drawing.Color.FromArgb(22, 163, 74);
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
            this.btnNavBorrowers.Location = new System.Drawing.Point(14, 303);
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
            this.btnNavReports.Location = new System.Drawing.Point(14, 352);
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
            this.ctlClose.Location = new System.Drawing.Point(1082, 9);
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
            this.lblHeader.Text = "Dashboard";
            //
            // pnlStat1
            //
            this.pnlStat1.BorderColor = System.Drawing.Color.FromArgb(187, 247, 208);
            this.pnlStat1.BorderRadius = 12;
            this.pnlStat1.BorderThickness = 1;
            this.pnlStat1.Controls.Add(this.lblStat1Value);
            this.pnlStat1.Controls.Add(this.lblStat1Caption);
            this.pnlStat1.FillColor = System.Drawing.Color.FromArgb(240, 253, 244);
            this.pnlStat1.Location = new System.Drawing.Point(255, 84);
            this.pnlStat1.Name = "pnlStat1";
            this.pnlStat1.Size = new System.Drawing.Size(198, 97);
            //
            // lblStat1Value
            //
            this.lblStat1Value.BackColor = System.Drawing.Color.Transparent;
            this.lblStat1Value.Font = new System.Drawing.Font("Segoe UI", 24.5F, System.Drawing.FontStyle.Bold);
            this.lblStat1Value.ForeColor = System.Drawing.Color.FromArgb(20, 83, 45);
            this.lblStat1Value.Location = new System.Drawing.Point(14, 9);
            this.lblStat1Value.Name = "lblStat1Value";
            this.lblStat1Value.Size = new System.Drawing.Size(167, 49);
            this.lblStat1Value.Text = "142";
            //
            // lblStat1Caption
            //
            this.lblStat1Caption.BackColor = System.Drawing.Color.Transparent;
            this.lblStat1Caption.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStat1Caption.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblStat1Caption.Location = new System.Drawing.Point(16, 62);
            this.lblStat1Caption.Name = "lblStat1Caption";
            this.lblStat1Caption.Size = new System.Drawing.Size(167, 23);
            this.lblStat1Caption.Text = "Total equipment";
            //
            // pnlStat2
            //
            this.pnlStat2.BorderColor = System.Drawing.Color.FromArgb(187, 247, 208);
            this.pnlStat2.BorderRadius = 12;
            this.pnlStat2.BorderThickness = 1;
            this.pnlStat2.Controls.Add(this.lblStat2Value);
            this.pnlStat2.Controls.Add(this.lblStat2Caption);
            this.pnlStat2.FillColor = System.Drawing.Color.FromArgb(240, 253, 244);
            this.pnlStat2.Location = new System.Drawing.Point(471, 84);
            this.pnlStat2.Name = "pnlStat2";
            this.pnlStat2.Size = new System.Drawing.Size(198, 97);
            //
            // lblStat2Value
            //
            this.lblStat2Value.BackColor = System.Drawing.Color.Transparent;
            this.lblStat2Value.Font = new System.Drawing.Font("Segoe UI", 24.5F, System.Drawing.FontStyle.Bold);
            this.lblStat2Value.ForeColor = System.Drawing.Color.FromArgb(20, 83, 45);
            this.lblStat2Value.Location = new System.Drawing.Point(14, 9);
            this.lblStat2Value.Name = "lblStat2Value";
            this.lblStat2Value.Size = new System.Drawing.Size(167, 49);
            this.lblStat2Value.Text = "96";
            //
            // lblStat2Caption
            //
            this.lblStat2Caption.BackColor = System.Drawing.Color.Transparent;
            this.lblStat2Caption.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStat2Caption.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblStat2Caption.Location = new System.Drawing.Point(16, 62);
            this.lblStat2Caption.Name = "lblStat2Caption";
            this.lblStat2Caption.Size = new System.Drawing.Size(167, 23);
            this.lblStat2Caption.Text = "Available";
            //
            // pnlStat3
            //
            this.pnlStat3.BorderColor = System.Drawing.Color.FromArgb(191, 219, 254);
            this.pnlStat3.BorderRadius = 12;
            this.pnlStat3.BorderThickness = 1;
            this.pnlStat3.Controls.Add(this.lblStat3Value);
            this.pnlStat3.Controls.Add(this.lblStat3Caption);
            this.pnlStat3.FillColor = System.Drawing.Color.FromArgb(239, 246, 255);
            this.pnlStat3.Location = new System.Drawing.Point(686, 84);
            this.pnlStat3.Name = "pnlStat3";
            this.pnlStat3.Size = new System.Drawing.Size(198, 97);
            //
            // lblStat3Value
            //
            this.lblStat3Value.BackColor = System.Drawing.Color.Transparent;
            this.lblStat3Value.Font = new System.Drawing.Font("Segoe UI", 24.5F, System.Drawing.FontStyle.Bold);
            this.lblStat3Value.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.lblStat3Value.Location = new System.Drawing.Point(14, 9);
            this.lblStat3Value.Name = "lblStat3Value";
            this.lblStat3Value.Size = new System.Drawing.Size(167, 49);
            this.lblStat3Value.Text = "38";
            //
            // lblStat3Caption
            //
            this.lblStat3Caption.BackColor = System.Drawing.Color.Transparent;
            this.lblStat3Caption.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStat3Caption.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblStat3Caption.Location = new System.Drawing.Point(16, 62);
            this.lblStat3Caption.Name = "lblStat3Caption";
            this.lblStat3Caption.Size = new System.Drawing.Size(167, 23);
            this.lblStat3Caption.Text = "Borrowed";
            //
            // pnlStat4
            //
            this.pnlStat4.BorderColor = System.Drawing.Color.FromArgb(254, 202, 202);
            this.pnlStat4.BorderRadius = 12;
            this.pnlStat4.BorderThickness = 1;
            this.pnlStat4.Controls.Add(this.lblStat4Value);
            this.pnlStat4.Controls.Add(this.lblStat4Caption);
            this.pnlStat4.FillColor = System.Drawing.Color.FromArgb(254, 242, 242);
            this.pnlStat4.Location = new System.Drawing.Point(902, 84);
            this.pnlStat4.Name = "pnlStat4";
            this.pnlStat4.Size = new System.Drawing.Size(198, 97);
            //
            // lblStat4Value
            //
            this.lblStat4Value.BackColor = System.Drawing.Color.Transparent;
            this.lblStat4Value.Font = new System.Drawing.Font("Segoe UI", 24.5F, System.Drawing.FontStyle.Bold);
            this.lblStat4Value.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.lblStat4Value.Location = new System.Drawing.Point(14, 9);
            this.lblStat4Value.Name = "lblStat4Value";
            this.lblStat4Value.Size = new System.Drawing.Size(167, 49);
            this.lblStat4Value.Text = "8";
            //
            // lblStat4Caption
            //
            this.lblStat4Caption.BackColor = System.Drawing.Color.Transparent;
            this.lblStat4Caption.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStat4Caption.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblStat4Caption.Location = new System.Drawing.Point(16, 62);
            this.lblStat4Caption.Name = "lblStat4Caption";
            this.lblStat4Caption.Size = new System.Drawing.Size(167, 23);
            this.lblStat4Caption.Text = "Repair or damaged";
            //
            // pnlOverdue
            //
            this.pnlOverdue.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlOverdue.BorderRadius = 12;
            this.pnlOverdue.BorderThickness = 1;
            this.pnlOverdue.Controls.Add(this.lblOverdueTitle);
            this.pnlOverdue.Controls.Add(this.dgvOverdue);
            this.pnlOverdue.FillColor = System.Drawing.Color.White;
            this.pnlOverdue.Location = new System.Drawing.Point(255, 202);
            this.pnlOverdue.Name = "pnlOverdue";
            this.pnlOverdue.Size = new System.Drawing.Size(845, 238);
            //
            // lblOverdueTitle
            //
            this.lblOverdueTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblOverdueTitle.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblOverdueTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblOverdueTitle.Location = new System.Drawing.Point(16, 12);
            this.lblOverdueTitle.Name = "lblOverdueTitle";
            this.lblOverdueTitle.Size = new System.Drawing.Size(500, 26);
            this.lblOverdueTitle.Text = "Overdue returns";
            //
            // dgvOverdue
            //
            this.dgvOverdue.AllowUserToAddRows = false;
            this.dgvOverdue.AllowUserToDeleteRows = false;
            this.dgvOverdue.AllowUserToResizeRows = false;
            this.dgvOverdue.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOverdue.ColumnHeadersHeight = 35;
            this.dgvOverdue.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvOverdue.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colOvItem, this.colOvBorrower, this.colOvDays });
            this.dgvOverdue.Location = new System.Drawing.Point(14, 49);
            this.dgvOverdue.Name = "dgvOverdue";
            this.dgvOverdue.ReadOnly = true;
            this.dgvOverdue.RowHeadersVisible = false;
            this.dgvOverdue.RowTemplate.Height = 35;
            this.dgvOverdue.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOverdue.Size = new System.Drawing.Size(816, 174);
            this.dgvOverdue.TabIndex = 1;
            this.dgvOverdue.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvOverdue.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvOverdue.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvOverdue.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(22, 101, 52);
            this.dgvOverdue.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dgvOverdue.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvOverdue.ThemeStyle.HeaderStyle.Height = 35;
            this.dgvOverdue.ThemeStyle.ReadOnly = true;
            this.dgvOverdue.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvOverdue.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvOverdue.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.dgvOverdue.ThemeStyle.RowsStyle.Height = 35;
            this.dgvOverdue.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(220, 252, 231);
            this.dgvOverdue.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(20, 83, 45);
            //
            // colOvItem
            //
            this.colOvItem.HeaderText = "Item";
            this.colOvItem.Name = "colOvItem";
            this.colOvItem.ReadOnly = true;
            this.colOvItem.FillWeight = 120F;
            //
            // colOvBorrower
            //
            this.colOvBorrower.HeaderText = "Borrower";
            this.colOvBorrower.Name = "colOvBorrower";
            this.colOvBorrower.ReadOnly = true;
            //
            // colOvDays
            //
            this.colOvDays.HeaderText = "Days late";
            this.colOvDays.Name = "colOvDays";
            this.colOvDays.ReadOnly = true;
            this.colOvDays.FillWeight = 70F;
            //
            // pnlRecent
            //
            this.pnlRecent.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlRecent.BorderRadius = 12;
            this.pnlRecent.BorderThickness = 1;
            this.pnlRecent.Controls.Add(this.lblRecentTitle);
            this.pnlRecent.Controls.Add(this.lblRecentText);
            this.pnlRecent.FillColor = System.Drawing.Color.White;
            this.pnlRecent.Location = new System.Drawing.Point(255, 458);
            this.pnlRecent.Name = "pnlRecent";
            this.pnlRecent.Size = new System.Drawing.Size(845, 176);
            //
            // lblRecentTitle
            //
            this.lblRecentTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblRecentTitle.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblRecentTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblRecentTitle.Location = new System.Drawing.Point(16, 12);
            this.lblRecentTitle.Name = "lblRecentTitle";
            this.lblRecentTitle.Size = new System.Drawing.Size(352, 26);
            this.lblRecentTitle.Text = "Recent activity";
            //
            // lblRecentText
            //
            this.lblRecentText.BackColor = System.Drawing.Color.Transparent;
            this.lblRecentText.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblRecentText.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblRecentText.Location = new System.Drawing.Point(18, 49);
            this.lblRecentText.Name = "lblRecentText";
            this.lblRecentText.Size = new System.Drawing.Size(810, 114);
            this.lblRecentText.Text = "10:42   Ana returned Beaker set 12 (Good)\r\n09:15   Admin added Spectrophotometer S-07\r\n08:50   R. Santos borrowed Analytical balance B-02";
            //
            // DashboardForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1126, 669);
            this.Controls.Add(this.pnlSide);
            this.Controls.Add(this.ctlClose);
            this.Controls.Add(this.ctlMin);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.pnlStat1);
            this.Controls.Add(this.pnlStat2);
            this.Controls.Add(this.pnlStat3);
            this.Controls.Add(this.pnlStat4);
            this.Controls.Add(this.pnlOverdue);
            this.Controls.Add(this.pnlRecent);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "DashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard";
            this.pnlSide.ResumeLayout(false);
            this.pnlStat1.ResumeLayout(false);
            this.pnlStat2.ResumeLayout(false);
            this.pnlStat3.ResumeLayout(false);
            this.pnlStat4.ResumeLayout(false);
            this.pnlOverdue.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOverdue)).EndInit();
            this.pnlRecent.ResumeLayout(false);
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
        private Guna.UI2.WinForms.Guna2Panel pnlStat1;
        private System.Windows.Forms.Label lblStat1Value;
        private System.Windows.Forms.Label lblStat1Caption;
        private Guna.UI2.WinForms.Guna2Panel pnlStat2;
        private System.Windows.Forms.Label lblStat2Value;
        private System.Windows.Forms.Label lblStat2Caption;
        private Guna.UI2.WinForms.Guna2Panel pnlStat3;
        private System.Windows.Forms.Label lblStat3Value;
        private System.Windows.Forms.Label lblStat3Caption;
        private Guna.UI2.WinForms.Guna2Panel pnlStat4;
        private System.Windows.Forms.Label lblStat4Value;
        private System.Windows.Forms.Label lblStat4Caption;
        private Guna.UI2.WinForms.Guna2Panel pnlOverdue;
        private System.Windows.Forms.Label lblOverdueTitle;
        private Guna.UI2.WinForms.Guna2DataGridView dgvOverdue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOvItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOvBorrower;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOvDays;
        private Guna.UI2.WinForms.Guna2Panel pnlRecent;
        private System.Windows.Forms.Label lblRecentTitle;
        private System.Windows.Forms.Label lblRecentText;
    }
}

namespace WinFormsApp2
{
    partial class LaboratoriesForm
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
            this.btnTransferOut = new Guna.UI2.WinForms.Guna2Button();
            this.btnTransfers = new Guna.UI2.WinForms.Guna2Button();
            this.txtSearchLabs = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtSearchUnits = new Guna.UI2.WinForms.Guna2TextBox();
            this.dgvLabs = new Guna.UI2.WinForms.Guna2DataGridView();
            this.colLName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLDesktop = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLMonitor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLKeyboard = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLMouse = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlLab = new Guna.UI2.WinForms.Guna2Panel();
            this.lblLabTitle = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblPrefix = new System.Windows.Forms.Label();
            this.txtPrefix = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblDesc = new System.Windows.Forms.Label();
            this.txtDesc = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnLabAdd = new Guna.UI2.WinForms.Guna2Button();
            this.btnLabUpdate = new Guna.UI2.WinForms.Guna2Button();
            this.btnLabDelete = new Guna.UI2.WinForms.Guna2Button();
            this.btnLabClear = new Guna.UI2.WinForms.Guna2Button();
            this.lblUnitsTitle = new System.Windows.Forms.Label();
            this.cboUnitType = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btnAddUnits = new Guna.UI2.WinForms.Guna2Button();
            this.btnMoveUnits = new Guna.UI2.WinForms.Guna2Button();
            this.btnHistory = new Guna.UI2.WinForms.Guna2Button();
            this.dgvUnits = new Guna.UI2.WinForms.Guna2DataGridView();
            this.colUTag = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUCondition = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlUnit = new Guna.UI2.WinForms.Guna2Panel();
            this.lblUnitTitle = new System.Windows.Forms.Label();
            this.lblUnitInfo = new System.Windows.Forms.Label();
            this.lblUStatus = new System.Windows.Forms.Label();
            this.cboUnitStatus = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblUCondition = new System.Windows.Forms.Label();
            this.cboUnitCondition = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btnUnitUpdate = new Guna.UI2.WinForms.Guna2Button();
            this.btnUnitDelete = new Guna.UI2.WinForms.Guna2Button();
            this.pnlSide.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLabs)).BeginInit();
            this.pnlLab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUnits)).BeginInit();
            this.pnlUnit.SuspendLayout();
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
            this.btnLogout.HoverState.FillColor = System.Drawing.Color.FromArgb(14, 60, 34);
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
            this.lblHeader.Text = "Laboratories";
            //
            // btnTransferOut
            //
            this.btnTransferOut.BorderColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnTransferOut.BorderRadius = 9;
            this.btnTransferOut.BorderThickness = 1;
            this.btnTransferOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTransferOut.FillColor = System.Drawing.Color.White;
            this.btnTransferOut.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnTransferOut.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnTransferOut.HoverState.FillColor = System.Drawing.Color.White;
            this.btnTransferOut.Location = new System.Drawing.Point(718, 32);
            this.btnTransferOut.Name = "btnTransferOut";
            this.btnTransferOut.Size = new System.Drawing.Size(150, 38);
            this.btnTransferOut.TabIndex = 22;
            this.btnTransferOut.Text = "Transfer out...";
            //
            // btnTransfers
            //
            this.btnTransfers.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnTransfers.BorderRadius = 9;
            this.btnTransfers.BorderThickness = 1;
            this.btnTransfers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTransfers.FillColor = System.Drawing.Color.White;
            this.btnTransfers.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnTransfers.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnTransfers.HoverState.FillColor = System.Drawing.Color.White;
            this.btnTransfers.Location = new System.Drawing.Point(876, 32);
            this.btnTransfers.Name = "btnTransfers";
            this.btnTransfers.Size = new System.Drawing.Size(150, 38);
            this.btnTransfers.TabIndex = 23;
            this.btnTransfers.Text = "Transfers...";
            //
            // txtSearchLabs
            //
            this.txtSearchLabs.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.txtSearchLabs.BorderRadius = 9;
            this.txtSearchLabs.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearchLabs.DefaultText = "";
            this.txtSearchLabs.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.txtSearchLabs.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearchLabs.Location = new System.Drawing.Point(485, 34);
            this.txtSearchLabs.Name = "txtSearchLabs";
            this.txtSearchLabs.PlaceholderText = "Search laboratories";
            this.txtSearchLabs.SelectedText = "";
            this.txtSearchLabs.Size = new System.Drawing.Size(210, 36);
            this.txtSearchLabs.TabIndex = 20;
            //
            // txtSearchUnits
            //
            this.txtSearchUnits.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.txtSearchUnits.BorderRadius = 9;
            this.txtSearchUnits.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearchUnits.DefaultText = "";
            this.txtSearchUnits.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.txtSearchUnits.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearchUnits.Location = new System.Drawing.Point(575, 340);
            this.txtSearchUnits.Name = "txtSearchUnits";
            this.txtSearchUnits.PlaceholderText = "Search units";
            this.txtSearchUnits.SelectedText = "";
            this.txtSearchUnits.Size = new System.Drawing.Size(215, 30);
            this.txtSearchUnits.TabIndex = 21;
            //
            // dgvLabs
            //
            this.dgvLabs.AllowUserToAddRows = false;
            this.dgvLabs.AllowUserToDeleteRows = false;
            this.dgvLabs.AllowUserToResizeRows = false;
            this.dgvLabs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLabs.ColumnHeadersHeight = 34;
            this.dgvLabs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvLabs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colLName, this.colLDesktop, this.colLMonitor, this.colLKeyboard, this.colLMouse });
            this.dgvLabs.Location = new System.Drawing.Point(255, 84);
            this.dgvLabs.Name = "dgvLabs";
            this.dgvLabs.ReadOnly = true;
            this.dgvLabs.RowHeadersVisible = false;
            this.dgvLabs.RowTemplate.Height = 34;
            this.dgvLabs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLabs.Size = new System.Drawing.Size(440, 246);
            this.dgvLabs.TabIndex = 0;
            this.dgvLabs.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.dgvLabs.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvLabs.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvLabs.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(22, 101, 52);
            this.dgvLabs.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvLabs.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvLabs.ThemeStyle.HeaderStyle.Height = 34;
            this.dgvLabs.ThemeStyle.ReadOnly = true;
            this.dgvLabs.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvLabs.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvLabs.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.dgvLabs.ThemeStyle.RowsStyle.Height = 34;
            this.dgvLabs.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(220, 252, 231);
            this.dgvLabs.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(20, 83, 45);
            //
            // colLName
            //
            this.colLName.FillWeight = 140F;
            this.colLName.HeaderText = "Laboratory";
            this.colLName.Name = "colLName";
            this.colLName.ReadOnly = true;
            //
            // colLDesktop
            //
            this.colLDesktop.FillWeight = 70F;
            this.colLDesktop.HeaderText = "Desktop";
            this.colLDesktop.Name = "colLDesktop";
            this.colLDesktop.ReadOnly = true;
            //
            // colLMonitor
            //
            this.colLMonitor.FillWeight = 70F;
            this.colLMonitor.HeaderText = "Monitor";
            this.colLMonitor.Name = "colLMonitor";
            this.colLMonitor.ReadOnly = true;
            //
            // colLKeyboard
            //
            this.colLKeyboard.FillWeight = 75F;
            this.colLKeyboard.HeaderText = "Keyboard";
            this.colLKeyboard.Name = "colLKeyboard";
            this.colLKeyboard.ReadOnly = true;
            //
            // colLMouse
            //
            this.colLMouse.FillWeight = 65F;
            this.colLMouse.HeaderText = "Mouse";
            this.colLMouse.Name = "colLMouse";
            this.colLMouse.ReadOnly = true;
            //
            // pnlLab
            //
            this.pnlLab.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlLab.BorderRadius = 12;
            this.pnlLab.BorderThickness = 1;
            this.pnlLab.Controls.Add(this.lblLabTitle);
            this.pnlLab.Controls.Add(this.lblName);
            this.pnlLab.Controls.Add(this.txtName);
            this.pnlLab.Controls.Add(this.lblPrefix);
            this.pnlLab.Controls.Add(this.txtPrefix);
            this.pnlLab.Controls.Add(this.lblDesc);
            this.pnlLab.Controls.Add(this.txtDesc);
            this.pnlLab.Controls.Add(this.btnLabAdd);
            this.pnlLab.Controls.Add(this.btnLabUpdate);
            this.pnlLab.Controls.Add(this.btnLabDelete);
            this.pnlLab.Controls.Add(this.btnLabClear);
            this.pnlLab.FillColor = System.Drawing.Color.White;
            this.pnlLab.Location = new System.Drawing.Point(710, 84);
            this.pnlLab.Name = "pnlLab";
            this.pnlLab.Size = new System.Drawing.Size(386, 246);
            //
            // lblLabTitle
            //
            this.lblLabTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblLabTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblLabTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblLabTitle.Location = new System.Drawing.Point(16, 10);
            this.lblLabTitle.Name = "lblLabTitle";
            this.lblLabTitle.Size = new System.Drawing.Size(354, 26);
            this.lblLabTitle.Text = "Laboratory details";
            //
            // lblName
            //
            this.lblName.BackColor = System.Drawing.Color.Transparent;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblName.Location = new System.Drawing.Point(16, 40);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(210, 20);
            this.lblName.Text = "Name";
            //
            // txtName
            //
            this.txtName.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.txtName.BorderRadius = 9;
            this.txtName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtName.DefaultText = "";
            this.txtName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtName.Location = new System.Drawing.Point(16, 60);
            this.txtName.Name = "txtName";
            this.txtName.PlaceholderText = "Laboratory 7";
            this.txtName.SelectedText = "";
            this.txtName.Size = new System.Drawing.Size(210, 36);
            this.txtName.TabIndex = 0;
            //
            // lblPrefix
            //
            this.lblPrefix.BackColor = System.Drawing.Color.Transparent;
            this.lblPrefix.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPrefix.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblPrefix.Location = new System.Drawing.Point(16, 104);
            this.lblPrefix.Name = "lblPrefix";
            this.lblPrefix.Size = new System.Drawing.Size(210, 20);
            this.lblPrefix.Text = "Tag prefix (start of the unit tags)";
            //
            // txtPrefix
            //
            this.txtPrefix.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.txtPrefix.BorderRadius = 9;
            this.txtPrefix.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPrefix.DefaultText = "";
            this.txtPrefix.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.txtPrefix.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtPrefix.Location = new System.Drawing.Point(16, 124);
            this.txtPrefix.Name = "txtPrefix";
            this.txtPrefix.PlaceholderText = "LAB7";
            this.txtPrefix.SelectedText = "";
            this.txtPrefix.Size = new System.Drawing.Size(210, 36);
            this.txtPrefix.TabIndex = 1;
            //
            // lblDesc
            //
            this.lblDesc.BackColor = System.Drawing.Color.Transparent;
            this.lblDesc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDesc.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblDesc.Location = new System.Drawing.Point(16, 168);
            this.lblDesc.Name = "lblDesc";
            this.lblDesc.Size = new System.Drawing.Size(210, 20);
            this.lblDesc.Text = "Description (optional)";
            //
            // txtDesc
            //
            this.txtDesc.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.txtDesc.BorderRadius = 9;
            this.txtDesc.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDesc.DefaultText = "";
            this.txtDesc.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.txtDesc.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtDesc.Location = new System.Drawing.Point(16, 188);
            this.txtDesc.Name = "txtDesc";
            this.txtDesc.PlaceholderText = "Room, building, class...";
            this.txtDesc.SelectedText = "";
            this.txtDesc.Size = new System.Drawing.Size(210, 36);
            this.txtDesc.TabIndex = 2;
            //
            // btnLabAdd
            //
            this.btnLabAdd.BorderRadius = 9;
            this.btnLabAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLabAdd.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnLabAdd.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnLabAdd.ForeColor = System.Drawing.Color.White;
            this.btnLabAdd.HoverState.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnLabAdd.Location = new System.Drawing.Point(244, 60);
            this.btnLabAdd.Name = "btnLabAdd";
            this.btnLabAdd.Size = new System.Drawing.Size(126, 38);
            this.btnLabAdd.TabIndex = 3;
            this.btnLabAdd.Text = "Add";
            //
            // btnLabUpdate
            //
            this.btnLabUpdate.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnLabUpdate.BorderRadius = 9;
            this.btnLabUpdate.BorderThickness = 1;
            this.btnLabUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLabUpdate.FillColor = System.Drawing.Color.White;
            this.btnLabUpdate.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnLabUpdate.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnLabUpdate.HoverState.FillColor = System.Drawing.Color.White;
            this.btnLabUpdate.Location = new System.Drawing.Point(244, 106);
            this.btnLabUpdate.Name = "btnLabUpdate";
            this.btnLabUpdate.Size = new System.Drawing.Size(126, 38);
            this.btnLabUpdate.TabIndex = 4;
            this.btnLabUpdate.Text = "Update";
            //
            // btnLabDelete
            //
            this.btnLabDelete.BorderColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnLabDelete.BorderRadius = 9;
            this.btnLabDelete.BorderThickness = 1;
            this.btnLabDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLabDelete.FillColor = System.Drawing.Color.White;
            this.btnLabDelete.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnLabDelete.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnLabDelete.HoverState.FillColor = System.Drawing.Color.White;
            this.btnLabDelete.Location = new System.Drawing.Point(244, 152);
            this.btnLabDelete.Name = "btnLabDelete";
            this.btnLabDelete.Size = new System.Drawing.Size(126, 38);
            this.btnLabDelete.TabIndex = 5;
            this.btnLabDelete.Text = "Delete";
            //
            // btnLabClear
            //
            this.btnLabClear.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnLabClear.BorderRadius = 9;
            this.btnLabClear.BorderThickness = 1;
            this.btnLabClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLabClear.FillColor = System.Drawing.Color.White;
            this.btnLabClear.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnLabClear.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnLabClear.HoverState.FillColor = System.Drawing.Color.White;
            this.btnLabClear.Location = new System.Drawing.Point(244, 198);
            this.btnLabClear.Name = "btnLabClear";
            this.btnLabClear.Size = new System.Drawing.Size(126, 38);
            this.btnLabClear.TabIndex = 6;
            this.btnLabClear.Text = "Clear";
            //
            // lblUnitsTitle
            //
            this.lblUnitsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblUnitsTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblUnitsTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblUnitsTitle.Location = new System.Drawing.Point(255, 344);
            this.lblUnitsTitle.Name = "lblUnitsTitle";
            this.lblUnitsTitle.Size = new System.Drawing.Size(310, 26);
            this.lblUnitsTitle.Text = "Units in this laboratory";
            //
            // cboUnitType
            //
            this.cboUnitType.BackColor = System.Drawing.Color.Transparent;
            this.cboUnitType.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.cboUnitType.BorderRadius = 9;
            this.cboUnitType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboUnitType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUnitType.FocusedColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboUnitType.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboUnitType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboUnitType.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cboUnitType.ItemHeight = 30;
            this.cboUnitType.Items.AddRange(new object[] { "All types", "Desktop", "Monitor", "Keyboard", "Mouse" });
            this.cboUnitType.Location = new System.Drawing.Point(255, 374);
            this.cboUnitType.Name = "cboUnitType";
            this.cboUnitType.Size = new System.Drawing.Size(170, 36);
            this.cboUnitType.StartIndex = 0;
            this.cboUnitType.TabIndex = 7;
            //
            // btnAddUnits
            //
            this.btnAddUnits.BorderRadius = 9;
            this.btnAddUnits.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddUnits.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnAddUnits.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnAddUnits.ForeColor = System.Drawing.Color.White;
            this.btnAddUnits.HoverState.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnAddUnits.Location = new System.Drawing.Point(440, 374);
            this.btnAddUnits.Name = "btnAddUnits";
            this.btnAddUnits.Size = new System.Drawing.Size(160, 36);
            this.btnAddUnits.TabIndex = 8;
            this.btnAddUnits.Text = "Add units...";
            //
            // btnMoveUnits
            //
            this.btnMoveUnits.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnMoveUnits.BorderRadius = 9;
            this.btnMoveUnits.BorderThickness = 1;
            this.btnMoveUnits.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMoveUnits.FillColor = System.Drawing.Color.White;
            this.btnMoveUnits.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnMoveUnits.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnMoveUnits.HoverState.FillColor = System.Drawing.Color.White;
            this.btnMoveUnits.Location = new System.Drawing.Point(610, 374);
            this.btnMoveUnits.Name = "btnMoveUnits";
            this.btnMoveUnits.Size = new System.Drawing.Size(88, 36);
            this.btnMoveUnits.TabIndex = 10;
            this.btnMoveUnits.Text = "Move...";
            //
            // btnHistory
            //
            this.btnHistory.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnHistory.BorderRadius = 9;
            this.btnHistory.BorderThickness = 1;
            this.btnHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHistory.FillColor = System.Drawing.Color.White;
            this.btnHistory.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnHistory.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnHistory.HoverState.FillColor = System.Drawing.Color.White;
            this.btnHistory.Location = new System.Drawing.Point(706, 374);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new System.Drawing.Size(84, 36);
            this.btnHistory.TabIndex = 11;
            this.btnHistory.Text = "History";
            //
            // dgvUnits
            //
            this.dgvUnits.AllowUserToAddRows = false;
            this.dgvUnits.AllowUserToDeleteRows = false;
            this.dgvUnits.AllowUserToResizeRows = false;
            this.dgvUnits.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUnits.ColumnHeadersHeight = 34;
            this.dgvUnits.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvUnits.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colUTag, this.colUType, this.colUStatus, this.colUCondition });
            this.dgvUnits.Location = new System.Drawing.Point(255, 418);
            this.dgvUnits.Name = "dgvUnits";
            this.dgvUnits.ReadOnly = true;
            this.dgvUnits.RowHeadersVisible = false;
            this.dgvUnits.RowTemplate.Height = 34;
            this.dgvUnits.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUnits.Size = new System.Drawing.Size(535, 232);
            this.dgvUnits.TabIndex = 9;
            this.dgvUnits.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.dgvUnits.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvUnits.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvUnits.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(22, 101, 52);
            this.dgvUnits.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvUnits.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvUnits.ThemeStyle.HeaderStyle.Height = 34;
            this.dgvUnits.ThemeStyle.ReadOnly = true;
            this.dgvUnits.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvUnits.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvUnits.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.dgvUnits.ThemeStyle.RowsStyle.Height = 34;
            this.dgvUnits.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(220, 252, 231);
            this.dgvUnits.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(20, 83, 45);
            //
            // colUTag
            //
            this.colUTag.FillWeight = 110F;
            this.colUTag.HeaderText = "Tag";
            this.colUTag.Name = "colUTag";
            this.colUTag.ReadOnly = true;
            //
            // colUType
            //
            this.colUType.FillWeight = 80F;
            this.colUType.HeaderText = "Type";
            this.colUType.Name = "colUType";
            this.colUType.ReadOnly = true;
            //
            // colUStatus
            //
            this.colUStatus.FillWeight = 90F;
            this.colUStatus.HeaderText = "Status";
            this.colUStatus.Name = "colUStatus";
            this.colUStatus.ReadOnly = true;
            //
            // colUCondition
            //
            this.colUCondition.FillWeight = 70F;
            this.colUCondition.HeaderText = "Condition";
            this.colUCondition.Name = "colUCondition";
            this.colUCondition.ReadOnly = true;
            //
            // pnlUnit
            //
            this.pnlUnit.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlUnit.BorderRadius = 12;
            this.pnlUnit.BorderThickness = 1;
            this.pnlUnit.Controls.Add(this.lblUnitTitle);
            this.pnlUnit.Controls.Add(this.lblUnitInfo);
            this.pnlUnit.Controls.Add(this.lblUStatus);
            this.pnlUnit.Controls.Add(this.cboUnitStatus);
            this.pnlUnit.Controls.Add(this.lblUCondition);
            this.pnlUnit.Controls.Add(this.cboUnitCondition);
            this.pnlUnit.Controls.Add(this.btnUnitUpdate);
            this.pnlUnit.Controls.Add(this.btnUnitDelete);
            this.pnlUnit.FillColor = System.Drawing.Color.White;
            this.pnlUnit.Location = new System.Drawing.Point(805, 344);
            this.pnlUnit.Name = "pnlUnit";
            this.pnlUnit.Size = new System.Drawing.Size(291, 306);
            //
            // lblUnitTitle
            //
            this.lblUnitTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblUnitTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblUnitTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblUnitTitle.Location = new System.Drawing.Point(16, 12);
            this.lblUnitTitle.Name = "lblUnitTitle";
            this.lblUnitTitle.Size = new System.Drawing.Size(259, 26);
            this.lblUnitTitle.Text = "Selected unit";
            //
            // lblUnitInfo
            //
            this.lblUnitInfo.BackColor = System.Drawing.Color.Transparent;
            this.lblUnitInfo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblUnitInfo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblUnitInfo.Location = new System.Drawing.Point(16, 40);
            this.lblUnitInfo.Name = "lblUnitInfo";
            this.lblUnitInfo.Size = new System.Drawing.Size(259, 46);
            this.lblUnitInfo.Text = "Pick a unit from the list.";
            //
            // lblUStatus
            //
            this.lblUStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblUStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUStatus.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblUStatus.Location = new System.Drawing.Point(16, 92);
            this.lblUStatus.Name = "lblUStatus";
            this.lblUStatus.Size = new System.Drawing.Size(259, 22);
            this.lblUStatus.Text = "Status";
            //
            // cboUnitStatus
            //
            this.cboUnitStatus.BackColor = System.Drawing.Color.Transparent;
            this.cboUnitStatus.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.cboUnitStatus.BorderRadius = 9;
            this.cboUnitStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboUnitStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUnitStatus.FocusedColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboUnitStatus.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboUnitStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboUnitStatus.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cboUnitStatus.ItemHeight = 30;
            this.cboUnitStatus.Items.AddRange(new object[] { "Available", "Borrowed", "Under Repair", "Damaged", "Disposed" });
            this.cboUnitStatus.Location = new System.Drawing.Point(16, 114);
            this.cboUnitStatus.Name = "cboUnitStatus";
            this.cboUnitStatus.Size = new System.Drawing.Size(259, 36);
            this.cboUnitStatus.StartIndex = 0;
            this.cboUnitStatus.TabIndex = 0;
            //
            // lblUCondition
            //
            this.lblUCondition.BackColor = System.Drawing.Color.Transparent;
            this.lblUCondition.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUCondition.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblUCondition.Location = new System.Drawing.Point(16, 156);
            this.lblUCondition.Name = "lblUCondition";
            this.lblUCondition.Size = new System.Drawing.Size(259, 22);
            this.lblUCondition.Text = "Condition";
            //
            // cboUnitCondition
            //
            this.cboUnitCondition.BackColor = System.Drawing.Color.Transparent;
            this.cboUnitCondition.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.cboUnitCondition.BorderRadius = 9;
            this.cboUnitCondition.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboUnitCondition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUnitCondition.FocusedColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboUnitCondition.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.cboUnitCondition.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboUnitCondition.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cboUnitCondition.ItemHeight = 30;
            this.cboUnitCondition.Items.AddRange(new object[] { "Good", "Fair", "Poor" });
            this.cboUnitCondition.Location = new System.Drawing.Point(16, 178);
            this.cboUnitCondition.Name = "cboUnitCondition";
            this.cboUnitCondition.Size = new System.Drawing.Size(259, 36);
            this.cboUnitCondition.StartIndex = 0;
            this.cboUnitCondition.TabIndex = 1;
            //
            // btnUnitUpdate
            //
            this.btnUnitUpdate.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnUnitUpdate.BorderRadius = 9;
            this.btnUnitUpdate.BorderThickness = 1;
            this.btnUnitUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUnitUpdate.FillColor = System.Drawing.Color.White;
            this.btnUnitUpdate.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnUnitUpdate.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnUnitUpdate.HoverState.FillColor = System.Drawing.Color.White;
            this.btnUnitUpdate.Location = new System.Drawing.Point(16, 214);
            this.btnUnitUpdate.Name = "btnUnitUpdate";
            this.btnUnitUpdate.Size = new System.Drawing.Size(259, 40);
            this.btnUnitUpdate.TabIndex = 2;
            this.btnUnitUpdate.Text = "Update unit";
            //
            // btnUnitDelete
            //
            this.btnUnitDelete.BorderColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnUnitDelete.BorderRadius = 9;
            this.btnUnitDelete.BorderThickness = 1;
            this.btnUnitDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUnitDelete.FillColor = System.Drawing.Color.White;
            this.btnUnitDelete.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnUnitDelete.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnUnitDelete.HoverState.FillColor = System.Drawing.Color.White;
            this.btnUnitDelete.Location = new System.Drawing.Point(16, 260);
            this.btnUnitDelete.Name = "btnUnitDelete";
            this.btnUnitDelete.Size = new System.Drawing.Size(259, 38);
            this.btnUnitDelete.TabIndex = 3;
            this.btnUnitDelete.Text = "Remove unit";
            //
            // LaboratoriesForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1126, 669);
            this.Controls.Add(this.pnlSide);
            this.Controls.Add(this.ctlClose);
            this.Controls.Add(this.ctlMin);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.btnTransferOut);
            this.Controls.Add(this.btnTransfers);
            this.Controls.Add(this.txtSearchLabs);
            this.Controls.Add(this.txtSearchUnits);
            this.Controls.Add(this.dgvLabs);
            this.Controls.Add(this.pnlLab);
            this.Controls.Add(this.lblUnitsTitle);
            this.Controls.Add(this.cboUnitType);
            this.Controls.Add(this.btnAddUnits);
            this.Controls.Add(this.btnMoveUnits);
            this.Controls.Add(this.btnHistory);
            this.Controls.Add(this.dgvUnits);
            this.Controls.Add(this.pnlUnit);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "LaboratoriesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Laboratories";
            this.pnlSide.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLabs)).EndInit();
            this.pnlLab.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUnits)).EndInit();
            this.pnlUnit.ResumeLayout(false);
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
        private Guna.UI2.WinForms.Guna2Button btnTransferOut;
        private Guna.UI2.WinForms.Guna2Button btnTransfers;
        private Guna.UI2.WinForms.Guna2TextBox txtSearchLabs;
        private Guna.UI2.WinForms.Guna2TextBox txtSearchUnits;
        private Guna.UI2.WinForms.Guna2DataGridView dgvLabs;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLDesktop;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLMonitor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLKeyboard;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLMouse;
        private Guna.UI2.WinForms.Guna2Panel pnlLab;
        private System.Windows.Forms.Label lblLabTitle;
        private System.Windows.Forms.Label lblName;
        private Guna.UI2.WinForms.Guna2TextBox txtName;
        private System.Windows.Forms.Label lblPrefix;
        private Guna.UI2.WinForms.Guna2TextBox txtPrefix;
        private System.Windows.Forms.Label lblDesc;
        private Guna.UI2.WinForms.Guna2TextBox txtDesc;
        private Guna.UI2.WinForms.Guna2Button btnLabAdd;
        private Guna.UI2.WinForms.Guna2Button btnLabUpdate;
        private Guna.UI2.WinForms.Guna2Button btnLabDelete;
        private Guna.UI2.WinForms.Guna2Button btnLabClear;
        private System.Windows.Forms.Label lblUnitsTitle;
        private Guna.UI2.WinForms.Guna2ComboBox cboUnitType;
        private Guna.UI2.WinForms.Guna2Button btnAddUnits;
        private Guna.UI2.WinForms.Guna2Button btnMoveUnits;
        private Guna.UI2.WinForms.Guna2Button btnHistory;
        private Guna.UI2.WinForms.Guna2DataGridView dgvUnits;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUTag;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUCondition;
        private Guna.UI2.WinForms.Guna2Panel pnlUnit;
        private System.Windows.Forms.Label lblUnitTitle;
        private System.Windows.Forms.Label lblUnitInfo;
        private System.Windows.Forms.Label lblUStatus;
        private Guna.UI2.WinForms.Guna2ComboBox cboUnitStatus;
        private System.Windows.Forms.Label lblUCondition;
        private Guna.UI2.WinForms.Guna2ComboBox cboUnitCondition;
        private Guna.UI2.WinForms.Guna2Button btnUnitUpdate;
        private Guna.UI2.WinForms.Guna2Button btnUnitDelete;
    }
}

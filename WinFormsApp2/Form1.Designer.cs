namespace WinFormsApp2
{
    partial class Form1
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
            this.pnlLeft = new Guna.UI2.WinForms.Guna2GradientPanel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblBrandSub = new System.Windows.Forms.Label();
            this.ctlClose = new Guna.UI2.WinForms.Guna2ControlBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.txtUsername = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.chkShowPassword = new Guna.UI2.WinForms.Guna2CheckBox();
            this.lblError = new System.Windows.Forms.Label();
            this.btnSignIn = new Guna.UI2.WinForms.Guna2Button();
            this.lblFooter = new System.Windows.Forms.Label();
            this.pnlLeft.SuspendLayout();
            this.SuspendLayout();
            //
            // borderlessForm
            //
            this.borderlessForm.BorderRadius = 20;
            this.borderlessForm.ContainerControl = this;
            this.borderlessForm.DockIndicatorTransparencyValue = 0.6D;
            this.borderlessForm.TransparentWhileDrag = true;
            //
            // pnlLeft
            //
            this.pnlLeft.Controls.Add(this.lblBrand);
            this.pnlLeft.Controls.Add(this.lblBrandSub);
            this.pnlLeft.FillColor = System.Drawing.Color.FromArgb(22, 101, 52);
            this.pnlLeft.FillColor2 = System.Drawing.Color.FromArgb(20, 83, 45);
            this.pnlLeft.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(440, 620);
            this.pnlLeft.TabIndex = 0;
            //
            // lblBrand
            //
            this.lblBrand.BackColor = System.Drawing.Color.Transparent;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(40, 190);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(370, 170);
            this.lblBrand.Text = "Laboratory Equipment Inventory";
            //
            // lblBrandSub
            //
            this.lblBrandSub.BackColor = System.Drawing.Color.Transparent;
            this.lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(220, 252, 231);
            this.lblBrandSub.Location = new System.Drawing.Point(44, 375);
            this.lblBrandSub.Name = "lblBrandSub";
            this.lblBrandSub.Size = new System.Drawing.Size(350, 90);
            this.lblBrandSub.Text = "Track, borrow, return and maintain every instrument in one place.";
            //
            // ctlClose
            //
            this.ctlClose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.ctlClose.FillColor = System.Drawing.Color.Transparent;
            this.ctlClose.HoverState.FillColor = System.Drawing.Color.Transparent;
            this.ctlClose.HoverState.IconColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.ctlClose.IconColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.ctlClose.Location = new System.Drawing.Point(950, 10);
            this.ctlClose.Name = "ctlClose";
            this.ctlClose.Size = new System.Drawing.Size(42, 32);
            this.ctlClose.TabStop = false;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTitle.Location = new System.Drawing.Point(494, 90);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Welcome back";
            //
            // lblSubtitle
            //
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSubtitle.Location = new System.Drawing.Point(500, 160);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "Sign in to continue";
            //
            // txtUsername
            //
            this.txtUsername.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.txtUsername.BorderRadius = 12;
            this.txtUsername.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUsername.DefaultText = "";
            this.txtUsername.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.txtUsername.Location = new System.Drawing.Point(500, 220);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.PlaceholderText = "Username";
            this.txtUsername.SelectedText = "";
            this.txtUsername.Size = new System.Drawing.Size(440, 58);
            this.txtUsername.TabIndex = 0;
            //
            // txtPassword
            //
            this.txtPassword.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.txtPassword.BorderRadius = 12;
            this.txtPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPassword.DefaultText = "";
            this.txtPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.txtPassword.Location = new System.Drawing.Point(500, 298);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PlaceholderText = "Password";
            this.txtPassword.SelectedText = "";
            this.txtPassword.Size = new System.Drawing.Size(440, 58);
            this.txtPassword.TabIndex = 1;
            this.txtPassword.UseSystemPasswordChar = true;
            //
            // chkShowPassword
            //
            this.chkShowPassword.CheckedState.BorderColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.chkShowPassword.CheckedState.BorderRadius = 4;
            this.chkShowPassword.CheckedState.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.chkShowPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.chkShowPassword.Location = new System.Drawing.Point(500, 376);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Size = new System.Drawing.Size(240, 28);
            this.chkShowPassword.TabIndex = 2;
            this.chkShowPassword.Text = "Show password";
            this.chkShowPassword.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.chkShowPassword.UncheckedState.BorderRadius = 4;
            this.chkShowPassword.UncheckedState.BorderThickness = 1;
            this.chkShowPassword.UncheckedState.FillColor = System.Drawing.Color.White;
            //
            // lblError
            //
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblError.Location = new System.Drawing.Point(500, 414);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(440, 28);
            this.lblError.Text = "";
            //
            // btnSignIn
            //
            this.btnSignIn.Animated = true;
            this.btnSignIn.BorderRadius = 12;
            this.btnSignIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSignIn.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnSignIn.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnSignIn.ForeColor = System.Drawing.Color.White;
            this.btnSignIn.HoverState.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnSignIn.Location = new System.Drawing.Point(500, 452);
            this.btnSignIn.Name = "btnSignIn";
            this.btnSignIn.Size = new System.Drawing.Size(440, 58);
            this.btnSignIn.TabIndex = 3;
            this.btnSignIn.Text = "Sign in";
            this.btnSignIn.Click += new System.EventHandler(this.btnSignIn_Click);
            //
            // lblFooter
            //
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblFooter.Location = new System.Drawing.Point(500, 545);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(440, 28);
            this.lblFooter.Text = "Forgot your password? Ask the system administrator.";
            //
            // Form1
            //
            this.AcceptButton = this.btnSignIn;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 620);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.ctlClose);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.chkShowPassword);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.btnSignIn);
            this.Controls.Add(this.lblFooter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login";
            this.pnlLeft.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm borderlessForm;
        private Guna.UI2.WinForms.Guna2GradientPanel pnlLeft;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblBrandSub;
        private Guna.UI2.WinForms.Guna2ControlBox ctlClose;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private Guna.UI2.WinForms.Guna2TextBox txtUsername;
        private Guna.UI2.WinForms.Guna2TextBox txtPassword;
        private Guna.UI2.WinForms.Guna2CheckBox chkShowPassword;
        private System.Windows.Forms.Label lblError;
        private Guna.UI2.WinForms.Guna2Button btnSignIn;
        private System.Windows.Forms.Label lblFooter;
    }
}

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            chkShowPassword.CheckedChanged += (s, e) =>
                txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            txtUsername.TextChanged += (s, e) => lblError.Text = "";
            txtPassword.TextChanged += (s, e) => lblError.Text = "";
        }

        private void btnSignIn_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username.Length == 0 || password.Length == 0)
            {
                lblError.Text = "Enter your username and password.";
                return;
            }

            try
            {
                var users = Db.Query(
                    "SELECT id, username, password_hash, full_name, role, is_active FROM users WHERE username = @u",
                    ("@u", username));

                if (users.Rows.Count == 0 || !Security.Verify(password, users.Rows[0]["password_hash"].ToString()!))
                {
                    // Clear the box first: clearing it runs the TextChanged handler, which empties the message.
                    txtPassword.Clear();
                    lblError.Text = "Wrong username or password.";
                    txtPassword.Focus();
                    return;
                }

                var user = users.Rows[0];

                // The password is right, so it's safe to say why the account can't be used.
                if (Convert.ToInt32(user["is_active"]) == 0)
                {
                    lblError.Text = "This account is disabled. Ask an Admin.";
                    return;
                }

                Session.SignIn(Convert.ToInt32(user["id"]), user["username"].ToString()!,
                    user["full_name"].ToString()!, user["role"].ToString()!);
                Db.Audit("Login", "User", Session.UserId, "Signed in");
                Navigator.Show(new DashboardForm());
            }
            catch (Exception ex)
            {
                lblError.Text = Db.Friendly(ex);
            }
        }
    }
}

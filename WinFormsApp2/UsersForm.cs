using System.Data;

namespace WinFormsApp2
{
    /// <summary>Admin-only screen: approve sign-ups, disable accounts, change roles, reset passwords.</summary>
    public partial class UsersForm : Form
    {
        private DataRow? _selected;
        private bool _loading;

        public UsersForm()
        {
            InitializeComponent();
            Navigator.AttachMenu(this, btnNavDashboard, btnNavEquipment, btnNavBorrow,
                btnNavMaintenance, btnNavBorrowers, btnNavReports, btnLogout);

            Shown += (s, e) =>
            {
                if (!Session.IsAdmin)
                {
                    Ui.Warn("Only an Admin can open the Users screen.", "Not allowed");
                    Navigator.Show(new DashboardForm());
                    return;
                }

                // The table selects its first row by itself when the window first appears; start with nothing selected.
                _loading = true;
                try
                {
                    dgvUsers.CurrentCell = null;
                    dgvUsers.ClearSelection();
                }
                finally
                {
                    _loading = false;
                }
                ShowSelection();
            };

            SafeLoad();
            ShowSelection();

            txtSearch.TextChanged += (s, e) => SafeLoad();
            cboFilterStatus.SelectedIndexChanged += (s, e) => SafeLoad();
            dgvUsers.SelectionChanged += (s, e) => ShowSelection();
            btnApprove.Click += btnApprove_Click;
            btnDisable.Click += btnDisable_Click;
            btnSaveRole.Click += btnSaveRole_Click;
            btnResetPw.Click += btnResetPw_Click;
        }

        private static string StatusOf(DataRow row)
        {
            if (Convert.ToInt32(row["is_active"]) == 1) return "Active";
            return row["approved_at"] is DBNull ? "Pending" : "Disabled";
        }

        private void SafeLoad()
        {
            if (_loading) return;
            try { LoadGrid(); }
            catch (Exception ex) { Ui.Error(Db.Friendly(ex)); }
        }

        private void LoadGrid()
        {
            _loading = true;
            try
            {
                string search = txtSearch.Text.Trim();
                string statusFilter = cboFilterStatus.SelectedIndex > 0 ? cboFilterStatus.Text : "";

                var table = Db.Query(@"
                    SELECT id, username, full_name, role, is_active, approved_at, created_at
                    FROM users
                    WHERE (@s = '' OR username LIKE CONCAT('%', @s, '%') OR full_name LIKE CONCAT('%', @s, '%'))
                    ORDER BY (is_active = 0 AND approved_at IS NULL) DESC, full_name",
                    ("@s", search));

                dgvUsers.Rows.Clear();
                int shown = 0;
                foreach (DataRow row in table.Rows)
                {
                    string status = StatusOf(row);
                    if (statusFilter.Length > 0 && status != statusFilter) continue;

                    int index = dgvUsers.Rows.Add(row["username"], row["full_name"], row["role"], status,
                        Convert.ToDateTime(row["created_at"]).ToString("MMM dd, yyyy"));
                    var gridRow = dgvUsers.Rows[index];
                    gridRow.Tag = row;
                    gridRow.Cells[colUStatus.Index].Style.ForeColor = status switch
                    {
                        "Active" => Color.FromArgb(21, 128, 61),
                        "Pending" => Color.FromArgb(180, 83, 9),
                        _ => Color.FromArgb(185, 28, 28)
                    };
                    shown++;
                }

                lblCount.Text = shown == 1 ? "1 user" : $"{shown} users";
                Navigator.StyleGrid(dgvUsers);
                _selected = null;
            }
            finally
            {
                _loading = false;
            }
            ShowSelection();
        }

        private void ShowSelection()
        {
            if (_loading) return;

            _selected = dgvUsers.SelectedRows.Count > 0 ? dgvUsers.SelectedRows[0].Tag as DataRow : null;
            bool has = _selected != null;

            btnSaveRole.Enabled = btnResetPw.Enabled = cboRole.Enabled = has;
            btnApprove.Visible = btnDisable.Visible = false;

            if (!has)
            {
                lblName.Text = "No user selected";
                lblInfo.Text = "Pick a user from the list.";
                return;
            }

            string status = StatusOf(_selected!);
            lblName.Text = _selected!["full_name"].ToString();
            lblInfo.Text = $"Username: {_selected["username"]}\r\nStatus: {status}";
            Ui.SelectText(cboRole, _selected["role"].ToString() ?? "");

            if (status == "Active") btnDisable.Visible = true;
            else
            {
                btnApprove.Visible = true;
                btnApprove.Text = status == "Pending" ? "Approve account" : "Enable account";
            }
        }

        private int SelectedUserId => Convert.ToInt32(_selected!["id"]);

        /// <summary>True when other active Admins would remain if this user were disabled or demoted.</summary>
        private bool AnotherActiveAdminExists(int exceptUserId) =>
            Convert.ToInt64(Db.Scalar("SELECT COUNT(*) FROM users WHERE role = 'Admin' AND is_active = 1 AND id <> @id",
                ("@id", exceptUserId))!) > 0;

        private void btnApprove_Click(object? sender, EventArgs e)
        {
            if (_selected == null) return;
            try
            {
                bool wasPending = StatusOf(_selected) == "Pending";
                Db.Execute(@"UPDATE users
                             SET is_active = 1, approved_at = IFNULL(approved_at, NOW()), approved_by = IFNULL(approved_by, @me)
                             WHERE id = @id",
                    ("@me", Session.UserId), ("@id", SelectedUserId));
                Db.Audit(wasPending ? "Approve" : "Enable", "User", SelectedUserId, _selected["username"].ToString() ?? "");
                LoadGrid();
            }
            catch (Exception ex)
            {
                Ui.Error(Db.Friendly(ex));
            }
        }

        private void btnDisable_Click(object? sender, EventArgs e)
        {
            if (_selected == null) return;
            int id = SelectedUserId;
            if (id == Session.UserId) { Ui.Warn("You can't disable your own account.", "Not allowed"); return; }

            try
            {
                if (_selected["role"].ToString() == "Admin" && !AnotherActiveAdminExists(id))
                {
                    Ui.Warn("At least one active Admin is required.", "Not allowed");
                    return;
                }
                if (!Ui.Confirm($"Disable {_selected["username"]}? They won't be able to sign in until you enable the account again."))
                    return;

                Db.Execute("UPDATE users SET is_active = 0 WHERE id = @id", ("@id", id));
                Db.Audit("Disable", "User", id, _selected["username"].ToString() ?? "");
                LoadGrid();
            }
            catch (Exception ex)
            {
                Ui.Error(Db.Friendly(ex));
            }
        }

        private void btnSaveRole_Click(object? sender, EventArgs e)
        {
            if (_selected == null) return;
            int id = SelectedUserId;
            string newRole = cboRole.Text;
            string oldRole = _selected["role"].ToString() ?? "";
            if (newRole == oldRole) { Ui.Info("That's already their role."); return; }
            if (id == Session.UserId) { Ui.Warn("You can't change your own role.", "Not allowed"); return; }

            try
            {
                if (oldRole == "Admin" && !AnotherActiveAdminExists(id))
                {
                    Ui.Warn("At least one active Admin is required.", "Not allowed");
                    return;
                }
                if (!Ui.Confirm($"Change {_selected["username"]} from {oldRole} to {newRole}?")) return;

                Db.Execute("UPDATE users SET role = @r WHERE id = @id", ("@r", newRole), ("@id", id));
                Db.Audit("Change role", "User", id, $"{_selected["username"]}: {oldRole} to {newRole}");
                LoadGrid();
            }
            catch (Exception ex)
            {
                Ui.Error(Db.Friendly(ex));
            }
        }

        private void btnResetPw_Click(object? sender, EventArgs e)
        {
            if (_selected == null) return;
            int id = SelectedUserId;
            string username = _selected["username"].ToString() ?? "";

            string? newPassword = Dialogs.PromptNewPassword(username);
            if (newPassword == null) return;

            try
            {
                Db.Execute("UPDATE users SET password_hash = @p WHERE id = @id",
                    ("@p", Security.Hash(newPassword)), ("@id", id));
                Db.Audit("Reset password", "User", id, username);

                Ui.Info(id == Session.UserId
                    ? "Your password was changed. Use it the next time you sign in."
                    : $"The password for {username} was changed. Give them the temporary password you set.");
            }
            catch (Exception ex)
            {
                Ui.Error(Db.Friendly(ex));
            }
        }
    }
}

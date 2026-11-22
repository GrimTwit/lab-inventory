using Guna.UI2.WinForms;

namespace WinFormsApp2
{
    /// <summary>
    /// Opens one screen at a time. Showing a new form closes the previous one;
    /// closing the current form with its X button exits the app.
    /// </summary>
    internal static class Navigator
    {
        private static Form? _current;

        public static void Show(Form next)
        {
            var previous = _current;
            _current = next;
            next.FormClosed += (s, e) =>
            {
                if (_current == next) Application.Exit();
            };
            next.Show();
            previous?.Close();
        }

        /// <summary>Connects the left-menu buttons that every main screen shares.</summary>
        public static void AttachMenu(
            Form self,
            Guna2Button dashboard, Guna2Button equipment, Guna2Button borrow,
            Guna2Button maintenance, Guna2Button borrowers, Guna2Button reports,
            Guna2Button logout)
        {
            if (self.Controls.Find("lblUser", true).FirstOrDefault() is Label userLabel)
                userLabel.Text = $"{Session.FullName} ({Session.Role})";

            dashboard.Click += (s, e) => { if (self is not DashboardForm) Show(new DashboardForm()); };
            equipment.Click += (s, e) => { if (self is not EquipmentForm) Show(new EquipmentForm()); };
            borrow.Click += (s, e) => { if (self is not BorrowForm) Show(new BorrowForm()); };
            maintenance.Click += (s, e) => { if (self is not MaintenanceForm) Show(new MaintenanceForm()); };
            borrowers.Click += (s, e) => { if (self is not BorrowersForm) Show(new BorrowersForm()); };
            reports.Click += (s, e) => { if (self is not ReportsForm) Show(new ReportsForm()); };
            logout.Click += (s, e) =>
            {
                Session.Clear();
                Show(new Form1());
            };

            // Admins get one extra menu item, placed under Reports and styled like the others.
            if (Session.IsAdmin && reports.Parent is Control menu)
            {
                bool onUsers = self is UsersForm;
                var users = new Guna2Button
                {
                    Text = "Users",
                    BorderRadius = reports.BorderRadius,
                    Cursor = Cursors.Hand,
                    FillColor = onUsers ? Color.FromArgb(21, 128, 61) : Color.Transparent,
                    Font = new Font("Segoe UI", 10.5F, onUsers ? FontStyle.Bold : FontStyle.Regular),
                    ForeColor = Color.White,
                    Size = reports.Size,
                    Location = new Point(reports.Left, reports.Top + 49),
                    TextAlign = HorizontalAlignment.Left,
                    TextOffset = new Point(14, 0),
                    HoverState = { FillColor = onUsers ? Color.FromArgb(22, 163, 74) : Color.FromArgb(21, 128, 61) }
                };
                users.Click += (s, e) => { if (self is not UsersForm) Show(new UsersForm()); };
                menu.Controls.Add(users);
            }

            if (reports.Parent is Control sidebar) StyleMenu(sidebar);
        }

        private static readonly Color SidebarColor = Color.FromArgb(21, 92, 48);
        private static readonly Color SelectedColor = Color.FromArgb(21, 128, 61);
        private static readonly Color LogoutColor = Color.FromArgb(14, 60, 34);

        /// <summary>
        /// Makes the left menu a solid color and gives every menu button the same color, so the buttons look
        /// clear (Guna can't draw a transparent button over a gradient, it shows white). No hover change.
        /// </summary>
        private static void StyleMenu(Control sidebar)
        {
            if (sidebar is Guna2GradientPanel panel)
            {
                panel.FillColor = SidebarColor;
                panel.FillColor2 = SidebarColor;
            }

            foreach (var button in sidebar.Controls.OfType<Guna2Button>())
            {
                bool highlighted = button.FillColor == SelectedColor || button.FillColor == LogoutColor;
                button.BackColor = SidebarColor;               // the corners behind the rounded edge
                if (!highlighted) button.FillColor = SidebarColor;
                button.HoverState.FillColor = button.FillColor; // no hover effect
            }
        }

        /// <summary>Keeps every table header the same green and clears the default blue highlight.</summary>
        public static void StyleGrid(Guna2DataGridView grid)
        {
            var green = Color.FromArgb(22, 101, 52);
            grid.EnableHeadersVisualStyles = false;
            var header = grid.ColumnHeadersDefaultCellStyle;
            header.BackColor = green;
            header.ForeColor = Color.White;
            header.SelectionBackColor = green;
            header.SelectionForeColor = Color.White;
            grid.CurrentCell = null;
            grid.ClearSelection();
        }
    }
}

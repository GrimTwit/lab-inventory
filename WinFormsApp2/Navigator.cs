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

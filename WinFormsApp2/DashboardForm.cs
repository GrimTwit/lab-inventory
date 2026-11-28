using System.Data;

namespace WinFormsApp2
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
            Navigator.AttachMenu(this, btnNavDashboard, btnNavEquipment, btnNavBorrow,
                btnNavMaintenance, btnNavBorrowers, btnNavReports, btnLogout);

            try
            {
                LoadStats();
                LoadOverdue();
                LoadActivity();
            }
            catch (Exception ex)
            {
                Ui.Error(Db.Friendly(ex));
            }
        }

        private void LoadStats()
        {
            var row = Db.Query(@"
                SELECT IFNULL(SUM(status <> 'Transferred'), 0) AS total,
                       IFNULL(SUM(status = 'Available'), 0) AS available,
                       IFNULL(SUM(status = 'Borrowed'), 0) AS borrowed,
                       IFNULL(SUM(status IN ('Under Repair', 'Damaged')), 0) AS problem
                FROM equipment").Rows[0];

            lblStat1Value.Text = Convert.ToInt64(row["total"]).ToString();
            lblStat2Value.Text = Convert.ToInt64(row["available"]).ToString();
            lblStat3Value.Text = Convert.ToInt64(row["borrowed"]).ToString();
            lblStat4Value.Text = Convert.ToInt64(row["problem"]).ToString();
        }

        private void LoadOverdue()
        {
            var table = Db.Query(@"
                SELECT CONCAT(e.asset_tag, '  ', e.name) AS item, b.full_name AS borrower,
                       GREATEST(DATEDIFF(CURDATE(), DATE(r.due_at)), 0) AS days_late
                FROM borrow_records r
                JOIN equipment e ON e.id = r.equipment_id
                JOIN borrowers b ON b.id = r.borrower_id
                WHERE r.returned_at IS NULL AND r.due_at < NOW()
                ORDER BY r.due_at
                LIMIT 20");

            dgvOverdue.Rows.Clear();
            foreach (DataRow row in table.Rows)
            {
                int index = dgvOverdue.Rows.Add(row["item"], row["borrower"], row["days_late"]);
                dgvOverdue.Rows[index].Cells[colOvDays.Index].Style.ForeColor = Color.FromArgb(185, 28, 28);
            }
            Navigator.StyleGrid(dgvOverdue);
        }

        private void LoadActivity()
        {
            var table = Db.Query(@"
                SELECT a.created_at, u.full_name, a.action, a.entity, IFNULL(a.details, '') AS details
                FROM audit_log a
                JOIN users u ON u.id = a.user_id
                ORDER BY a.id DESC
                LIMIT 5");

            if (table.Rows.Count == 0)
            {
                lblRecentText.Text = "No activity yet.";
                return;
            }

            var lines = table.Rows.Cast<DataRow>().Select(row =>
            {
                DateTime when = Convert.ToDateTime(row["created_at"]);
                string stamp = when.Date == DateTime.Today ? when.ToString("HH:mm") : when.ToString("MMM dd HH:mm");
                return $"{stamp}   {row["full_name"]}: {row["action"]} {row["entity"]}  {row["details"]}".TrimEnd();
            });
            lblRecentText.Text = string.Join("\r\n", lines);
        }
    }
}

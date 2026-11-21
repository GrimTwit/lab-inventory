using System.Data;
using System.Text;

namespace WinFormsApp2
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
            Navigator.AttachMenu(this, btnNavDashboard, btnNavEquipment, btnNavBorrow,
                btnNavMaintenance, btnNavBorrowers, btnNavReports, btnLogout);

            btnGenerate.Click += (s, e) => Generate();
            btnCsv.Click += (s, e) => ExportCsv();
            btnExcel.Click += (s, e) => NotAvailable("Export Excel");
            btnPrint.Click += (s, e) => NotAvailable("Print");

            Generate();
        }

        private static void NotAvailable(string what) =>
            Ui.Info($"{what} isn't available yet. Use Export CSV, which opens directly in Excel.");

        private void Generate()
        {
            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date;
            if (from > to) { Ui.Warn("The From date can't be after the To date."); return; }

            var args = new (string, object?)[] { ("@f", from), ("@t", to) };
            string sql;
            bool usesDates = true;

            switch (cboReport.SelectedIndex)
            {
                case 0: // Overdue loans
                    sql = @"SELECT e.asset_tag AS `Tag`, e.name AS `Equipment`, b.full_name AS `Borrower`,
                                   DATE_FORMAT(r.borrowed_at, '%b %d, %Y') AS `Borrowed`,
                                   DATE_FORMAT(r.due_at, '%b %d, %Y') AS `Due`,
                                   GREATEST(DATEDIFF(CURDATE(), DATE(r.due_at)), 0) AS `Days late`
                            FROM borrow_records r
                            JOIN equipment e ON e.id = r.equipment_id
                            JOIN borrowers b ON b.id = r.borrower_id
                            WHERE r.returned_at IS NULL AND r.due_at < NOW() AND DATE(r.due_at) BETWEEN @f AND @t
                            ORDER BY r.due_at";
                    break;
                case 1: // Currently borrowed
                    sql = @"SELECT e.asset_tag AS `Tag`, e.name AS `Equipment`, b.full_name AS `Borrower`,
                                   DATE_FORMAT(r.borrowed_at, '%b %d, %Y') AS `Borrowed`,
                                   DATE_FORMAT(r.due_at, '%b %d, %Y') AS `Due`
                            FROM borrow_records r
                            JOIN equipment e ON e.id = r.equipment_id
                            JOIN borrowers b ON b.id = r.borrower_id
                            WHERE r.returned_at IS NULL AND DATE(r.borrowed_at) BETWEEN @f AND @t
                            ORDER BY r.due_at";
                    break;
                case 2: // Maintenance due
                    sql = @"SELECT e.asset_tag AS `Tag`, e.name AS `Equipment`, m.log_type AS `Type`,
                                   DATE_FORMAT(m.service_date, '%b %d, %Y') AS `Last done`,
                                   DATE_FORMAT(m.next_due_date, '%b %d, %Y') AS `Next due`
                            FROM maintenance_logs m
                            JOIN equipment e ON e.id = m.equipment_id
                            WHERE m.id = (SELECT MAX(id) FROM maintenance_logs WHERE equipment_id = m.equipment_id)
                              AND m.next_due_date BETWEEN @f AND @t
                            ORDER BY m.next_due_date";
                    break;
                case 3: // Equipment by status
                    usesDates = false;
                    sql = "SELECT status AS `Status`, COUNT(*) AS `Total` FROM equipment GROUP BY status ORDER BY status";
                    break;
                case 4: // Borrow history
                    sql = @"SELECT e.asset_tag AS `Tag`, e.name AS `Equipment`, b.full_name AS `Borrower`,
                                   DATE_FORMAT(r.borrowed_at, '%b %d, %Y') AS `Borrowed`,
                                   DATE_FORMAT(r.due_at, '%b %d, %Y') AS `Due`,
                                   IFNULL(DATE_FORMAT(r.returned_at, '%b %d, %Y'), 'Not returned') AS `Returned`,
                                   IFNULL(r.return_condition, '') AS `Condition`
                            FROM borrow_records r
                            JOIN equipment e ON e.id = r.equipment_id
                            JOIN borrowers b ON b.id = r.borrower_id
                            WHERE DATE(r.borrowed_at) BETWEEN @f AND @t
                            ORDER BY r.borrowed_at DESC";
                    break;
                case 5: // Audit log
                    if (!Session.IsAdmin)
                    {
                        Ui.Warn("Only an Admin can view the audit log.", "Not allowed");
                        return;
                    }
                    sql = @"SELECT DATE_FORMAT(a.created_at, '%b %d, %Y %H:%i') AS `Time`, u.full_name AS `User`,
                                   a.action AS `Action`, a.entity AS `Entity`, IFNULL(a.details, '') AS `Details`
                            FROM audit_log a
                            JOIN users u ON u.id = a.user_id
                            WHERE DATE(a.created_at) BETWEEN @f AND @t
                            ORDER BY a.id DESC";
                    break;
                default:
                    return;
            }

            try
            {
                var table = Db.Query(sql, args);

                dgvReport.DataSource = null;
                dgvReport.Columns.Clear();
                dgvReport.AutoGenerateColumns = true;
                dgvReport.DataSource = table;
                Navigator.StyleGrid(dgvReport);

                string range = usesDates ? $"  |  {from:MMM dd, yyyy} to {to:MMM dd, yyyy}" : "";
                lblResultTitle.Text = cboReport.Text + range;
                lblResultCount.Text = table.Rows.Count == 1 ? "1 record" : $"{table.Rows.Count} records";
            }
            catch (Exception ex)
            {
                Ui.Error(Db.Friendly(ex));
            }
        }

        private void ExportCsv()
        {
            if (dgvReport.DataSource is not DataTable table || table.Columns.Count == 0)
            {
                Ui.Info("Generate a report first.");
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "CSV file (*.csv)|*.csv",
                FileName = $"report_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                var sb = new StringBuilder();
                sb.AppendLine(string.Join(",", table.Columns.Cast<DataColumn>().Select(c => Csv(c.ColumnName))));
                foreach (DataRow row in table.Rows)
                    sb.AppendLine(string.Join(",", row.ItemArray.Select(v => Csv(v?.ToString() ?? ""))));

                File.WriteAllText(dialog.FileName, sb.ToString(), new UTF8Encoding(true));
                Db.Audit("Export", "Report", null, cboReport.Text);
                Ui.Info("Report saved.");
            }
            catch (Exception ex)
            {
                Ui.Error(ex.Message);
            }
        }

        private static string Csv(string value) =>
            value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0 ? "\"" + value.Replace("\"", "\"\"") + "\"" : value;
    }
}

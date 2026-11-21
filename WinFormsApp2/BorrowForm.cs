using System.Data;

namespace WinFormsApp2
{
    public partial class BorrowForm : Form
    {
        private DataTable _openLoans = new();

        public BorrowForm()
        {
            InitializeComponent();
            Navigator.AttachMenu(this, btnNavDashboard, btnNavEquipment, btnNavBorrow,
                btnNavMaintenance, btnNavBorrowers, btnNavReports, btnLogout);

            dtpDue.Value = DateTime.Today.AddDays(3).AddHours(16);
            try { LoadAll(); }
            catch (Exception ex) { Ui.Error(Db.Friendly(ex)); }

            cboLoan.SelectedIndexChanged += (s, e) => ShowLoanInfo();
            btnIssue.Click += btnIssue_Click;
            btnReturn.Click += btnReturn_Click;
        }

        private void LoadAll()
        {
            Ui.Bind(cboBorrower, Db.Query(
                "SELECT id, CONCAT(id_number, '  -  ', full_name) AS name FROM borrowers ORDER BY full_name"));

            Ui.Bind(cboIssueEquipment, Db.Query(
                "SELECT id, CONCAT(asset_tag, '  -  ', name) AS name FROM equipment WHERE status = 'Available' ORDER BY asset_tag"));

            _openLoans = Db.Query(@"
                SELECT r.id, r.equipment_id, e.asset_tag, e.name AS equipment, b.full_name AS borrower,
                       r.borrowed_at, r.due_at
                FROM borrow_records r
                JOIN equipment e ON e.id = r.equipment_id
                JOIN borrowers b ON b.id = r.borrower_id
                WHERE r.returned_at IS NULL
                ORDER BY r.due_at");

            var loanChoices = new DataTable();
            loanChoices.Columns.Add("id", typeof(int));
            loanChoices.Columns.Add("name", typeof(string));
            dgvLoans.Rows.Clear();

            foreach (DataRow row in _openLoans.Rows)
            {
                loanChoices.Rows.Add(Convert.ToInt32(row["id"]), $"{row["asset_tag"]}  -  {row["equipment"]}");

                DateTime due = Convert.ToDateTime(row["due_at"]);
                bool late = due < DateTime.Now;
                int days = Math.Max((DateTime.Today - due.Date).Days, 0);
                string state = late ? (days == 1 ? "1 day late" : $"{days} days late") : "On loan";

                int index = dgvLoans.Rows.Add(row["equipment"], row["borrower"],
                    Convert.ToDateTime(row["borrowed_at"]).ToString("MMM dd"), due.ToString("MMM dd"), state);
                dgvLoans.Rows[index].Cells[colLoanState.Index].Style.ForeColor =
                    late ? Color.FromArgb(185, 28, 28) : Color.FromArgb(30, 64, 175);
            }

            Ui.Bind(cboLoan, loanChoices);
            Navigator.StyleGrid(dgvLoans);

            txtIssueRemarks.Clear();
            txtReturnRemarks.Clear();
            cboReturnCondition.SelectedIndex = 0;
            ShowLoanInfo();
        }

        private void ShowLoanInfo()
        {
            int id = Ui.SelectedId(cboLoan);
            var rows = id == 0 ? Array.Empty<DataRow>() : _openLoans.Select($"id = {id}");
            if (rows.Length == 0)
            {
                lblLoanInfo.ForeColor = Color.FromArgb(100, 116, 139);
                lblLoanInfo.Text = "No open loans.";
                return;
            }

            var loan = rows[0];
            DateTime due = Convert.ToDateTime(loan["due_at"]);
            bool late = due < DateTime.Now;
            int days = Math.Max((DateTime.Today - due.Date).Days, 0);
            lblLoanInfo.ForeColor = late ? Color.FromArgb(185, 28, 28) : Color.FromArgb(71, 85, 105);
            lblLoanInfo.Text = $"Borrowed by {loan["borrower"]}, due {due:MMM dd}\r\n" +
                               (late ? (days == 1 ? "1 day late" : $"{days} days late") : "Not yet due");
        }

        private void btnIssue_Click(object? sender, EventArgs e)
        {
            int borrowerId = Ui.SelectedId(cboBorrower);
            int equipmentId = Ui.SelectedId(cboIssueEquipment);
            if (borrowerId == 0) { Ui.Warn("Choose a borrower. Add borrowers on the Borrowers screen first."); return; }
            if (equipmentId == 0) { Ui.Warn("There is no available equipment to issue."); return; }
            if (dtpDue.Value <= DateTime.Now) { Ui.Warn("The due date must be in the future."); return; }

            try
            {
                string remarks = txtIssueRemarks.Text.Trim();
                Db.InTransaction(exec =>
                {
                    int changed = exec("UPDATE equipment SET status = 'Borrowed' WHERE id = @id AND status = 'Available'",
                        new (string, object?)[] { ("@id", equipmentId) });
                    if (changed == 0)
                        throw new InvalidOperationException("That equipment is no longer available.");

                    exec(@"INSERT INTO borrow_records (equipment_id, borrower_id, issued_by, due_at, remarks)
                           VALUES (@e, @b, @u, @d, @r)",
                        new (string, object?)[]
                        {
                            ("@e", equipmentId), ("@b", borrowerId), ("@u", Session.UserId),
                            ("@d", dtpDue.Value), ("@r", remarks.Length == 0 ? null : remarks)
                        });
                });

                Db.Audit("Issue", "Equipment", equipmentId, cboIssueEquipment.Text + " to " + cboBorrower.Text);
                LoadAll();
                Ui.Info("Equipment issued.");
            }
            catch (Exception ex)
            {
                Ui.Error(Db.Friendly(ex));
                try { LoadAll(); } catch { }
            }
        }

        private void btnReturn_Click(object? sender, EventArgs e)
        {
            int loanId = Ui.SelectedId(cboLoan);
            var rows = loanId == 0 ? Array.Empty<DataRow>() : _openLoans.Select($"id = {loanId}");
            if (rows.Length == 0) { Ui.Info("There is no open loan to return."); return; }

            int equipmentId = Convert.ToInt32(rows[0]["equipment_id"]);
            string condition = cboReturnCondition.Text;
            string newStatus = condition == "Damaged" ? "Damaged" : "Available";
            string newCondition = condition == "Damaged" ? "Poor" : condition;
            string remarks = txtReturnRemarks.Text.Trim();

            try
            {
                Db.InTransaction(exec =>
                {
                    int changed = exec(@"UPDATE borrow_records
                                         SET returned_at = NOW(), received_by = @u, return_condition = @c,
                                             remarks = CONCAT_WS(' | ', NULLIF(remarks, ''), NULLIF(@r, ''))
                                         WHERE id = @id AND returned_at IS NULL",
                        new (string, object?)[] { ("@u", Session.UserId), ("@c", condition), ("@r", remarks), ("@id", loanId) });
                    if (changed == 0)
                        throw new InvalidOperationException("That loan was already returned.");

                    exec("UPDATE equipment SET status = @s, item_condition = @k WHERE id = @e",
                        new (string, object?)[] { ("@s", newStatus), ("@k", newCondition), ("@e", equipmentId) });
                });

                Db.Audit("Return", "Equipment", equipmentId, cboLoan.Text + " (" + condition + ")");
                LoadAll();
                Ui.Info("Equipment marked as returned.");
            }
            catch (Exception ex)
            {
                Ui.Error(Db.Friendly(ex));
                try { LoadAll(); } catch { }
            }
        }
    }
}

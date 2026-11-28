using System.Data;

namespace WinFormsApp2
{
    public partial class BorrowersForm : Form
    {
        private int? _selectedId;
        private bool _loading;

        public BorrowersForm()
        {
            InitializeComponent();
            Navigator.AttachMenu(this, btnNavDashboard, btnNavEquipment, btnNavBorrow,
                btnNavMaintenance, btnNavBorrowers, btnNavReports, btnLogout);

            try { LoadGrid(); }
            catch (Exception ex) { Ui.Error(Db.Friendly(ex)); }

            txtSearch.TextChanged += (s, e) => SafeLoad();
            cboFilterType.SelectedIndexChanged += (s, e) => SafeLoad();
            cboFilterLoans.SelectedIndexChanged += (s, e) => SafeLoad();
            dgvBorrowers.SelectionChanged += dgvBorrowers_SelectionChanged;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += (s, e) => ClearForm();
            cboType.SelectedIndexChanged += (s, e) => ApplyIdHint();
            // The table selects its first row by itself when the window first appears; start with nothing selected.
            Shown += (s, e) => ResetSelection();
        }

        private void ResetSelection()
        {
            _loading = true;
            try
            {
                dgvBorrowers.CurrentCell = null;
                dgvBorrowers.ClearSelection();
            }
            finally
            {
                _loading = false;
            }
            ClearForm(clearGridSelection: false);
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
                string type = cboFilterType.SelectedIndex > 0 ? cboFilterType.Text : "";
                int loans = Math.Max(cboFilterLoans.SelectedIndex, 0);

                var table = Db.Query(@"
                    SELECT * FROM (
                        SELECT b.id, b.id_number, b.full_name, b.type,
                               IFNULL(b.department, '') AS department, IFNULL(b.contact, '') AS contact,
                               (SELECT COUNT(*) FROM borrow_records r
                                WHERE r.borrower_id = b.id AND r.returned_at IS NULL) AS open_loans
                        FROM borrowers b
                        WHERE (@s = '' OR b.id_number LIKE CONCAT('%', @s, '%') OR b.full_name LIKE CONCAT('%', @s, '%'))
                          AND (@t = '' OR b.type = @t)
                    ) x
                    WHERE (@l = 0 OR (@l = 1 AND open_loans > 0) OR (@l = 2 AND open_loans = 0))
                    ORDER BY full_name",
                    ("@s", search), ("@t", type), ("@l", loans));

                dgvBorrowers.Rows.Clear();
                foreach (DataRow row in table.Rows)
                {
                    long open = Convert.ToInt64(row["open_loans"]);
                    int index = dgvBorrowers.Rows.Add(row["id_number"], row["full_name"], row["type"],
                        row["department"], open > 0 ? $"{open} open" : "None");
                    var gridRow = dgvBorrowers.Rows[index];
                    gridRow.Tag = row;
                    gridRow.Cells[colBLoans.Index].Style.ForeColor =
                        open > 0 ? Color.FromArgb(30, 64, 175) : Color.FromArgb(100, 116, 139);
                }

                lblCount.Text = table.Rows.Count == 1 ? "1 borrower" : $"{table.Rows.Count} borrowers";
                Navigator.StyleGrid(dgvBorrowers);
                ClearForm(clearGridSelection: false);
            }
            finally
            {
                _loading = false;
            }
        }

        private void dgvBorrowers_SelectionChanged(object? sender, EventArgs e)
        {
            if (_loading || dgvBorrowers.SelectedRows.Count == 0) return;
            if (dgvBorrowers.SelectedRows[0].Tag is not DataRow row) return;

            _selectedId = Convert.ToInt32(row["id"]);
            txtIdNumber.Text = row["id_number"].ToString();
            txtFullName.Text = row["full_name"].ToString();
            Ui.SelectText(cboType, row["type"].ToString() ?? "");
            txtDepartment.Text = row["department"].ToString();
            txtContact.Text = row["contact"].ToString();
        }

        /// <summary>Shows the ID format for the chosen type, and fills in the prefix if the box is empty.</summary>
        private void ApplyIdHint()
        {
            string type = cboType.Text;
            string prefix = BorrowerIds.Prefix(type);
            txtIdNumber.PlaceholderText = BorrowerIds.Example(type);
            lblIdNumber.Text = type == "Student" ? "ID number (SD-school number)" : $"ID number ({prefix}number)";

            string typed = txtIdNumber.Text.Trim();
            if (typed.Length == 0 || BorrowerIds.AllPrefixes.Contains(typed, StringComparer.OrdinalIgnoreCase))
            {
                txtIdNumber.Text = prefix;
                txtIdNumber.SelectionStart = txtIdNumber.Text.Length;
            }
        }

        private bool ReadForm(out string idNumber, out string fullName)
        {
            idNumber = BorrowerIds.Normalize(txtIdNumber.Text);
            fullName = txtFullName.Text.Trim();
            if (idNumber.Length == 0 || BorrowerIds.AllPrefixes.Contains(idNumber))
            {
                Ui.Warn($"Enter the ID number, for example {BorrowerIds.Example(cboType.Text)}.");
                txtIdNumber.Focus();
                return false;
            }
            string? idProblem = BorrowerIds.Problem(cboType.Text, idNumber);
            if (idProblem != null) { Ui.Warn(idProblem, "ID number doesn't match the type"); txtIdNumber.Focus(); return false; }
            if (fullName.Length == 0) { Ui.Warn("Enter the full name."); txtFullName.Focus(); return false; }
            txtIdNumber.Text = idNumber;
            return true;
        }

        private object? Nullable(string text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ReadForm(out string idNumber, out string fullName)) return;
            try
            {
                long id = Db.Insert(@"INSERT INTO borrowers (id_number, full_name, type, department, contact)
                                      VALUES (@i, @n, @t, @d, @c)",
                    ("@i", idNumber), ("@n", fullName), ("@t", cboType.Text),
                    ("@d", Nullable(txtDepartment.Text)), ("@c", Nullable(txtContact.Text)));
                Db.Audit("Add", "Borrower", id, $"{idNumber} {fullName}");
                LoadGrid();
            }
            catch (Exception ex)
            {
                Ui.Error(Db.Friendly(ex));
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedId is null) { Ui.Info("Select a borrower in the list first."); return; }
            if (!ReadForm(out string idNumber, out string fullName)) return;
            try
            {
                Db.Execute(@"UPDATE borrowers SET id_number = @i, full_name = @n, type = @t, department = @d, contact = @c
                             WHERE id = @id",
                    ("@i", idNumber), ("@n", fullName), ("@t", cboType.Text),
                    ("@d", Nullable(txtDepartment.Text)), ("@c", Nullable(txtContact.Text)), ("@id", _selectedId));
                Db.Audit("Edit", "Borrower", _selectedId, $"{idNumber} {fullName}");
                LoadGrid();
            }
            catch (Exception ex)
            {
                Ui.Error(Db.Friendly(ex));
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!Session.IsAdmin) { Ui.Warn("Only an Admin can delete borrowers.", "Not allowed"); return; }
            if (_selectedId is null) { Ui.Info("Select a borrower in the list first."); return; }
            if (!Ui.Confirm($"Delete \"{txtFullName.Text}\"? This cannot be undone.")) return;
            try
            {
                Db.Execute("DELETE FROM borrowers WHERE id = @id", ("@id", _selectedId));
                Db.Audit("Delete", "Borrower", _selectedId, $"{txtIdNumber.Text} {txtFullName.Text}");
                LoadGrid();
            }
            catch (Exception ex)
            {
                Ui.Error(Db.Friendly(ex));
            }
        }

        private void ClearForm(bool clearGridSelection = true)
        {
            _selectedId = null;
            txtIdNumber.Clear();
            txtFullName.Clear();
            cboType.SelectedIndex = 0;
            ApplyIdHint();
            txtDepartment.Clear();
            txtContact.Clear();
            if (clearGridSelection) dgvBorrowers.ClearSelection();
        }
    }
}

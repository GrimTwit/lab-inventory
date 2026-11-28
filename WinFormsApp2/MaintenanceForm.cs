using System.Data;

namespace WinFormsApp2
{
    public partial class MaintenanceForm : Form
    {
        private bool _loading;

        public MaintenanceForm()
        {
            InitializeComponent();
            Navigator.AttachMenu(this, btnNavDashboard, btnNavEquipment, btnNavBorrow,
                btnNavMaintenance, btnNavBorrowers, btnNavReports, btnLogout);

            try
            {
                Ui.Bind(cboEquipment, Db.Query(
                    "SELECT id, CONCAT(asset_tag, '  -  ', name) AS name FROM equipment WHERE status NOT IN ('Disposed', 'Transferred') ORDER BY asset_tag"));
                ClearForm();
                LoadGrid();
            }
            catch (Exception ex)
            {
                Ui.Error(Db.Friendly(ex));
            }

            txtSearch.TextChanged += (s, e) => SafeLoad();
            cboFilterType.SelectedIndexChanged += (s, e) => SafeLoad();
            cboFilterState.SelectedIndexChanged += (s, e) => SafeLoad();
            btnSave.Click += btnSave_Click;
            btnClear.Click += (s, e) => ClearForm();
        }

        private void SafeLoad()
        {
            if (_loading) return;
            try { LoadGrid(); }
            catch (Exception ex) { Ui.Error(Db.Friendly(ex)); }
        }

        private static string StateOf(string equipmentStatus, object nextDue)
        {
            if (equipmentStatus == "Under Repair") return "In repair";
            if (nextDue is DBNull) return "OK";

            int days = (Convert.ToDateTime(nextDue).Date - DateTime.Today).Days;
            if (days < 0) return days == -1 ? "Overdue 1 day" : $"Overdue {-days} days";
            if (days == 0) return "Due today";
            if (days <= 14) return days == 1 ? "Due in 1 day" : $"Due in {days} days";
            return "OK";
        }

        private void LoadGrid()
        {
            _loading = true;
            try
            {
                string search = txtSearch.Text.Trim();
                string type = cboFilterType.SelectedIndex > 0 ? cboFilterType.Text : "";
                string stateFilter = cboFilterState.SelectedIndex > 0 ? cboFilterState.Text : "";

                var table = Db.Query(@"
                    SELECT e.asset_tag, e.name, e.status, m.log_type, m.service_date, m.next_due_date
                    FROM maintenance_logs m
                    JOIN equipment e ON e.id = m.equipment_id
                    WHERE m.id = (SELECT MAX(id) FROM maintenance_logs WHERE equipment_id = m.equipment_id)
                      AND (@s = '' OR e.name LIKE CONCAT('%', @s, '%') OR e.asset_tag LIKE CONCAT('%', @s, '%'))
                      AND (@t = '' OR m.log_type = @t)
                    ORDER BY m.next_due_date IS NULL, m.next_due_date",
                    ("@s", search), ("@t", type));

                dgvMaintenance.Rows.Clear();
                int shown = 0;
                foreach (DataRow row in table.Rows)
                {
                    string state = StateOf(row["status"].ToString() ?? "", row["next_due_date"]);
                    bool matches = stateFilter switch
                    {
                        "Overdue" => state.StartsWith("Overdue"),
                        "Due soon" => state.StartsWith("Due"),
                        "OK" => state == "OK",
                        "In repair" => state == "In repair",
                        _ => true
                    };
                    if (!matches) continue;

                    string next = row["next_due_date"] is DBNull ? "-" : Convert.ToDateTime(row["next_due_date"]).ToString("MMM dd, yyyy");
                    int index = dgvMaintenance.Rows.Add($"{row["asset_tag"]}  {row["name"]}", row["log_type"],
                        Convert.ToDateTime(row["service_date"]).ToString("MMM dd, yyyy"), next, state);
                    dgvMaintenance.Rows[index].Cells[colMState.Index].Style.ForeColor =
                        state.StartsWith("Overdue") ? Color.FromArgb(185, 28, 28) :
                        state == "OK" ? Color.FromArgb(21, 128, 61) : Color.FromArgb(180, 83, 9);
                    shown++;
                }

                lblCount.Text = shown == 1 ? "1 record" : $"{shown} records";
                Navigator.StyleGrid(dgvMaintenance);
            }
            finally
            {
                _loading = false;
            }
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            int equipmentId = Ui.SelectedId(cboEquipment);
            if (equipmentId == 0) { Ui.Warn("Choose the equipment."); return; }

            DateTime serviceDate = dtpService.Value.Date;
            DateTime nextDue = dtpNext.Value.Date;
            if (nextDue < serviceDate) { Ui.Warn("The next due date can't be before the service date."); return; }

            decimal? cost = null;
            if (txtCost.Text.Trim().Length > 0)
            {
                if (!decimal.TryParse(txtCost.Text.Trim(), out decimal parsed) || parsed < 0)
                {
                    Ui.Warn("Enter the cost as a number, for example 1500.00.");
                    txtCost.Focus();
                    return;
                }
                cost = parsed;
            }

            try
            {
                long id = Db.Insert(@"INSERT INTO maintenance_logs
                        (equipment_id, log_type, service_date, next_due_date, performed_by, cost, notes, logged_by)
                        VALUES (@e, @t, @sd, @nd, @by, @c, @n, @u)",
                    ("@e", equipmentId), ("@t", cboType.Text), ("@sd", serviceDate), ("@nd", nextDue),
                    ("@by", Blank(txtBy.Text)), ("@c", cost), ("@n", Blank(txtNotes.Text)), ("@u", Session.UserId));
                Db.Audit("Add", "Maintenance", id, $"{cboType.Text}: {cboEquipment.Text}");
                ClearForm();
                LoadGrid();
            }
            catch (Exception ex)
            {
                Ui.Error(Db.Friendly(ex));
            }
        }

        private static object? Blank(string text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();

        private void ClearForm()
        {
            if (cboEquipment.Items.Count > 0) cboEquipment.SelectedIndex = 0;
            cboType.SelectedIndex = 0;
            dtpService.Value = DateTime.Today;
            dtpNext.Value = DateTime.Today.AddMonths(6);
            txtBy.Clear();
            txtCost.Clear();
            txtNotes.Clear();
        }
    }
}

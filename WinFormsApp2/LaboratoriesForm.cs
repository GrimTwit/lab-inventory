using System.Data;

namespace WinFormsApp2
{
    /// <summary>Set up the laboratories (add, rename, delete) and manage the basic units in each one.</summary>
    public partial class LaboratoriesForm : Form
    {
        private DataRow? _lab;      // selected laboratory
        private DataRow? _unit;     // selected unit
        private bool _loading;

        public LaboratoriesForm()
        {
            InitializeComponent();
            Navigator.AttachMenu(this, btnNavDashboard, btnNavEquipment, btnNavBorrow,
                btnNavMaintenance, btnNavBorrowers, btnNavReports, btnLogout);

            Shown += (s, e) =>
            {
                _loading = true;
                try
                {
                    dgvLabs.CurrentCell = null; dgvLabs.ClearSelection();
                    dgvUnits.CurrentCell = null; dgvUnits.ClearSelection();
                }
                finally { _loading = false; }
                ShowLab();
            };

            cboUnitType.SelectedIndex = 0;
            SafeLoadLabs();

            dgvLabs.SelectionChanged += (s, e) => ShowLab();
            dgvUnits.SelectionChanged += (s, e) => ShowUnit();
            cboUnitType.SelectedIndexChanged += (s, e) => SafeLoadUnits();
            txtSearchLabs.TextChanged += (s, e) => SafeLoadLabs(_lab != null ? LabId : null);
            txtSearchUnits.TextChanged += (s, e) => SafeLoadUnits();
            btnLabAdd.Click += btnLabAdd_Click;
            btnLabUpdate.Click += btnLabUpdate_Click;
            btnLabDelete.Click += btnLabDelete_Click;
            btnLabClear.Click += (s, e) => ClearLabSelection();
            btnAddUnits.Click += btnAddUnits_Click;
            btnMoveUnits.Click += btnMoveUnits_Click;
            btnTransferOut.Click += btnTransferOut_Click;
            btnTransfers.Click += (s, e) => TransfersWindow.Show();
            btnHistory.Click += btnHistory_Click;
            btnUnitUpdate.Click += btnUnitUpdate_Click;
            btnUnitDelete.Click += btnUnitDelete_Click;
        }

        /// <summary>True when every word typed in the search box appears in at least one of the values.</summary>
        private static bool Matches(string search, params object?[] values)
        {
            var text = string.Join(" ", values.Select(v => Convert.ToString(v) ?? ""));
            return search.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .All(word => text.Contains(word, StringComparison.OrdinalIgnoreCase));
        }

        private int LabId => Convert.ToInt32(_lab!["id"]);
        private string LabName => _lab!["name"].ToString() ?? "";

        // ---------- laboratories ----------
        private void SafeLoadLabs(int? selectId = null)
        {
            try { LoadLabs(selectId); }
            catch (Exception ex) { Ui.Error(Db.Friendly(ex)); }
        }

        private void LoadLabs(int? selectId)
        {
            _loading = true;
            try
            {
                var table = LaboratoryStore.List();
                dgvLabs.Rows.Clear();
                string search = txtSearchLabs.Text.Trim();
                foreach (DataRow r in table.Rows)
                {
                    if (search.Length > 0 && !Matches(search, r["name"], r["tag_prefix"], r["description"])) continue;
                    int i = dgvLabs.Rows.Add(r["name"], r["desktops"], r["monitors"], r["keyboards"], r["mice"]);
                    dgvLabs.Rows[i].Tag = r;
                }
                Navigator.StyleGrid(dgvLabs);
                if (selectId != null)
                    foreach (DataGridViewRow row in dgvLabs.Rows)
                        if (Convert.ToInt32(((DataRow)row.Tag!)["id"]) == selectId)
                        {
                            row.Selected = true;
                            dgvLabs.CurrentCell = row.Cells[0];
                        }
            }
            finally { _loading = false; }
            ShowLab();
        }

        private void ShowLab()
        {
            if (_loading) return;
            _lab = dgvLabs.SelectedRows.Count > 0 ? dgvLabs.SelectedRows[0].Tag as DataRow : null;
            bool has = _lab != null;

            txtPrefix.Enabled = !has;                 // the prefix is fixed once the laboratory exists
            btnLabAdd.Enabled = !has;
            btnLabUpdate.Enabled = btnLabDelete.Enabled = btnAddUnits.Enabled = cboUnitType.Enabled = has;

            if (has)
            {
                lblLabTitle.Text = "Laboratory details";
                txtName.Text = LabName;
                txtPrefix.Text = _lab!["tag_prefix"].ToString();
                txtDesc.Text = _lab["description"].ToString();
                lblUnitsTitle.Text = $"Units in {LabName}";
            }
            else
            {
                lblLabTitle.Text = "New laboratory";
                txtName.Clear(); txtPrefix.Clear(); txtDesc.Clear();
                lblUnitsTitle.Text = "Units in this laboratory";
            }
            SafeLoadUnits();
        }

        private void ClearLabSelection()
        {
            _loading = true;
            try { dgvLabs.CurrentCell = null; dgvLabs.ClearSelection(); }
            finally { _loading = false; }
            ShowLab();
            txtName.Focus();
        }

        private bool ValidateLab(bool isNew)
        {
            string? problem = LaboratoryStore.NameProblem(txtName.Text.Trim());
            if (problem == null && isNew) problem = LaboratoryStore.PrefixProblem(txtPrefix.Text);
            if (problem != null) { Ui.Warn(problem); return false; }
            return true;
        }

        private void btnLabAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateLab(true)) return;
            try
            {
                string name = txtName.Text.Trim();
                int id = LaboratoryStore.Add(name, txtPrefix.Text, txtDesc.Text);
                Db.Audit("Add", "Laboratory", id, name);
                LoadLabs(id);
            }
            catch (MySqlConnector.MySqlException ex) when (ex.ErrorCode == MySqlConnector.MySqlErrorCode.DuplicateKeyEntry)
            {
                Ui.Warn("A laboratory with that name or tag prefix already exists.");
            }
            catch (Exception ex) { Ui.Error(Db.Friendly(ex)); }
        }

        private void btnLabUpdate_Click(object? sender, EventArgs e)
        {
            if (_lab == null || !ValidateLab(false)) return;
            try
            {
                int id = LabId;
                string name = txtName.Text.Trim();
                LaboratoryStore.Update(id, name, txtDesc.Text);
                Db.Audit("Edit", "Laboratory", id, name);
                LoadLabs(id);
            }
            catch (MySqlConnector.MySqlException ex) when (ex.ErrorCode == MySqlConnector.MySqlErrorCode.DuplicateKeyEntry)
            {
                Ui.Warn("A laboratory with that name already exists.");
            }
            catch (Exception ex) { Ui.Error(Db.Friendly(ex)); }
        }

        private void btnLabDelete_Click(object? sender, EventArgs e)
        {
            if (_lab == null) return;
            if (!Session.IsAdmin) { Ui.Warn("Only an Admin can delete a laboratory.", "Not allowed"); return; }
            if (!Ui.Confirm($"Delete {LabName}? This can't be undone.")) return;
            try
            {
                int id = LabId; string name = LabName;
                string? reason = LaboratoryStore.Delete(id);
                if (reason != null) { Ui.Warn(reason, "Not deleted"); return; }
                Db.Audit("Delete", "Laboratory", id, name);
                LoadLabs(null);
            }
            catch (Exception ex) { Ui.Error(Db.Friendly(ex)); }
        }

        // ---------- units ----------
        private void SafeLoadUnits()
        {
            try { LoadUnits(); }
            catch (Exception ex) { Ui.Error(Db.Friendly(ex)); }
        }

        private void LoadUnits()
        {
            bool wasLoading = _loading;
            _loading = true;
            try
            {
                dgvUnits.Rows.Clear();
                if (_lab != null)
                {
                    string type = cboUnitType.SelectedIndex > 0 ? cboUnitType.Text : "";
                    string search = txtSearchUnits.Text.Trim();
                    foreach (DataRow r in LaboratoryStore.Units(LabId, type).Rows)
                    {
                        if (search.Length > 0 && !Matches(search, r["asset_tag"], r["type"], r["status"], r["item_condition"])) continue;
                        int i = dgvUnits.Rows.Add(r["asset_tag"], r["type"], r["status"], r["item_condition"]);
                        dgvUnits.Rows[i].Tag = r;
                    }
                }
                Navigator.StyleGrid(dgvUnits);
            }
            finally { _loading = wasLoading; }
            ShowUnit();
        }

        private void ShowUnit()
        {
            if (_loading) return;
            int selected = dgvUnits.SelectedRows.Count;
            btnMoveUnits.Enabled = btnTransferOut.Enabled = _lab != null;
            btnHistory.Enabled = _lab != null;
            _unit = selected == 1 ? dgvUnits.SelectedRows[0].Tag as DataRow : null;
            bool has = _unit != null;
            cboUnitStatus.Enabled = cboUnitCondition.Enabled = btnUnitUpdate.Enabled = btnUnitDelete.Enabled = has;

            if (selected > 1) { lblUnitInfo.Text = $"{selected} units selected. Use Move... to move them together."; return; }
            if (!has && _lab != null) { lblUnitInfo.Text = "Pick a unit, or click Move... with none picked to move several by tag."; return; }
            if (!has) { lblUnitInfo.Text = "Pick a unit from the list."; return; }
            lblUnitInfo.Text = $"{_unit!["asset_tag"]} ({_unit["type"]})";
            Ui.SelectText(cboUnitStatus, _unit["status"].ToString() ?? "");
            Ui.SelectText(cboUnitCondition, _unit["item_condition"].ToString() ?? "");
        }

        private void btnAddUnits_Click(object? sender, EventArgs e)
        {
            if (_lab == null) return;
            var choice = Dialogs.AddUnits(LabName, cboUnitType.SelectedIndex > 0 ? cboUnitType.Text : null);
            if (choice == null) return;
            try
            {
                int id = LabId;
                var (first, last) = LaboratoryStore.AddUnits(id, choice.Value.Type, choice.Value.Count);
                Db.Audit("Add", "Laboratory units", id, $"{LabName}: {choice.Value.Count} {choice.Value.Type} ({first} to {last})");
                LoadLabs(id);
                Ui.Info(choice.Value.Count == 1 ? $"Added {first}." : $"Added {choice.Value.Count} units: {first} to {last}.");
            }
            catch (Exception ex) { Ui.Error(Db.Friendly(ex)); }
        }

        private void btnMoveUnits_Click(object? sender, EventArgs e)
        {
            if (_lab == null) return;
            try
            {
                int labId = LabId;
                int locationId = Convert.ToInt32(_lab["location_id"]);
                List<int> ids;
                string what;
                (int LocationId, string Reason)? choice;

                if (dgvUnits.SelectedRows.Count > 0)
                {
                    // move the exact units that are highlighted in the list
                    var rows = dgvUnits.SelectedRows.Cast<DataGridViewRow>().Select(r => (DataRow)r.Tag!).ToList();
                    ids = rows.Select(r => Convert.ToInt32(r["id"])).ToList();
                    what = rows.Count == 1 ? rows[0]["asset_tag"].ToString()! : $"{rows.Count} units";
                    choice = Dialogs.MoveUnits($"Moving {what} out of {LabName}.", LaboratoryStore.Locations(), locationId);
                }
                else
                {
                    // nothing highlighted: tick units by tag, or by type with quantities (for example 2 monitors, 1 mouse)
                    var movable = LaboratoryStore.MovableUnits(labId);
                    if (movable.Rows.Count == 0) { Ui.Info("There are no units in this laboratory that can be moved."); return; }
                    var byType = Dialogs.MoveByType(LabName, LaboratoryStore.Locations(), locationId, movable);
                    if (byType == null) return;

                    ids = byType.Value.Units.Select(u => u.Id).ToList();
                    var tags = byType.Value.Units.Select(u => u.Tag).ToList();
                    what = tags.Count <= 6 ? string.Join(", ", tags) : $"{string.Join(", ", tags.Take(6))} and {tags.Count - 6} more";
                    choice = (byType.Value.LocationId, byType.Value.Reason);
                }                if (choice == null) return;

                string? problem = LaboratoryStore.MoveUnits(ids, choice.Value.LocationId, choice.Value.Reason);
                if (problem != null) { Ui.Warn(problem, "Not moved"); return; }

                string dest = Convert.ToString(Db.Scalar("SELECT name FROM locations WHERE id = @id", ("@id", choice.Value.LocationId))) ?? "";
                Db.Audit("Move", "Equipment", ids.Count == 1 ? ids[0] : null,
                    $"{what}: {LabName} to {dest}{(choice.Value.Reason.Length > 0 ? " (" + choice.Value.Reason + ")" : "")}");
                LoadLabs(labId);
                Ui.Info($"Moved {what} to {dest}.");
            }
            catch (Exception ex) { Ui.Error(Db.Friendly(ex)); }
        }

        private void btnTransferOut_Click(object? sender, EventArgs e)
        {
            if (_lab == null) return;
            if (!Session.IsAdmin) { Ui.Warn("Only an Admin can transfer equipment to another institute.", "Not allowed"); return; }
            try
            {
                int labId = LabId;
                var movable = LaboratoryStore.MovableUnits(labId);
                if (movable.Rows.Count == 0) { Ui.Info("There are no units in this laboratory that can be transferred."); return; }

                // units highlighted in the list start out ticked
                var preticked = dgvUnits.SelectedRows.Cast<DataGridViewRow>().Select(r => Convert.ToInt32(((DataRow)r.Tag!)["id"])).ToHashSet();
                var request = Dialogs.TransferOut(LabName, movable, preticked);
                if (request == null) return;

                string? problem = TransferStore.TransferOut(request.Units.Select(u => u.Id).ToList(), request.Institute, request.Date,
                    request.Reference, request.Reason, request.DocumentPath, out int transferId);
                if (problem != null) { Ui.Warn(problem, "Not transferred"); return; }

                var tags = request.Units.Select(u => u.Tag).ToList();
                string named = tags.Count <= 6 ? string.Join(", ", tags) : $"{string.Join(", ", tags.Take(6))} and {tags.Count - 6} more";
                Db.Audit("Transfer out", "Transfer", transferId,
                    $"{named} to {request.Institute}{(request.Reference.Length > 0 ? " (ref " + request.Reference + ")" : "")}{(request.DocumentPath == null ? ", no document" : "")}");
                LoadLabs(labId);
                Ui.Info($"Transferred {named} to {request.Institute}." +
                        (request.DocumentPath == null ? "\r\n\r\nNo supporting document was attached." : "\r\n\r\nThe supporting document was saved with the transfer."));
            }
            catch (Exception ex) { Ui.Error(Db.Friendly(ex)); }
        }

        private void btnHistory_Click(object? sender, EventArgs e)
        {
            if (_lab == null) return;
            try
            {
                if (_unit != null)
                    Dialogs.MoveHistory($"Moves of {_unit["asset_tag"]}", LaboratoryStore.MoveHistory(Convert.ToInt32(_unit["id"]), null));
                else
                    Dialogs.MoveHistory($"Moves in and out of {LabName}", LaboratoryStore.MoveHistory(null, Convert.ToInt32(_lab["location_id"])));
            }
            catch (Exception ex) { Ui.Error(Db.Friendly(ex)); }
        }

        private void btnUnitUpdate_Click(object? sender, EventArgs e)
        {
            if (_unit == null || _lab == null) return;
            try
            {
                int unitId = Convert.ToInt32(_unit["id"]), labId = LabId;
                LaboratoryStore.UpdateUnit(unitId, cboUnitStatus.Text, cboUnitCondition.Text);
                Db.Audit("Edit", "Equipment", unitId, $"{_unit["asset_tag"]}: {cboUnitStatus.Text}, {cboUnitCondition.Text}");
                LoadLabs(labId);
            }
            catch (Exception ex) { Ui.Error(Db.Friendly(ex)); }
        }

        private void btnUnitDelete_Click(object? sender, EventArgs e)
        {
            if (_unit == null || _lab == null) return;
            if (!Session.IsAdmin) { Ui.Warn("Only an Admin can remove a unit.", "Not allowed"); return; }
            string tag = _unit["asset_tag"].ToString() ?? "";
            if (!Ui.Confirm($"Remove {tag}? This can't be undone.")) return;
            try
            {
                int unitId = Convert.ToInt32(_unit["id"]), labId = LabId;
                string? reason = LaboratoryStore.DeleteUnit(unitId);
                if (reason != null) { Ui.Warn(reason, "Not removed"); return; }
                Db.Audit("Delete", "Equipment", unitId, tag);
                LoadLabs(labId);
            }
            catch (Exception ex) { Ui.Error(Db.Friendly(ex)); }
        }
    }
}

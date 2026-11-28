using System.Data;

namespace WinFormsApp2
{
    public partial class EquipmentForm : Form
    {
        private int? _selectedId;
        private bool _loading;

        public EquipmentForm()
        {
            InitializeComponent();
            Navigator.AttachMenu(this, btnNavDashboard, btnNavEquipment, btnNavBorrow,
                btnNavMaintenance, btnNavBorrowers, btnNavReports, btnLogout);

            try
            {
                LoadLookups();
                LoadGrid();
            }
            catch (Exception ex)
            {
                Ui.Error(Db.Friendly(ex));
            }

            txtSearch.TextChanged += (s, e) => SafeLoad();
            cboCategory.SelectedIndexChanged += (s, e) => SafeLoad();
            cboStatus.SelectedIndexChanged += (s, e) => SafeLoad();
            dgvEquipment.SelectionChanged += dgvEquipment_SelectionChanged;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += (s, e) => ClearForm();
            // The table selects its first row by itself when the window first appears; start with nothing selected.
            Shown += (s, e) => ResetSelection();
            btnLists.Click += (s, e) => ManageLists();
            btnImport.Click += (s, e) => ImportCsv();
            btnTemplate.Click += (s, e) => SaveTemplate();
        }

        // ---------- categories and locations ----------
        private void ManageLists()
        {
            try
            {
                Dialogs.ManageLists();
                // Names may have changed, so refresh the drop-downs and the table.
                LoadLookups();
                LoadGrid();
            }
            catch (Exception ex)
            {
                Ui.Error(Db.Friendly(ex));
            }
        }

        // ---------- CSV import ----------
        private void SaveTemplate()
        {
            using var dialog = new SaveFileDialog
            {
                Title = "Save the equipment template",
                Filter = "Excel template (*.xlsx)|*.xlsx|CSV template (*.csv)|*.csv",
                FileName = "equipment_template.xlsx"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                if (dialog.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                {
                    File.WriteAllText(dialog.FileName, EquipmentImporter.TemplateText, new System.Text.UTF8Encoding(true));
                    Ui.Info("CSV template saved. Replace the two example rows with your equipment.\r\n\r\n" +
                            "Write purchase_date as yyyy-MM-dd (for example 2024-06-15). The Excel template (.xlsx) " +
                            "is easier, because Excel itself only accepts real dates there.");
                }
                else
                {
                    // The category and location drop-downs list what is already in the system.
                    var categories = Db.Query("SELECT name FROM categories ORDER BY name").Rows.Cast<DataRow>().Select(r => r[0].ToString()!);
                    var locations = Db.Query("SELECT name FROM locations ORDER BY name").Rows.Cast<DataRow>().Select(r => r[0].ToString()!);
                    EquipmentTemplate.Save(dialog.FileName, categories, locations);
                    Ui.Info("Excel template saved.\r\n\r\n" +
                            "Fill in the \"Equipment\" sheet (see \"How to use\" for the rules), save it, and use Import file " +
                            "to import the .xlsx directly. Excel only accepts real dates in the purchase_date column.");
                }
            }
            catch (IOException ex)
            {
                Ui.Error(ex.Message + "\r\n\r\nIf the file is open in Excel, close it and try again.", "Can't save the template");
            }
            catch (Exception ex)
            {
                Ui.Error(Db.Friendly(ex));
            }
        }

        private void ImportCsv()
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Choose the equipment file (Excel or CSV)",
                Filter = "Excel or CSV (*.xlsx;*.csv)|*.xlsx;*.csv|Excel workbook (*.xlsx)|*.xlsx|CSV file (*.csv)|*.csv|All files (*.*)|*.*"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            EquipmentImportPlan plan;
            try
            {
                Cursor = Cursors.WaitCursor;
                plan = EquipmentImporter.Parse(dialog.FileName);
            }
            catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
            {
                Ui.Error(ex.Message, "Can't read that file");
                return;
            }
            catch (Exception ex)
            {
                Ui.Error(Db.Friendly(ex));
                return;
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            if (plan.TotalDataRows == 0)
            {
                Ui.Info("The file has a header row but no equipment rows.");
                return;
            }

            var summary = new System.Text.StringBuilder();
            summary.AppendLine($"File: {plan.FileName}");
            summary.AppendLine($"{plan.Rows.Count:N0} of {plan.TotalDataRows:N0} rows are ready to import.");
            if (plan.Problems.Count > 0)
                summary.AppendLine((plan.Problems.Count == 1 ? "1 row will be skipped" : $"{plan.Problems.Count:N0} rows will be skipped") +
                                   " (listed below). Fix them in the file and import again.");
            if (plan.NewCategories.Count > 0) summary.AppendLine("New categories: " + string.Join(", ", plan.NewCategories));
            if (plan.NewLocations.Count > 0) summary.AppendLine("New locations: " + string.Join(", ", plan.NewLocations));
            foreach (string note in plan.FileNotes) summary.AppendLine("Note: " + note);

            const int maxShown = 200;
            var details = new System.Text.StringBuilder();
            if (plan.Problems.Count > 0)
            {
                // First say what kind of mistakes were found and how to fix each kind, then list the rows.
                details.AppendLine("WHAT TO FIX");
                var groups = plan.Problems.SelectMany(p => p.Fields).GroupBy(f => f).OrderByDescending(g => g.Count());
                foreach (var group in groups)
                    details.AppendLine($"- {EquipmentImporter.FieldLabel(group.Key)} ({group.Count():N0} row{(group.Count() == 1 ? "" : "s")}): {EquipmentImporter.FixTip(group.Key)}");
                details.AppendLine();
                details.AppendLine("ROWS THAT WILL BE SKIPPED");
                foreach (var problem in plan.Problems.Take(maxShown))
                    details.AppendLine($"Line {problem.Line}: {problem.Message}");
                if (plan.Problems.Count > maxShown)
                    details.AppendLine($"...and {plan.Problems.Count - maxShown:N0} more.");
            }

            if (!Dialogs.ConfirmImport(summary.ToString(), details.ToString(), plan.Rows.Count)) return;

            try
            {
                Cursor = Cursors.WaitCursor;
                int saved = EquipmentImporter.Execute(plan);
                LoadLookups();
                LoadGrid();
                Ui.Info($"Imported {saved:N0} item{(saved == 1 ? "" : "s")}." +
                        (plan.Problems.Count > 0 ? (plan.Problems.Count == 1 ? " 1 row was skipped." : $" {plan.Problems.Count:N0} rows were skipped.") : ""));
            }
            catch (Exception ex)
            {
                Ui.Error(Db.Friendly(ex) + "\r\n\r\nNothing was imported.");
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void ResetSelection()
        {
            _loading = true;
            try
            {
                dgvEquipment.CurrentCell = null;
                dgvEquipment.ClearSelection();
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

        private void LoadLookups()
        {
            var categories = Db.Query("SELECT id, name FROM categories ORDER BY name");
            Ui.Bind(cboCategory, Ui.WithAll(categories, "All categories"));
            Ui.Bind(cboItemCategory, categories);

            var locations = Db.Query("SELECT id, name FROM locations ORDER BY name");
            Ui.Bind(cboItemLocation, locations);
        }

        private void LoadGrid()
        {
            _loading = true;
            try
            {
                string search = txtSearch.Text.Trim();
                int category = Ui.SelectedId(cboCategory);
                string status = cboStatus.SelectedIndex > 0 ? cboStatus.Text : "";

                var table = Db.Query(@"
                    SELECT e.id, e.asset_tag, e.name, e.category_id, e.location_id, e.status, e.item_condition,
                           c.name AS category, IFNULL(l.name, '') AS location
                    FROM equipment e
                    JOIN categories c ON c.id = e.category_id
                    LEFT JOIN locations l ON l.id = e.location_id
                    WHERE (@s = '' OR e.asset_tag LIKE CONCAT('%', @s, '%')
                                   OR e.name LIKE CONCAT('%', @s, '%')
                                   OR IFNULL(e.serial_no, '') LIKE CONCAT('%', @s, '%'))
                      AND (@c = 0 OR e.category_id = @c)
                      AND (@st = '' OR e.status = @st)
                    ORDER BY e.asset_tag",
                    ("@s", search), ("@c", category), ("@st", status));

                dgvEquipment.Rows.Clear();
                foreach (DataRow row in table.Rows)
                {
                    int index = dgvEquipment.Rows.Add(row["asset_tag"], row["name"], row["category"], row["location"], row["status"]);
                    var gridRow = dgvEquipment.Rows[index];
                    gridRow.Tag = row;
                    gridRow.Cells[colStatus.Index].Style.ForeColor = row["status"].ToString() switch
                    {
                        "Available" => Color.FromArgb(21, 128, 61),
                        "Borrowed" => Color.FromArgb(30, 64, 175),
                        "Under Repair" => Color.FromArgb(180, 83, 9),
                        "Damaged" => Color.FromArgb(185, 28, 28),
                        _ => Color.FromArgb(71, 85, 105)
                    };
                }

                lblCount.Text = table.Rows.Count == 1 ? "1 item" : $"{table.Rows.Count} items";
                Navigator.StyleGrid(dgvEquipment);
                ClearForm(clearGridSelection: false);
            }
            finally
            {
                _loading = false;
            }
        }

        private string _selectedStatus = "";
        private const string TransferredNote =
            "This item was transferred to another institute, so its record is locked. Receive it back from Laboratories > Transfers first.";

        private void dgvEquipment_SelectionChanged(object? sender, EventArgs e)
        {
            if (_loading || dgvEquipment.SelectedRows.Count == 0) return;
            if (dgvEquipment.SelectedRows[0].Tag is not DataRow row) return;

            _selectedId = Convert.ToInt32(row["id"]);
            _selectedStatus = row["status"].ToString() ?? "";
            txtTag.Text = row["asset_tag"].ToString();
            txtName.Text = row["name"].ToString();
            cboItemCategory.SelectedValue = Convert.ToInt32(row["category_id"]);
            if (row["location_id"] is DBNull) cboItemLocation.SelectedIndex = -1;
            else cboItemLocation.SelectedValue = Convert.ToInt32(row["location_id"]);
            Ui.SelectText(cboItemStatus, row["status"].ToString() ?? "");
            Ui.SelectText(cboItemCondition, row["item_condition"].ToString() ?? "");
        }

        private bool ReadForm(out string tag, out string name)
        {
            tag = txtTag.Text.Trim();
            name = txtName.Text.Trim();
            if (tag.Length == 0) { Ui.Warn("Enter the asset tag."); txtTag.Focus(); return false; }
            if (name.Length == 0) { Ui.Warn("Enter the equipment name."); txtName.Focus(); return false; }
            if (Ui.SelectedId(cboItemCategory) == 0) { Ui.Warn("Choose a category."); return false; }
            return true;
        }

        private object? LocationId()
        {
            int id = Ui.SelectedId(cboItemLocation);
            return id == 0 ? null : id;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ReadForm(out string tag, out string name)) return;
            try
            {
                long id = Db.Insert(@"INSERT INTO equipment (asset_tag, name, category_id, location_id, status, item_condition)
                                      VALUES (@t, @n, @c, @l, @s, @k)",
                    ("@t", tag), ("@n", name), ("@c", Ui.SelectedId(cboItemCategory)), ("@l", LocationId()),
                    ("@s", cboItemStatus.Text), ("@k", cboItemCondition.Text));
                Db.Audit("Add", "Equipment", id, $"{tag} {name}");
                LoadGrid();
            }
            catch (Exception ex)
            {
                Ui.Error(Db.Friendly(ex));
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedId is null) { Ui.Info("Select an item in the list first."); return; }
            if (_selectedStatus == "Transferred") { Ui.Warn(TransferredNote, "Transferred"); return; }
            if (!ReadForm(out string tag, out string name)) return;
            try
            {
                Db.Execute(@"UPDATE equipment SET asset_tag = @t, name = @n, category_id = @c, location_id = @l,
                                    status = @s, item_condition = @k WHERE id = @id",
                    ("@t", tag), ("@n", name), ("@c", Ui.SelectedId(cboItemCategory)), ("@l", LocationId()),
                    ("@s", cboItemStatus.Text), ("@k", cboItemCondition.Text), ("@id", _selectedId));
                Db.Audit("Edit", "Equipment", _selectedId, $"{tag} {name}");
                LoadGrid();
            }
            catch (Exception ex)
            {
                Ui.Error(Db.Friendly(ex));
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!Session.IsAdmin) { Ui.Warn("Only an Admin can delete equipment.", "Not allowed"); return; }
            if (_selectedId is null) { Ui.Info("Select an item in the list first."); return; }
            if (_selectedStatus == "Transferred") { Ui.Warn(TransferredNote, "Transferred"); return; }
            if (!Ui.Confirm($"Delete \"{txtName.Text}\"? This cannot be undone.")) return;
            try
            {
                Db.Execute("DELETE FROM equipment WHERE id = @id", ("@id", _selectedId));
                Db.Audit("Delete", "Equipment", _selectedId, $"{txtTag.Text} {txtName.Text}");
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
            _selectedStatus = "";
            txtTag.Clear();
            txtName.Clear();
            if (cboItemCategory.Items.Count > 0) cboItemCategory.SelectedIndex = 0;
            if (cboItemLocation.Items.Count > 0) cboItemLocation.SelectedIndex = 0;
            cboItemStatus.SelectedIndex = 0;
            cboItemCondition.SelectedIndex = 0;
            if (clearGridSelection) dgvEquipment.ClearSelection();
        }
    }
}

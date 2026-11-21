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

        private void dgvEquipment_SelectionChanged(object? sender, EventArgs e)
        {
            if (_loading || dgvEquipment.SelectedRows.Count == 0) return;
            if (dgvEquipment.SelectedRows[0].Tag is not DataRow row) return;

            _selectedId = Convert.ToInt32(row["id"]);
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

using System.Data;
using System.Diagnostics;
using Guna.UI2.WinForms;

namespace WinFormsApp2
{
    /// <summary>Window listing every transfer to another institute: open its document, or receive units back.</summary>
    internal static class TransfersWindow
    {
        private static readonly Color Green = Color.FromArgb(21, 128, 61);
        private static readonly Color Muted = Color.FromArgb(71, 85, 105);

        private static Guna2DataGridView MakeGrid(int x, int y, int w, int h, bool multi, params (string Title, float Weight)[] columns)
        {
            var grid = new Guna2DataGridView
            {
                Left = x, Top = y, Width = w, Height = h, ReadOnly = true, AllowUserToAddRows = false, MultiSelect = multi,
                RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ColumnHeadersHeight = 34,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            };
            grid.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(22, 101, 52);
            grid.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            grid.ThemeStyle.HeaderStyle.Height = 34;
            grid.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 10F);
            grid.ThemeStyle.RowsStyle.Height = 32;
            grid.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(220, 252, 231);
            grid.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(20, 83, 45);
            grid.ThemeStyle.ReadOnly = true;
            foreach (var (title, weight) in columns)
            {
                int i = grid.Columns.Add(title, title);
                grid.Columns[i].FillWeight = weight;
            }
            return grid;
        }

        private static Guna2Button Button(string text, int x, int y, int w, bool primary)
        {
            var b = new Guna2Button
            {
                Text = text, Left = x, Top = y, Width = w, Height = 40, BorderRadius = 9, Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 10.5F, primary ? FontStyle.Bold : FontStyle.Regular)
            };
            if (primary) { b.FillColor = Green; b.ForeColor = Color.White; b.HoverState.FillColor = Green; }
            else
            {
                b.FillColor = Color.White; b.ForeColor = Muted; b.BorderColor = Color.FromArgb(203, 213, 225); b.BorderThickness = 1;
                b.HoverState.FillColor = Color.White;
            }
            return b;
        }

        public static void Show()
        {
            using var form = new Form
            {
                Text = "Transfers to other institutes", ClientSize = new Size(960, 640), StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false,
                BackColor = Color.White, AutoScaleMode = AutoScaleMode.Dpi, AutoScaleDimensions = new SizeF(96F, 96F)
            };
            var heading = new Label { Text = "Transfers to other institutes", Left = 24, Top = 16, Width = 900, Height = 30, Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42) };
            var hint = new Label { Text = "Newest first. Pick a transfer to see its units, open its document, or receive units back.", Left = 24, Top = 50, Width = 900, Height = 22, Font = new Font("Segoe UI", 10F), ForeColor = Muted };

            var transfers = MakeGrid(24, 84, 912, 200, false, ("Date", 80), ("Institute", 150), ("Reference", 90), ("Units", 50), ("Still away", 70), ("Document", 120), ("Sent by", 100));
            var unitsLabel = new Label { Text = "Units in this transfer", Left = 24, Top = 296, Width = 600, Height = 24, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42) };
            var units = MakeGrid(24, 326, 912, 220, true, ("Tag", 110), ("Type", 70), ("Left from", 110), ("Now", 200));
            var openDoc = Button("Open document", 24, 584, 170, false);
            var receive = Button("Receive back...", 204, 584, 170, true);
            var close = Button("Close", 816, 584, 120, false);
            form.Controls.AddRange(new Control[] { heading, hint, transfers, unitsLabel, units, openDoc, receive, close });
            form.CancelButton = close;
            close.Click += (s, e) => form.DialogResult = DialogResult.OK;

            DataRow? current = null;
            bool loading = false;

            void ShowUnits()
            {
                if (loading) return;
                current = transfers.SelectedRows.Count > 0 ? transfers.SelectedRows[0].Tag as DataRow : null;
                loading = true;
                units.Rows.Clear();
                if (current != null)
                {
                    foreach (DataRow r in TransferStore.Units(Convert.ToInt32(current["id"])).Rows)
                    {
                        string now = r["returned_at"] is DBNull ? "Away" : $"Back in {r["returned_to"]} on {Convert.ToDateTime(r["returned_at"]):MMM dd, yyyy}";
                        int i = units.Rows.Add(r["asset_tag"], r["type"], r["from_name"], now);
                        units.Rows[i].Tag = r;
                        units.Rows[i].Cells[3].Style.ForeColor = r["returned_at"] is DBNull ? Color.FromArgb(180, 83, 9) : Green;
                    }
                    unitsLabel.Text = $"Units sent to {current["institute"]}";
                }
                else unitsLabel.Text = "Units in this transfer";
                Navigator.StyleGrid(units);
                loading = false;
                openDoc.Enabled = current != null && current["doc_name"].ToString()!.Length > 0;
                receive.Enabled = current != null && Convert.ToInt32(current["still_out"]) > 0;
            }

            void Load(int? select = null)
            {
                loading = true;
                transfers.Rows.Clear();
                foreach (DataRow r in TransferStore.List().Rows)
                {
                    string doc = r["doc_name"].ToString()!.Length > 0 ? r["doc_name"].ToString()! : "no document";
                    int i = transfers.Rows.Add(Convert.ToDateTime(r["transfer_date"]).ToString("MMM dd, yyyy"), r["institute"], r["reference"], r["units"], r["still_out"], doc, r["by_name"]);
                    transfers.Rows[i].Tag = r;
                    if (r["doc_name"].ToString()!.Length == 0) transfers.Rows[i].Cells[5].Style.ForeColor = Color.FromArgb(180, 83, 9);
                }
                Navigator.StyleGrid(transfers);
                if (select != null)
                    foreach (DataGridViewRow row in transfers.Rows)
                        if (Convert.ToInt32(((DataRow)row.Tag!)["id"]) == select) { row.Selected = true; transfers.CurrentCell = row.Cells[0]; }
                loading = false;
                ShowUnits();
            }

            transfers.SelectionChanged += (s, e) => ShowUnits();

            openDoc.Click += (s, e) =>
            {
                if (current == null) return;
                try
                {
                    var doc = TransferStore.Document(Convert.ToInt32(current["id"]));
                    if (doc == null) { Ui.Info("This transfer has no document."); return; }
                    string ext = Path.GetExtension(doc.Value.Name).ToLowerInvariant();
                    if (!TransferStore.DocumentExtensions.Contains(ext)) { Ui.Warn("This document type can't be opened from the app."); return; }
                    string folder = Path.Combine(Path.GetTempPath(), "LabInventoryDocuments");
                    Directory.CreateDirectory(folder);
                    string file = Path.Combine(folder, $"transfer{current["id"]}{ext}");
                    File.WriteAllBytes(file, doc.Value.Data);
                    Process.Start(new ProcessStartInfo(file) { UseShellExecute = true });
                }
                catch (Exception ex) { Ui.Error(Db.Friendly(ex)); }
            };

            receive.Click += (s, e) =>
            {
                if (current == null) return;
                if (!Session.IsAdmin) { Ui.Warn("Only an Admin can receive equipment back.", "Not allowed"); return; }
                var rows = units.SelectedRows.Cast<DataGridViewRow>().Select(r => (DataRow)r.Tag!).Where(r => r["returned_at"] is DBNull).ToList();
                if (rows.Count == 0) { Ui.Info("Select the units that came back (they must still be away)."); return; }
                try
                {
                    string what = rows.Count == 1 ? rows[0]["asset_tag"].ToString()! : $"{rows.Count} units";
                    var choice = Dialogs.MoveUnits($"Receiving {what} back from {current["institute"]}.", LaboratoryStore.Locations(), null);
                    if (choice == null) return;
                    string? problem = TransferStore.ReceiveBack(rows.Select(r => Convert.ToInt32(r["id"])).ToList(), choice.Value.LocationId, choice.Value.Reason);
                    if (problem != null) { Ui.Warn(problem, "Not received"); return; }
                    string dest = Convert.ToString(Db.Scalar("SELECT name FROM locations WHERE id = @id", ("@id", choice.Value.LocationId))) ?? "";
                    int transferId = Convert.ToInt32(current["id"]);
                    Db.Audit("Receive back", "Transfer", transferId, $"{string.Join(", ", rows.Select(r => r["asset_tag"]).Take(6))} from {current["institute"]} to {dest}");
                    Load(transferId);
                    Ui.Info($"{what} received back into {dest}.");
                }
                catch (Exception ex) { Ui.Error(Db.Friendly(ex)); }
            };

            try { Load(); }
            catch (Exception ex) { Ui.Error(Db.Friendly(ex)); }
            form.ShowDialog();
        }
    }
}

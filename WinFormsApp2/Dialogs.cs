using System.Data;
using Guna.UI2.WinForms;

namespace WinFormsApp2
{
    /// <summary>Small pop-up windows (built in code) used by the account screens.</summary>
    internal static class Dialogs
    {
        private static readonly Color Green = Color.FromArgb(21, 128, 61);
        private static readonly Color Ink = Color.FromArgb(15, 23, 42);
        private static readonly Color Muted = Color.FromArgb(71, 85, 105);

        private static Form NewDialog(string title, int width, int height)
        {
            return new Form
            {
                Text = title,
                ClientSize = new Size(width, height),
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                BackColor = Color.White,
                AutoScaleMode = AutoScaleMode.Dpi,
                AutoScaleDimensions = new SizeF(96F, 96F)
            };
        }

        private static Label Heading(string text, int y) => new()
        {
            Text = text, Left = 24, Top = y, Width = 432, Height = 30,
            Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = Ink
        };

        private static Label Body(string text, int y, int height) => new()
        {
            Text = text, Left = 24, Top = y, Width = 432, Height = height,
            Font = new Font("Segoe UI", 10F), ForeColor = Muted
        };

        private static Guna2Button PrimaryButton(string text, int x, int y, int width) => new()
        {
            Text = text, Left = x, Top = y, Width = width, Height = 40, BorderRadius = 9,
            FillColor = Green, ForeColor = Color.White, Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
            Cursor = Cursors.Hand, Animated = true,
            HoverState = { FillColor = Green }
        };

        private static Guna2Button SecondaryButton(string text, int x, int y, int width) => new()
        {
            Text = text, Left = x, Top = y, Width = width, Height = 40, BorderRadius = 9,
            BorderColor = Color.FromArgb(203, 213, 225), BorderThickness = 1, FillColor = Color.White,
            ForeColor = Muted, Font = new Font("Segoe UI", 10.5F), Cursor = Cursors.Hand,
            HoverState = { FillColor = Color.White }
        };

        private static Guna2TextBox PasswordBox(string placeholder, int y) => new()
        {
            Left = 24, Top = y, Width = 432, Height = 42, BorderRadius = 9,
            BorderColor = Color.FromArgb(203, 213, 225), PlaceholderText = placeholder,
            UseSystemPasswordChar = true, Font = new Font("Segoe UI", 11F),
            FocusedState = { BorderColor = Green }
        };

        private static Guna2Button DangerButton(string text, int x, int y, int width) => new()
        {
            Text = text, Left = x, Top = y, Width = width, Height = 40, BorderRadius = 9,
            BorderColor = Color.FromArgb(220, 38, 38), BorderThickness = 1, FillColor = Color.White,
            ForeColor = Color.FromArgb(220, 38, 38), Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
            Cursor = Cursors.Hand, HoverState = { FillColor = Color.White }
        };

        private sealed record LookupItem(int Id, string Name, long Used)
        {
            public override string ToString() => Used == 0 ? Name : $"{Name}    ({Used:N0} item{(Used == 1 ? "" : "s")})";
        }

        /// <summary>One column of the manager window: a list, a name box, and Add / Rename / Delete.</summary>
        private static void BuildLookupColumn(Form dialog, LookupKind kind, int left, string title)
        {
            string word = LookupStore.Word(kind);

            var list = new ListBox
            {
                Left = left, Top = 104, Width = 340, Height = 270, Font = new Font("Segoe UI", 10.5F),
                IntegralHeight = false, BorderStyle = BorderStyle.FixedSingle
            };
            var name = new Guna2TextBox
            {
                Left = left, Top = 386, Width = 340, Height = 42, BorderRadius = 9,
                BorderColor = Color.FromArgb(203, 213, 225), PlaceholderText = $"{char.ToUpper(word[0])}{word[1..]} name",
                Font = new Font("Segoe UI", 11F), FocusedState = { BorderColor = Green }
            };
            var add = PrimaryButton("Add", left, 438, 100);
            var rename = SecondaryButton("Rename", left + 120, 438, 100);
            var delete = DangerButton("Delete", left + 240, 438, 100);

            void Reload(int? select = null)
            {
                var table = LookupStore.List(kind);
                list.BeginUpdate();
                list.Items.Clear();
                foreach (DataRow row in table.Rows)
                    list.Items.Add(new LookupItem(Convert.ToInt32(row["id"]), row["name"].ToString()!, Convert.ToInt64(row["used"])));
                list.EndUpdate();
                if (select != null)
                    for (int i = 0; i < list.Items.Count; i++)
                        if (((LookupItem)list.Items[i]).Id == select) { list.SelectedIndex = i; break; }
                if (list.SelectedItem == null) name.Clear();
            }

            string Typed() => name.Text.Trim();
            LookupItem? Selected() => list.SelectedItem as LookupItem;

            list.SelectedIndexChanged += (s, e) => { if (Selected() is { } item) name.Text = item.Name; };

            add.Click += (s, e) =>
            {
                string? problem = LookupStore.NameProblem(kind, Typed());
                if (problem != null) { Ui.Warn(problem); return; }
                try
                {
                    long id = LookupStore.Add(kind, Typed());
                    Db.Audit("Add", char.ToUpper(word[0]) + word[1..], id, Typed());
                    name.Clear();
                    Reload((int)id);
                }
                catch (MySqlConnector.MySqlException ex) when (ex.ErrorCode == MySqlConnector.MySqlErrorCode.DuplicateKeyEntry)
                {
                    Ui.Warn($"A {word} called \"{Typed()}\" already exists.");
                }
                catch (Exception ex) { Ui.Error(Db.Friendly(ex)); }
            };

            rename.Click += (s, e) =>
            {
                if (Selected() is not { } item) { Ui.Info($"Click a {word} in the list first."); return; }
                string? problem = LookupStore.NameProblem(kind, Typed());
                if (problem != null) { Ui.Warn(problem); return; }
                if (Typed() == item.Name) { Ui.Info("That's already its name."); return; }
                try
                {
                    LookupStore.Rename(kind, item.Id, Typed());
                    Db.Audit("Rename", char.ToUpper(word[0]) + word[1..], item.Id, $"{item.Name} to {Typed()}");
                    Reload(item.Id);
                }
                catch (MySqlConnector.MySqlException ex) when (ex.ErrorCode == MySqlConnector.MySqlErrorCode.DuplicateKeyEntry)
                {
                    Ui.Warn($"A {word} called \"{Typed()}\" already exists.");
                }
                catch (Exception ex) { Ui.Error(Db.Friendly(ex)); }
            };

            delete.Click += (s, e) =>
            {
                if (!Session.IsAdmin) { Ui.Warn($"Only an Admin can delete a {word}.", "Not allowed"); return; }
                if (Selected() is not { } item) { Ui.Info($"Click a {word} in the list first."); return; }
                if (!Ui.Confirm($"Delete the {word} \"{item.Name}\"? This cannot be undone.")) return;
                try
                {
                    string? kept = LookupStore.Delete(kind, item.Id);
                    if (kept != null) { Ui.Warn(kept, $"Can't delete this {word}"); Reload(item.Id); return; }
                    Db.Audit("Delete", char.ToUpper(word[0]) + word[1..], item.Id, item.Name);
                    name.Clear();
                    Reload();
                }
                catch (Exception ex) { Ui.Error(Db.Friendly(ex)); }
            };

            var heading = Heading(title, 62);
            heading.Left = left;
            heading.Width = 340;
            dialog.Controls.AddRange(new Control[] { heading, list, name, add, rename, delete });
            Reload();
        }

        /// <summary>Asks which basic item and how many to add to a laboratory. Returns null if cancelled.</summary>
        public static (string Type, int Count)? AddUnits(string laboratoryName, string? preferredType)
        {
            using var dialog = NewDialog("Add units", 460, 340);

            var type = new Guna2ComboBox
            {
                Left = 24, Top = 112, Width = 412, Height = 38, BorderRadius = 9, DropDownStyle = ComboBoxStyle.DropDownList,
                DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = 30, BorderColor = Color.FromArgb(203, 213, 225),
                FocusedColor = Green, Font = new Font("Segoe UI", 10.5F), ForeColor = Color.FromArgb(30, 41, 59),
                FocusedState = { BorderColor = Green }
            };
            foreach (var t in LaboratoryStore.ItemTypes) type.Items.Add(t.Type);
            type.SelectedIndex = Math.Max(type.Items.IndexOf(preferredType ?? ""), 0);

            var count = new NumericUpDown
            {
                Left = 24, Top = 200, Width = 140, Minimum = 1, Maximum = LaboratoryStore.MaxUnitsPerAction, Value = 1,
                Font = new Font("Segoe UI", 11F)
            };

            var small = new Font("Segoe UI", 9F);
            var typeLabel = new Label { Text = "Item type", Left = 24, Top = 88, Width = 412, Height = 20, Font = small, ForeColor = Muted };
            var countLabel = new Label { Text = $"How many? (1 to {LaboratoryStore.MaxUnitsPerAction})", Left = 24, Top = 176, Width = 412, Height = 20, Font = small, ForeColor = Muted };
            var hint = Body("Each unit gets its own tag, for example LAB1-PC-001, LAB1-PC-002, and starts as Available and Good.", 238, 40);

            var add = PrimaryButton("Add units", 276, 282, 160);
            add.Click += (s, e) => dialog.DialogResult = DialogResult.OK;
            var cancel = SecondaryButton("Cancel", 24, 282, 120);
            cancel.Click += (s, e) => dialog.DialogResult = DialogResult.Cancel;

            dialog.Controls.AddRange(new Control[]
            {
                Heading($"Add units to {laboratoryName}", 16), Body("Choose what to add and how many.", 50, 24),
                typeLabel, type, countLabel, count, hint, add, cancel
            });
            dialog.AcceptButton = add;
            dialog.CancelButton = cancel;
            return dialog.ShowDialog() == DialogResult.OK ? (type.Text, (int)count.Value) : null;
        }

        /// <summary>Asks where to move units and why. Returns null if cancelled.</summary>
        public static (int LocationId, string Reason)? MoveUnits(string summary, DataTable locations, int? currentLocationId)
        {
            using var dialog = NewDialog("Move units", 460, 360);

            var where = new Guna2ComboBox
            {
                Left = 24, Top = 120, Width = 412, Height = 38, BorderRadius = 9, DropDownStyle = ComboBoxStyle.DropDownList,
                DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = 30, BorderColor = Color.FromArgb(203, 213, 225),
                FocusedColor = Green, Font = new Font("Segoe UI", 10.5F), ForeColor = Color.FromArgb(30, 41, 59),
                FocusedState = { BorderColor = Green }
            };
            foreach (DataRow r in locations.Rows)
                if (currentLocationId == null || Convert.ToInt32(r["id"]) != currentLocationId)
                    where.Items.Add(new LookupItem(Convert.ToInt32(r["id"]), r["name"].ToString()!, 0));
            if (where.Items.Count > 0) where.SelectedIndex = 0;

            var reason = new Guna2TextBox
            {
                Left = 24, Top = 204, Width = 412, Height = 42, BorderRadius = 9, MaxLength = 255,
                BorderColor = Color.FromArgb(203, 213, 225), PlaceholderText = "For example: Lab 2 needs more PCs",
                Font = new Font("Segoe UI", 10.5F), FocusedState = { BorderColor = Green }
            };
            var small = new Font("Segoe UI", 9F);
            var whereLabel = new Label { Text = "Move to", Left = 24, Top = 96, Width = 412, Height = 20, Font = small, ForeColor = Muted };
            var reasonLabel = new Label { Text = "Reason (optional)", Left = 24, Top = 180, Width = 412, Height = 20, Font = small, ForeColor = Muted };

            var move = PrimaryButton("Move", 316, 302, 120);
            move.Click += (s, e) =>
            {
                if (where.SelectedItem == null) { Ui.Warn("Pick where to move the units."); return; }
                dialog.DialogResult = DialogResult.OK;
            };
            var cancel = SecondaryButton("Cancel", 24, 302, 120);
            cancel.Click += (s, e) => dialog.DialogResult = DialogResult.Cancel;

            dialog.Controls.AddRange(new Control[]
            {
                Heading("Move units", 16), Body(summary, 50, 40), whereLabel, where, reasonLabel, reason, move, cancel
            });
            dialog.AcceptButton = move;
            dialog.CancelButton = cancel;
            return dialog.ShowDialog() == DialogResult.OK ? (((LookupItem)where.SelectedItem!).Id, reason.Text.Trim()) : null;
        }

        private sealed record UnitItem(int Id, string Tag, string Type)
        {
            public override string ToString() => $"{Tag}     {Type}";
        }

        /// <summary>
        /// Adds the unit picker to a dialog: quantity boxes per basic type that tick the first units of that type,
        /// and a checklist of units by tag. Takes 296 pixels of height from top.
        /// </summary>
        private static CheckedListBox BuildUnitPicker(Form dialog, DataTable movable, int left, int top, int width, ISet<int>? preticked = null)
        {
            var small = new Font("Segoe UI", 9F);
            var list = new CheckedListBox
            {
                Left = left, Top = top + 106, Width = width, Height = 188, Font = new Font("Segoe UI", 10.5F),
                CheckOnClick = true, IntegralHeight = false, BorderStyle = BorderStyle.FixedSingle
            };
            foreach (DataRow r in movable.Rows)
            {
                var item = new UnitItem(Convert.ToInt32(r["id"]), r["asset_tag"].ToString()!, r["type"].ToString()!);
                list.Items.Add(item, preticked?.Contains(item.Id) == true);
            }
            var summary = new Label { Left = left, Top = top + 298, Width = width, Height = 24, AutoSize = false, Font = small, ForeColor = Muted };
            dialog.Controls.Add(new Label
            {
                Text = "Tick the first few of a type, or tick by tag below",
                Left = left, Top = top, Width = width, Height = 24, AutoSize = false, Font = small, ForeColor = Muted
            });

            var boxes = new Dictionary<string, NumericUpDown>();
            bool syncing = false;

            void Refresh(int total)
            {
                summary.Text = (total == 0 ? "Nothing ticked yet." : $"{total} unit{(total == 1 ? "" : "s")} selected.") + "  Borrowed units are not listed.";
            }
            // changingIndex/newState describe a tick that has not been applied yet (the ItemCheck event fires before it is)
            void CountsFromList(int changingIndex = -1, bool newState = false)
            {
                syncing = true;
                int total = 0;
                foreach (var (type, _) in LaboratoryStore.ItemTypes)
                {
                    int n = 0;
                    for (int i = 0; i < list.Items.Count; i++)
                    {
                        var u = (UnitItem)list.Items[i];
                        if (u.Type != type) continue;
                        if (i == changingIndex ? newState : list.GetItemChecked(i)) n++;
                    }
                    boxes[type].Value = n;
                    total += n;
                }
                syncing = false;
                Refresh(total);
            }

            int x = left;
            foreach (var (type, _) in LaboratoryStore.ItemTypes)
            {
                int max = list.Items.Cast<UnitItem>().Count(u => u.Type == type);
                var box = new NumericUpDown { Left = x, Top = top + 54, Width = 92, Minimum = 0, Maximum = max, Value = 0, Enabled = max > 0, Font = new Font("Segoe UI", 11F) };
                boxes[type] = box;
                dialog.Controls.Add(box);
                dialog.Controls.Add(new Label { Text = $"{type} ({max})", Left = x, Top = top + 26, Width = 112, Height = 24, AutoSize = false, Font = new Font("Segoe UI", 8.5F), ForeColor = max > 0 ? Ink : Muted });
                string t = type;
                box.ValueChanged += (s, e) =>
                {
                    if (syncing) return;
                    syncing = true;
                    int left2 = (int)box.Value;
                    for (int i = 0; i < list.Items.Count; i++)
                        if (((UnitItem)list.Items[i]).Type == t) list.SetItemChecked(i, left2-- > 0);
                    syncing = false;
                    Refresh(list.CheckedItems.Count);
                };
                x += (width - 92) / 3;
            }
            list.ItemCheck += (s, e) => { if (!syncing) CountsFromList(e.Index, e.NewValue == CheckState.Checked); };
            dialog.Controls.AddRange(new Control[] { list, summary });
            CountsFromList();
            return list;
        }

        /// <summary>
        /// Asks where to move and which units. The quantity boxes tick the first units of a type; any unit can also be
        /// ticked or unticked by its tag. Returns null if cancelled.
        /// </summary>
        public static (int LocationId, string Reason, List<(int Id, string Tag)> Units)? MoveByType(
            string laboratoryName, DataTable locations, int currentLocationId, DataTable movable)
        {
            using var dialog = NewDialog("Move units by type", 460, 640);
            var small = new Font("Segoe UI", 9F);

            var where = new Guna2ComboBox
            {
                Left = 24, Top = 124, Width = 412, Height = 38, BorderRadius = 9, DropDownStyle = ComboBoxStyle.DropDownList,
                DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = 30, BorderColor = Color.FromArgb(203, 213, 225),
                FocusedColor = Green, Font = new Font("Segoe UI", 10.5F), ForeColor = Color.FromArgb(30, 41, 59),
                FocusedState = { BorderColor = Green }
            };
            foreach (DataRow r in locations.Rows)
                if (Convert.ToInt32(r["id"]) != currentLocationId)
                    where.Items.Add(new LookupItem(Convert.ToInt32(r["id"]), r["name"].ToString()!, 0));
            if (where.Items.Count > 0) where.SelectedIndex = 0;

            dialog.Controls.AddRange(new Control[]
            {
                Heading("Move units", 16),
                Body($"Choose the units to move out of {laboratoryName}.", 50, 30),
                new Label { Text = "Move to", Left = 24, Top = 98, Width = 412, Height = 24, AutoSize = false, Font = small, ForeColor = Muted },
                where
            });
            var list = BuildUnitPicker(dialog, movable, 24, 176, 412);

            var reason = new Guna2TextBox
            {
                Left = 24, Top = 520, Width = 412, Height = 38, BorderRadius = 9, MaxLength = 255,
                BorderColor = Color.FromArgb(203, 213, 225), PlaceholderText = "Reason (optional), for example: Lab 2 needs more PCs",
                Font = new Font("Segoe UI", 10.5F), FocusedState = { BorderColor = Green }
            };
            dialog.Controls.Add(reason);

            var move = PrimaryButton("Move", 316, 584, 120);
            move.Click += (s, e) =>
            {
                if (where.SelectedItem == null) { Ui.Warn("Pick where to move the units."); return; }
                if (list.CheckedItems.Count == 0) { Ui.Warn("Tick at least one unit to move."); return; }
                dialog.DialogResult = DialogResult.OK;
            };
            var cancel = SecondaryButton("Cancel", 24, 584, 120);
            cancel.Click += (s, e) => dialog.DialogResult = DialogResult.Cancel;
            dialog.Controls.AddRange(new Control[] { move, cancel });
            dialog.AcceptButton = move;
            dialog.CancelButton = cancel;

            if (dialog.ShowDialog() != DialogResult.OK) return null;
            return (((LookupItem)where.SelectedItem!).Id, reason.Text.Trim(),
                list.CheckedItems.Cast<UnitItem>().Select(u => (u.Id, u.Tag)).ToList());
        }

        public sealed record TransferRequest(List<(int Id, string Tag)> Units, string Institute, DateTime Date,
            string Reference, string Reason, string? DocumentPath);

        /// <summary>Asks which units go to another institute, where, and the supporting document. Returns null if cancelled.</summary>
        public static TransferRequest? TransferOut(string laboratoryName, DataTable movable, ISet<int> preticked)
        {
            using var dialog = NewDialog("Transfer out", 900, 640);
            var small = new Font("Segoe UI", 9F);
            Label Cap(string text, int x, int y, int w) => new() { Text = text, Left = x, Top = y, Width = w, Height = 24, AutoSize = false, Font = small, ForeColor = Muted };
            Guna2TextBox Box(int x, int y, int w, string hint, int max) => new()
            {
                Left = x, Top = y, Width = w, Height = 38, BorderRadius = 9, MaxLength = max,
                BorderColor = Color.FromArgb(203, 213, 225), PlaceholderText = hint, Font = new Font("Segoe UI", 10.5F),
                FocusedState = { BorderColor = Green }
            };

            var heading = Heading("Transfer equipment to another institute", 16); heading.Width = 850;
            var intro = Body($"Tick the units leaving {laboratoryName}. They stay in the records as Transferred, with the details below.", 50, 30);
            intro.Width = 850;
            dialog.Controls.AddRange(new Control[] { heading, intro });
            var list = BuildUnitPicker(dialog, movable, 24, 100, 412, preticked);

            var institute = Box(470, 124, 410, "Institute name", 120);
            var date = new DateTimePicker { Left = 470, Top = 200, Width = 190, Format = DateTimePickerFormat.Short, Value = DateTime.Today, Font = new Font("Segoe UI", 11F) };
            var reference = Box(680, 194, 200, "Memo / receipt no.", 60);
            var reason = Box(470, 274, 410, "For example: donated to Institute X", 255);
            dialog.Controls.AddRange(new Control[]
            {
                Cap("Institute it is going to", 470, 98, 410), institute,
                Cap("Transfer date", 470, 172, 190), date,
                Cap("Reference (optional)", 680, 172, 200), reference,
                Cap("Reason (optional)", 470, 248, 410), reason,
                Cap("Supporting document (PDF or image, optional)", 470, 326, 410)
            });

            string? docPath = null;
            var fileLabel = new Label { Left = 632, Top = 358, Width = 248, Height = 26, AutoSize = false, Font = new Font("Segoe UI", 10F), ForeColor = Muted, Text = "No document attached" };
            var choose = SecondaryButton("Choose file...", 470, 352, 154);
            choose.Click += (s, e) =>
            {
                using var open = new OpenFileDialog { Title = "Supporting document", Filter = "PDF or image|*.pdf;*.png;*.jpg;*.jpeg" };
                if (open.ShowDialog() != DialogResult.OK) return;
                string? problem = TransferStore.DocumentProblem(open.FileName);
                if (problem != null) { Ui.Warn(problem, "Document"); return; }
                docPath = open.FileName;
                fileLabel.Text = Path.GetFileName(open.FileName);
                fileLabel.ForeColor = Green;
            };
            long max = 0;
            try { max = TransferStore.MaxDocumentBytes(); } catch { }
            var hint = new Label
            {
                Left = 470, Top = 404, Width = 410, Height = 112, AutoSize = false, Font = small, ForeColor = Muted,
                Text = (max > 0 ? $"Up to {max / 1048576.0:0.#} MB. " : "") +
                       "The file is saved in the database with the transfer, so you can open it again later. Without a document the transfer is marked \"no document\"."
            };
            dialog.Controls.AddRange(new Control[] { choose, fileLabel, hint });

            var go = DangerButton("Transfer out", 720, 586, 160);
            go.Click += (s, e) =>
            {
                if (list.CheckedItems.Count == 0) { Ui.Warn("Tick at least one unit to transfer."); return; }
                if (institute.Text.Trim().Length == 0) { Ui.Warn("Type the name of the institute the equipment is going to."); institute.Focus(); return; }
                dialog.DialogResult = DialogResult.OK;
            };
            var cancel = SecondaryButton("Cancel", 470, 586, 120);
            cancel.Click += (s, e) => dialog.DialogResult = DialogResult.Cancel;
            dialog.Controls.AddRange(new Control[] { go, cancel });
            dialog.CancelButton = cancel;

            if (dialog.ShowDialog() != DialogResult.OK) return null;
            return new TransferRequest(list.CheckedItems.Cast<UnitItem>().Select(u => (u.Id, u.Tag)).ToList(),
                institute.Text.Trim(), date.Value.Date, reference.Text.Trim(), reason.Text.Trim(), docPath);
        }
        /// <summary>Shows who moved what, from where to where, and when.</summary>
        public static void MoveHistory(string title, DataTable moves)
        {
            using var dialog = NewDialog("Movement history", 820, 520);
            var grid = new Guna2DataGridView
            {
                Left = 24, Top = 92, Width = 772, Height = 340, ReadOnly = true, AllowUserToAddRows = false,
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
            grid.Columns.Add("when", "When"); grid.Columns.Add("tag", "Unit"); grid.Columns.Add("from", "From");
            grid.Columns.Add("to", "To"); grid.Columns.Add("by", "Moved by"); grid.Columns.Add("why", "Reason");
            grid.Columns[0].FillWeight = 90; grid.Columns[5].FillWeight = 130;
            foreach (DataRow r in moves.Rows)
                grid.Rows.Add(Convert.ToDateTime(r["moved_at"]).ToString("MMM dd, yyyy h:mm tt"), r["asset_tag"], r["from_name"], r["to_name"], r["moved_by"], r["reason"]);

            var close = SecondaryButton("Close", 676, 462, 120);
            close.Click += (s, e) => dialog.DialogResult = DialogResult.OK;
            var heading = Heading(title, 16); heading.Width = 772;
            var count = Body(moves.Rows.Count == 0 ? "No moves recorded yet." : $"{moves.Rows.Count:N0} move{(moves.Rows.Count == 1 ? "" : "s")}, newest first.", 52, 24);
            dialog.Controls.AddRange(new Control[] { heading, count, grid, close });
            dialog.CancelButton = close;
            Navigator.StyleGrid(grid);
            dialog.ShowDialog();
        }

        /// <summary>Window to add, rename and delete categories and locations.</summary>
        public static void ManageLists()
        {
            using var dialog = NewDialog("Categories and locations", 760, 560);

            var intro = Body("Pick an item to rename or delete, or type a new name and click Add. " +
                             "The number in brackets is how many pieces of equipment use it.", 18, 40);
            intro.Width = 712;
            dialog.Controls.Add(intro);

            BuildLookupColumn(dialog, LookupKind.Category, 24, "Categories");
            BuildLookupColumn(dialog, LookupKind.Location, 396, "Locations");

            var close = SecondaryButton("Close", 616, 500, 120);
            close.Click += (s, e) => dialog.DialogResult = DialogResult.OK;
            dialog.Controls.Add(close);
            dialog.CancelButton = close;
            dialog.ShowDialog();
        }

        /// <summary>Shows what an import will do and any rows with problems. Returns true if the person clicks Import.</summary>
        public static bool ConfirmImport(string summary, string details, int importable)
        {
            using var dialog = NewDialog("Import equipment", 680, 600);

            var box = new TextBox
            {
                Left = 24, Top = 214, Width = 632, Height = 282, Multiline = true, ReadOnly = true,
                ScrollBars = ScrollBars.Vertical, WordWrap = true, Font = new Font("Consolas", 9.5F),
                BackColor = Color.FromArgb(248, 250, 252), BorderStyle = BorderStyle.FixedSingle,
                Text = details.Length == 0 ? "No problems found." : details
            };
            var import = PrimaryButton($"Import {importable:N0} item{(importable == 1 ? "" : "s")}", 436, 512, 220);
            import.Visible = importable > 0;
            import.Click += (s, e) => dialog.DialogResult = DialogResult.OK;
            var cancel = SecondaryButton(importable > 0 ? "Cancel" : "Close", importable > 0 ? 316 : 546, 512, 110);
            cancel.Click += (s, e) => dialog.DialogResult = DialogResult.Cancel;

            var body = Body(summary, 52, 154);
            body.Width = 632;
            body.Font = new Font("Segoe UI", 10.5F);
            var heading = Heading("Import equipment", 16);
            heading.Width = 632;

            dialog.Controls.AddRange(new Control[] { heading, body, box, import, cancel });
            dialog.CancelButton = cancel;
            return dialog.ShowDialog() == DialogResult.OK;
        }

        /// <summary>Asks an Admin for a new temporary password. Returns null if cancelled.</summary>
        public static string? PromptNewPassword(string username)
        {
            using var dialog = NewDialog("Reset password", 480, 300);
            var first = PasswordBox("New temporary password (at least 8 characters)", 96);
            var second = PasswordBox("Type it again", 146);
            string? result = null;

            var ok = PrimaryButton("Reset password", 270, 214, 186);
            ok.Click += (s, e) =>
            {
                string? problem = Validation.PasswordProblem(first.Text, second.Text, username);
                if (problem != null) { Ui.Warn(problem); return; }
                result = first.Text;
                dialog.DialogResult = DialogResult.OK;
            };
            var cancel = SecondaryButton("Cancel", 24, 214, 120);
            cancel.Click += (s, e) => dialog.DialogResult = DialogResult.Cancel;

            dialog.Controls.AddRange(new Control[]
            {
                Heading($"Reset password for {username}", 16),
                Body("Give them this temporary password. They should change it after signing in.", 50, 40),
                first, second, ok, cancel
            });
            dialog.AcceptButton = ok;
            dialog.CancelButton = cancel;
            return dialog.ShowDialog() == DialogResult.OK ? result : null;
        }
    }
}

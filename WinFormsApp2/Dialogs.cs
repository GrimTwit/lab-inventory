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

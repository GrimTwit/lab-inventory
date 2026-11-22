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

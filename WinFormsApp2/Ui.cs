using System.Data;
using Guna.UI2.WinForms;

namespace WinFormsApp2
{
    /// <summary>Small helpers shared by the screens.</summary>
    internal static class Ui
    {
        public static void Info(string message, string title = "Lab Inventory") =>
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static void Warn(string message, string title = "Check your input") =>
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public static void Error(string message, string title = "Something went wrong") =>
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);

        public static bool Confirm(string message, string title = "Please confirm") =>
            MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;

        /// <summary>Fills a drop-down from a table (replaces the sample items put in by the designer).</summary>
        public static void Bind(Guna2ComboBox combo, DataTable table, string display = "name", string value = "id")
        {
            combo.DataSource = null;
            combo.Items.Clear();
            combo.DisplayMember = display;
            combo.ValueMember = value;
            combo.DataSource = table;
            combo.SelectedIndex = table.Rows.Count > 0 ? 0 : -1;
        }

        /// <summary>Copy of a lookup table with an extra first row such as "All categories" (id 0).</summary>
        public static DataTable WithAll(DataTable table, string allText)
        {
            var copy = table.Clone();
            copy.Rows.Add(0, allText);
            foreach (DataRow row in table.Rows) copy.ImportRow(row);
            return copy;
        }

        /// <summary>Selected id of a drop-down, or 0 when nothing is selected.</summary>
        public static int SelectedId(Guna2ComboBox combo) =>
            combo.SelectedValue is null or DBNull ? 0 : Convert.ToInt32(combo.SelectedValue);

        /// <summary>Selects the drop-down item whose text matches (case-insensitive).</summary>
        public static void SelectText(Guna2ComboBox combo, string text)
        {
            for (int i = 0; i < combo.Items.Count; i++)
            {
                string item = combo.GetItemText(combo.Items[i]) ?? "";
                if (string.Equals(item, text, StringComparison.OrdinalIgnoreCase))
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
        }
    }
}

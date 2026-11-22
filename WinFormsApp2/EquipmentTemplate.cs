using ClosedXML.Excel;

namespace WinFormsApp2
{
    /// <summary>Builds the Excel template: the checks are built into the cells, so Excel itself stops bad entries.</summary>
    internal static class EquipmentTemplate
    {
        public const string SheetName = "Equipment";
        private const int LastRow = 2000; // rows that get the drop-downs and checks

        private static readonly (string Header, double Width, bool Required)[] Columns =
        {
            ("asset_tag", 14, true), ("name", 30, true), ("category", 18, true), ("location", 16, false),
            ("status", 14, false), ("condition", 12, false), ("brand", 16, false), ("model", 16, false),
            ("serial_no", 16, false), ("quantity", 10, false), ("purchase_date", 15, false),
            ("purchase_cost", 15, false), ("supplier", 22, false), ("notes", 30, false)
        };

        public static void Save(string path, IEnumerable<string> categories, IEnumerable<string> locations)
        {
            using var wb = new XLWorkbook();

            var sheet = wb.Worksheets.Add(SheetName);
            var help = wb.Worksheets.Add("How to use");
            var lists = wb.Worksheets.Add("Lists");

            // ---------- the sheet people fill in ----------
            for (int i = 0; i < Columns.Length; i++)
            {
                var cell = sheet.Cell(1, i + 1);
                cell.Value = Columns[i].Header;
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Fill.BackgroundColor = Columns[i].Required ? XLColor.FromHtml("#14532D") : XLColor.FromHtml("#64748B");
                sheet.Column(i + 1).Width = Columns[i].Width;
            }
            sheet.SheetView.FreezeRows(1);

            // text columns stay text, so codes such as 00123 keep their zeros
            sheet.Column(1).Style.NumberFormat.Format = "@";
            sheet.Column(9).Style.NumberFormat.Format = "@";
            sheet.Column(11).Style.NumberFormat.Format = "yyyy-mm-dd";
            sheet.Column(12).Style.NumberFormat.Format = "0.00";

            string Range(int col) => $"{sheet.Cell(2, col).Address}:{sheet.Cell(LastRow, col).Address}";

            // asset_tag and name: length limits
            Validation(sheet, Range(1), "Asset tag", "The label on the equipment, up to 40 characters. Must be unique.",
                v => v.TextLength.EqualOrLessThan(40), "The asset tag can be at most 40 characters.");
            Validation(sheet, Range(2), "Equipment name", "Up to 120 characters.",
                v => v.TextLength.EqualOrLessThan(120), "The name can be at most 120 characters.");

            // category and location: pick from the list, or type a new one (a warning, not a block)
            // The lists live on the hidden "Lists" sheet. The drop-downs point at NAMED RANGES (CategoryList, LocationList),
            // which is the classic way to read a list from another sheet and works in every spreadsheet program.
            // (Pointing straight at another sheet gets stored in an Excel-2010-only section that some programs skip.)
            int categoryRows = WriteList(lists, 1, "categories", categories);
            int locationRows = WriteList(lists, 2, "locations", locations);
            if (categoryRows > 0)
            {
                wb.DefinedNames.Add("CategoryList", $"Lists!$A$2:$A${categoryRows + 1}");
                Validation(sheet, Range(3), "Category", "Pick from the list, or type a new category.",
                    v => v.List("CategoryList", true),
                    "That category isn't in the list yet. A new category will be created, so check the spelling.", warning: true);
            }
            if (locationRows > 0)
            {
                wb.DefinedNames.Add("LocationList", $"Lists!$B$2:$B${locationRows + 1}");
                Validation(sheet, Range(4), "Location", "Pick from the list, or type a new location. Optional.",
                    v => v.List("LocationList", true),
                    "That location isn't in the list yet. A new location will be created, so check the spelling.", warning: true);
            }

            // A typed-in list must be wrapped in quotation marks, or Excel treats it as a formula.
            Validation(sheet, Range(5), "Status", "Pick one. Leave empty for Available.",
                v => v.List("\"Available,Borrowed,Under Repair,Damaged,Disposed\"", true),
                "Status must be Available, Borrowed, Under Repair, Damaged or Disposed.");
            Validation(sheet, Range(6), "Condition", "Pick one. Leave empty for Good.",
                v => v.List("\"Good,Fair,Poor\"", true), "Condition must be Good, Fair or Poor.");
            Validation(sheet, Range(10), "Quantity", "A whole number, for example 1.",
                v => v.WholeNumber.Between(0, 1_000_000), "Quantity must be a whole number from 0 to 1,000,000.");

            // the purchase date: a real date only, from 1950 up to today
            Validation(sheet, Range(11), "Purchase date", "Type a date such as 2024-06-15. Dates only, not in the future.",
                v => v.Date.Between("DATE(1950,1,1)", "TODAY()"),
                "Enter a real date from 1950 up to today, for example 2024-06-15. Text, numbers and future dates are not accepted.");

            Validation(sheet, Range(12), "Purchase cost", "A plain number such as 1500.00. No currency sign.",
                v => v.Decimal.EqualOrGreaterThan(0), "Purchase cost must be a number, 0 or more, with no currency sign.");

            // ---------- instructions ----------
            help.Column(1).Width = 110;
            string[] lines =
            {
                "How to use this template",
                "",
                "1. Type your equipment on the \"Equipment\" sheet, one item per row, starting under the green headings.",
                "2. Dark green headings are required: asset_tag, name and category. The grey ones are optional.",
                "3. Use the drop-down arrows for category, location, status and condition.",
                "4. purchase_date accepts real dates only (for example 2024-06-15), from 1950 up to today.",
                "5. Save the file as .xlsx and use Import on the Equipment screen. You can import the .xlsx directly.",
                "",
                "Good to know",
                "- Every asset_tag must be different, and can't already be in the system.",
                "- Excel stops wrong entries as you type. Values pasted in from elsewhere skip that check, but the",
                "  import checks every row again and tells you exactly what to fix before anything is saved.",
                "- A new category or location typed here is created automatically when you import.",
                "- Don't rename the headings or the \"Equipment\" sheet.",
                "",
                "Example row",
                "asset_tag: LAB-101   name: Compound microscope   category: Optics   location: Bio lab   status: Available",
                "condition: Good   brand: Olympus   model: CX23   serial_no: SN-48213   quantity: 1",
                "purchase_date: 2024-06-15   purchase_cost: 18500.00   supplier: Scientific Supply Co.   notes: For student use"
            };
            for (int i = 0; i < lines.Length; i++) help.Cell(i + 1, 1).Value = lines[i];
            help.Cell(1, 1).Style.Font.Bold = true;
            help.Cell(1, 1).Style.Font.FontSize = 14;
            help.Cell(9, 1).Style.Font.Bold = true;
            help.Cell(16, 1).Style.Font.Bold = true;

            lists.Hide();
            sheet.SetTabActive();
            wb.SaveAs(path);
        }

        private static int WriteList(IXLWorksheet lists, int column, string title, IEnumerable<string> items)
        {
            lists.Cell(1, column).Value = title;
            int row = 2;
            foreach (string item in items.Where(s => !string.IsNullOrWhiteSpace(s)).OrderBy(s => s, StringComparer.OrdinalIgnoreCase))
                lists.Cell(row++, column).Value = item;
            return row - 2;
        }

        private static void Validation(IXLWorksheet sheet, string range, string title, string hint,
            Action<IXLDataValidation> rule, string error, bool warning = false)
        {
            var v = sheet.Range(range).CreateDataValidation();
            rule(v);
            v.IgnoreBlanks = true;
            v.ShowInputMessage = true;
            v.InputTitle = title;
            v.InputMessage = hint;
            v.ShowErrorMessage = true;
            v.ErrorStyle = warning ? XLErrorStyle.Warning : XLErrorStyle.Stop;
            v.ErrorTitle = warning ? $"{title}: check this" : $"{title}: not accepted";
            v.ErrorMessage = error;
        }
    }
}

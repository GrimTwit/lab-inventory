using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using ClosedXML.Excel;
using Microsoft.VisualBasic.FileIO;

namespace WinFormsApp2
{
    internal sealed class EquipmentImportRow
    {
        public int Line;
        public string Tag = "", Name = "", Category = "", Location = "";
        public string Status = "Available", Condition = "Good";
        public string? Brand, Model, Serial, Supplier, Notes;
        public int Quantity = 1;
        public DateTime? PurchaseDate;
        public decimal? Cost;
    }

    /// <summary>One skipped row. Fields says which columns were wrong (used to group the fix tips).</summary>
    internal sealed record ImportProblem(int Line, string Message, string[] Fields);

    internal sealed class EquipmentImportPlan
    {
        public string FileName = "";
        public int TotalDataRows;
        public List<EquipmentImportRow> Rows = new();
        public List<ImportProblem> Problems = new();
        public List<string> FileNotes = new();   // things wrong or odd about the file itself
        public SortedSet<string> NewCategories = new(StringComparer.OrdinalIgnoreCase);
        public SortedSet<string> NewLocations = new(StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>Reads equipment from a CSV or Excel (.xlsx) file, checks every row, and saves the good rows.</summary>
    internal static class EquipmentImporter
    {
        public const int MaxRows = 5000;
        private const long MaxFileBytes = 5_000_000;
        private static readonly DateTime EarliestPurchaseDate = new(1950, 1, 1);

        private static readonly string[] Statuses = { "Available", "Borrowed", "Under Repair", "Damaged", "Disposed" };
        private static readonly string[] Conditions = { "Good", "Fair", "Poor" };

        // Only these exact layouts are accepted for a purchase date typed as text. Dates like 6/15/2024 are refused on
        // purpose, because nobody can tell whether they mean June 15 or the 6th of the 15th month.
        // (A real Excel date cell is always accepted, because Excel stores it unambiguously.)
        private static readonly string[] DateFormats =
        {
            "yyyy-M-d", "yyyy/M/d", "d-MMM-yyyy", "d MMM yyyy", "MMM d, yyyy", "MMMM d, yyyy", "d MMMM yyyy", "d-MMMM-yyyy"
        };

        // Column names people are likely to use, mapped to our fields (spaces, case and underscores are ignored).
        private static readonly Dictionary<string, string> Aliases = new()
        {
            ["assettag"] = "tag", ["tag"] = "tag", ["assetid"] = "tag", ["assetno"] = "tag", ["assetnumber"] = "tag",
            ["name"] = "name", ["equipmentname"] = "name", ["equipment"] = "name", ["item"] = "name", ["itemname"] = "name",
            ["category"] = "category", ["type"] = "category",
            ["location"] = "location", ["room"] = "location",
            ["status"] = "status", ["condition"] = "condition",
            ["brand"] = "brand", ["model"] = "model",
            ["serial"] = "serial", ["serialno"] = "serial", ["serialnumber"] = "serial",
            ["quantity"] = "quantity", ["qty"] = "quantity",
            ["purchasedate"] = "date", ["dateofpurchase"] = "date", ["datepurchased"] = "date", ["date"] = "date",
            ["purchasecost"] = "cost", ["cost"] = "cost", ["price"] = "cost",
            ["supplier"] = "supplier", ["vendor"] = "supplier",
            ["notes"] = "notes", ["remarks"] = "notes"
        };

        public const string TemplateText =
            "asset_tag,name,category,location,status,condition,brand,model,serial_no,quantity,purchase_date,purchase_cost,supplier,notes\r\n" +
            "LAB-101,Compound microscope,Optics,Bio lab,Available,Good,Olympus,CX23,SN-48213,1,2024-06-15,18500.00,Scientific Supply Co.,For student use\r\n" +
            "LAB-102,Analytical balance,Measuring,Chem lab,Available,Good,Ohaus,PX224,,1,2023-11-02,42000.00,,Calibrate every 6 months\r\n";

        // ---- plain-language labels and fixes, shown in the import preview ----
        public static string FieldLabel(string field) => field switch
        {
            "tag" => "asset_tag", "name" => "name", "category" => "category", "location" => "location",
            "status" => "status", "condition" => "condition", "quantity" => "quantity",
            "date" => "purchase_date", "cost" => "purchase_cost", "text" => "text columns", "row" => "badly formed rows",
            _ => field
        };

        public static string FixTip(string field) => field switch
        {
            "tag" => "Every row needs its own asset_tag (the label on the equipment), and it can't already be in the system.",
            "name" => "Every row needs the equipment name.",
            "category" => "Every row needs a category, such as Optics or Glassware.",
            "status" => $"Use one of: {string.Join(", ", Statuses)}. Leave it empty to mean Available.",
            "condition" => $"Use one of: {string.Join(", ", Conditions)}. Leave it empty to mean Good.",
            "quantity" => "Use a whole number such as 1. No letters, no decimals.",
            "date" => "Write the date as yyyy-MM-dd, for example 2024-06-15, and not in the future. " +
                      "In Excel: select the purchase_date column, right-click > Format Cells > Custom, type yyyy-mm-dd, " +
                      "retype any wrong dates, then save again. (The Template from the Equipment screen only accepts real dates.)",
            "cost" => "Use a plain number such as 1500.00, with no currency sign and no letters.",
            "text" => "That text is longer than the database allows. Shorten it.",
            "row" => "Usually a quotation mark was opened and never closed. Check that line in the file.",
            _ => ""
        };

        private static string Key(string header) =>
            new string(header.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();

        // ---------- reading the file ----------

        private static bool StartsWith(byte[] bytes, params byte[] signature) =>
            bytes.Length >= signature.Length && bytes.Take(signature.Length).SequenceEqual(signature);

        /// <summary>Reads the file even if Excel still has it open.</summary>
        private static byte[] ReadAllBytesShared(string path)
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var memory = new MemoryStream();
            stream.CopyTo(memory);
            return memory.ToArray();
        }

        private static string DetectDelimiter(string text)
        {
            int end = text.IndexOfAny(new[] { '\r', '\n' });
            string first = end < 0 ? text : text[..end];
            int commas = first.Count(c => c == ','), semicolons = first.Count(c => c == ';'), tabs = first.Count(c => c == '\t');
            if (semicolons > commas && semicolons >= tabs) return ";";
            if (tabs > commas) return "\t";
            return ",";
        }

        /// <summary>Works out whether the text is UTF-8, UTF-16 or (as Excel's plain "CSV" does) Windows-1252.</summary>
        private static string DecodeText(byte[] bytes, EquipmentImportPlan plan)
        {
            if (bytes.Length >= 2 && ((bytes[0] == 0xFF && bytes[1] == 0xFE) || (bytes[0] == 0xFE && bytes[1] == 0xFF)))
                return new UnicodeEncoding(bigEndian: bytes[0] == 0xFE, byteOrderMark: true).GetString(bytes).TrimStart('﻿');

            if (bytes.Take(4096).Contains((byte)0))
                throw new InvalidDataException("That file doesn't look like text, so it can't be a CSV file. " +
                    "Open it in Excel and use File > Save As > \"Excel Workbook (*.xlsx)\" or \"CSV UTF-8 (*.csv)\".");

            try
            {
                return new UTF8Encoding(false, throwOnInvalidBytes: true).GetString(bytes).TrimStart('﻿');
            }
            catch (DecoderFallbackException)
            {
                // Excel's plain "CSV (Comma delimited)" uses the Windows code page, so letters like ñ or é aren't UTF-8.
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                plan.FileNotes.Add("The file isn't saved as UTF-8, so letters like ñ or é might look wrong. " +
                                   "Next time choose \"CSV UTF-8 (Comma delimited)\" when saving from Excel, or use the .xlsx template.");
                return Encoding.GetEncoding(1252).GetString(bytes);
            }
        }

        private static List<(int Line, string[]? Fields)> ReadCsv(byte[] bytes, EquipmentImportPlan plan)
        {
            string text = DecodeText(bytes, plan);
            if (string.IsNullOrWhiteSpace(text))
                throw new InvalidDataException("The file is empty. Use the Template from the Equipment screen as a starting point.");

            var rows = new List<(int, string[]?)>();
            using var parser = new TextFieldParser(new StringReader(text))
            {
                TextFieldType = FieldType.Delimited,
                HasFieldsEnclosedInQuotes = true,
                TrimWhiteSpace = true
            };
            parser.SetDelimiters(DetectDelimiter(text));

            while (!parser.EndOfData)
            {
                int line = (int)parser.LineNumber;
                try
                {
                    rows.Add((line, parser.ReadFields()));
                }
                catch (MalformedLineException ex)
                {
                    rows.Add(((int)ex.LineNumber, null)); // reported later as a badly formed row
                }
                if (rows.Count > MaxRows + 50) break;      // far more than allowed; the row limit is reported below
            }
            return rows;
        }

        private static List<(int Line, string[]? Fields)> ReadXlsx(byte[] bytes, EquipmentImportPlan plan)
        {
            XLWorkbook workbook;
            try
            {
                workbook = new XLWorkbook(new MemoryStream(bytes));
            }
            catch (Exception ex)
            {
                throw new InvalidDataException("That Excel file couldn't be opened. It may be damaged or protected with a password. " +
                    "Open it in Excel and save a fresh copy as .xlsx.", ex);
            }

            using (workbook)
            {
                var sheet = workbook.Worksheets.FirstOrDefault(w => w.Name.Equals(EquipmentTemplate.SheetName, StringComparison.OrdinalIgnoreCase))
                            ?? workbook.Worksheets.FirstOrDefault(w => w.Visibility == XLWorksheetVisibility.Visible)
                            ?? workbook.Worksheets.FirstOrDefault();
                if (sheet == null) throw new InvalidDataException("That Excel file has no sheets.");

                if (!sheet.Name.Equals(EquipmentTemplate.SheetName, StringComparison.OrdinalIgnoreCase))
                    plan.FileNotes.Add($"There is no sheet called \"{EquipmentTemplate.SheetName}\", so the first sheet (\"{sheet.Name}\") was read.");

                var lastRow = sheet.LastRowUsed();
                var lastColumn = sheet.LastColumnUsed();
                if (lastRow == null || lastColumn == null)
                    throw new InvalidDataException("The sheet is empty. Use the Template from the Equipment screen as a starting point.");

                int rowCount = lastRow.RowNumber(), columnCount = lastColumn.ColumnNumber();
                var rows = new List<(int, string[]?)>();
                for (int r = 1; r <= rowCount; r++)
                {
                    var fields = new string[columnCount];
                    for (int c = 1; c <= columnCount; c++) fields[c - 1] = CellText(sheet.Cell(r, c));
                    rows.Add((r, fields));
                    if (rows.Count > MaxRows + 50) break;
                }
                return rows;
            }
        }

        /// <summary>The text of a cell. Real Excel dates become yyyy-MM-dd, so they pass the date rule.</summary>
        private static string CellText(IXLCell cell)
        {
            switch (cell.DataType)
            {
                case XLDataType.Blank:
                    return "";
                case XLDataType.DateTime:
                    DateTime d = cell.GetDateTime();
                    return d.TimeOfDay == TimeSpan.Zero
                        ? d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                        : d.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
                case XLDataType.Number:
                    return cell.GetDouble().ToString("0.############", CultureInfo.InvariantCulture);
                case XLDataType.Boolean:
                    return cell.GetBoolean() ? "TRUE" : "FALSE";
                default:
                    return cell.Value.ToString().Trim();
            }
        }

        /// <summary>Reads and checks the whole file without saving anything.</summary>
        public static EquipmentImportPlan Parse(string path)
        {
            if (new FileInfo(path).Length > MaxFileBytes)
                throw new InvalidDataException("That file is larger than 5 MB. Split it into smaller files.");

            var plan = new EquipmentImportPlan { FileName = Path.GetFileName(path) };
            byte[] bytes = ReadAllBytesShared(path);

            if (bytes.Length == 0)
                throw new InvalidDataException("The file is empty. Use the Template from the Equipment screen as a starting point.");
            if (StartsWith(bytes, 0xD0, 0xCF, 0x11, 0xE0))
                throw new InvalidDataException("This is an old Excel file (.xls). In Excel choose File > Save As and pick " +
                    "\"Excel Workbook (*.xlsx)\" or \"CSV UTF-8 (*.csv)\", then import that file.");

            // Decide by what is inside the file, not by its name: .xlsx files start with "PK".
            var raw = StartsWith(bytes, 0x50, 0x4B, 0x03, 0x04) ? ReadXlsx(bytes, plan) : ReadCsv(bytes, plan);

            int headerIndex = raw.FindIndex(r => r.Fields != null && r.Fields.Any(f => !string.IsNullOrWhiteSpace(f)));
            if (headerIndex < 0)
                throw new InvalidDataException("The first row is empty. The first row must hold the column names, such as asset_tag, name and category.");
            string[] header = raw[headerIndex].Fields!;

            var columns = new Dictionary<string, int>();
            var ignored = new List<string>();
            for (int i = 0; i < header.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(header[i])) continue;
                if (Aliases.TryGetValue(Key(header[i]), out string? field) && !columns.ContainsKey(field)) columns[field] = i;
                else ignored.Add(header[i].Trim());
            }

            var missing = new[] { "tag", "name", "category" }.Where(f => !columns.ContainsKey(f)).ToList();
            if (missing.Count > 0)
            {
                string found = string.Join(", ", header.Where(h => !string.IsNullOrWhiteSpace(h)).Select(h => h.Trim()).Take(12));
                throw new InvalidDataException(
                    $"The first row must have these column names: {string.Join(", ", missing.Select(FieldLabel))}.\r\n\r\n" +
                    $"The first row of your file has: {found}.\r\n\r\n" +
                    "Check the spelling, or start from the Template.");
            }
            if (ignored.Count > 0)
                plan.FileNotes.Add("These columns aren't used and were ignored: " + string.Join(", ", ignored) + ".");

            var existingTags = new HashSet<string>(
                Db.Query("SELECT asset_tag FROM equipment").Rows.Cast<System.Data.DataRow>().Select(r => r[0].ToString()!),
                StringComparer.OrdinalIgnoreCase);
            var knownCategories = new HashSet<string>(
                Db.Query("SELECT name FROM categories").Rows.Cast<System.Data.DataRow>().Select(r => r[0].ToString()!),
                StringComparer.OrdinalIgnoreCase);
            var knownLocations = new HashSet<string>(
                Db.Query("SELECT name FROM locations").Rows.Cast<System.Data.DataRow>().Select(r => r[0].ToString()!),
                StringComparer.OrdinalIgnoreCase);
            var tagsInFile = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int index = headerIndex + 1; index < raw.Count; index++)
            {
                var (line, fields) = raw[index];

                if (fields == null)
                {
                    plan.TotalDataRows++;
                    plan.Problems.Add(new ImportProblem(line, "The row is badly formed (check the quotation marks).", new[] { "row" }));
                    continue;
                }
                if (fields.All(string.IsNullOrWhiteSpace)) continue; // blank line

                plan.TotalDataRows++;
                if (plan.TotalDataRows > MaxRows)
                    throw new InvalidDataException($"That file has more than {MaxRows:N0} rows. Split it into smaller files.");

                string Get(string field) =>
                    columns.TryGetValue(field, out int i) && i < fields.Length ? fields[i].Trim() : "";

                var problems = new List<(string Field, string Message)>();
                var row = new EquipmentImportRow
                {
                    Line = line,
                    Tag = Get("tag"), Name = Get("name"), Category = Get("category"), Location = Get("location"),
                    Brand = NullIfEmpty(Get("brand")), Model = NullIfEmpty(Get("model")), Serial = NullIfEmpty(Get("serial")),
                    Supplier = NullIfEmpty(Get("supplier")), Notes = NullIfEmpty(Get("notes"))
                };

                if (row.Tag.Length == 0) problems.Add(("tag", "asset_tag is empty"));
                else if (row.Tag.Length > 40) problems.Add(("text", "asset_tag is longer than 40 characters"));
                if (row.Name.Length == 0) problems.Add(("name", "name is empty"));
                else if (row.Name.Length > 120) problems.Add(("text", "name is longer than 120 characters"));
                if (row.Category.Length == 0) problems.Add(("category", "category is empty"));
                else if (row.Category.Length > 80) problems.Add(("text", "category is longer than 80 characters"));
                if (row.Location.Length > 80) problems.Add(("text", "location is longer than 80 characters"));
                if ((row.Brand?.Length ?? 0) > 80) problems.Add(("text", "brand is longer than 80 characters"));
                if ((row.Model?.Length ?? 0) > 80) problems.Add(("text", "model is longer than 80 characters"));
                if ((row.Serial?.Length ?? 0) > 80) problems.Add(("text", "serial_no is longer than 80 characters"));
                if ((row.Supplier?.Length ?? 0) > 120) problems.Add(("text", "supplier is longer than 120 characters"));

                string status = Get("status");
                if (status.Length > 0)
                {
                    string? match = Statuses.FirstOrDefault(s => string.Equals(s, status, StringComparison.OrdinalIgnoreCase));
                    if (match == null) problems.Add(("status", $"status '{status}' isn't allowed"));
                    else row.Status = match;
                }

                string condition = Get("condition");
                if (condition.Length > 0)
                {
                    string? match = Conditions.FirstOrDefault(c => string.Equals(c, condition, StringComparison.OrdinalIgnoreCase));
                    if (match == null) problems.Add(("condition", $"condition '{condition}' isn't allowed"));
                    else row.Condition = match;
                }

                string qty = Get("quantity");
                if (qty.Length > 0)
                {
                    if (int.TryParse(qty, NumberStyles.Integer, CultureInfo.InvariantCulture, out int q) && q is >= 0 and <= 1_000_000)
                        row.Quantity = q;
                    else problems.Add(("quantity", $"quantity '{qty}' must be a whole number from 0 to 1,000,000"));
                }

                string date = Get("date");
                if (date.Length > 0)
                {
                    if (TryParsePurchaseDate(date, out DateTime parsed, out string why)) row.PurchaseDate = parsed;
                    else problems.Add(("date", $"purchase_date '{date}' {why}"));
                }

                string cost = Get("cost");
                if (cost.Length > 0)
                {
                    if (decimal.TryParse(cost, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal c) && c >= 0 && c < 10_000_000_000m)
                        row.Cost = c;
                    else problems.Add(("cost", $"purchase_cost '{cost}' isn't a plain number"));
                }

                if (row.Tag.Length > 0)
                {
                    if (!tagsInFile.Add(row.Tag)) problems.Add(("tag", $"asset_tag '{row.Tag}' appears more than once in this file"));
                    else if (existingTags.Contains(row.Tag)) problems.Add(("tag", $"asset_tag '{row.Tag}' already exists in the system"));
                }

                if (problems.Count > 0)
                {
                    plan.Problems.Add(new ImportProblem(line, string.Join("; ", problems.Select(p => p.Message)),
                        problems.Select(p => p.Field).Distinct().ToArray()));
                    continue;
                }

                if (!knownCategories.Contains(row.Category)) plan.NewCategories.Add(row.Category);
                if (row.Location.Length > 0 && !knownLocations.Contains(row.Location)) plan.NewLocations.Add(row.Location);
                plan.Rows.Add(row);
            }

            return plan;
        }

        /// <summary>Accepts only a real calendar date in a clear layout. On failure, says what is wrong.</summary>
        public static bool TryParsePurchaseDate(string text, out DateTime date, out string why)
        {
            why = "";
            if (DateTime.TryParseExact(text, DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                date = date.Date;
                if (date < EarliestPurchaseDate) { why = $"is before {EarliestPurchaseDate:yyyy}, so the year is probably wrong"; return false; }
                if (date > DateTime.Today) { why = "is in the future, but a purchase has already happened"; return false; }
                return true;
            }

            date = default;
            if (text.All(c => c == '#'))
                why = "shows #### (the Excel column was too narrow to show the date); widen the column and save again";
            else if (Regex.IsMatch(text, @"^\d{5}(\.\d+)?$"))
                why = "is a number, not a date (Excel's internal date number)";
            else if (Regex.IsMatch(text, @"^\d{1,2}[/.\-]\d{1,2}[/.\-]\d{2,4}$"))
                why = "is ambiguous: it could be month/day or day/month";
            else if (Regex.IsMatch(text, @"^\d{4}[-/]\d{1,2}[-/]\d{1,2}[ T]\d"))
                why = "has a time in it, and only the date is allowed";
            else if (Regex.IsMatch(text, @"^\d{4}[-/]\d{1,2}[-/]\d{1,2}$"))
                why = "isn't a real calendar date (check the month and day)";
            else
                why = "isn't a date";
            return false;
        }

        private static string? NullIfEmpty(string text) => text.Length == 0 ? null : text;

        /// <summary>Saves the good rows. Everything is saved together, or nothing is if something goes wrong.</summary>
        public static int Execute(EquipmentImportPlan plan)
        {
            if (plan.Rows.Count == 0) return 0;

            var categoryIds = ToMap(Db.Query("SELECT id, name FROM categories"));
            var locationIds = ToMap(Db.Query("SELECT id, name FROM locations"));

            Db.RunInTransaction(tx =>
            {
                foreach (string name in plan.NewCategories)
                    if (!categoryIds.ContainsKey(name))
                        categoryIds[name] = (int)tx.Insert("INSERT INTO categories (name) VALUES (@n)", ("@n", name));

                foreach (string name in plan.NewLocations)
                    if (!locationIds.ContainsKey(name))
                        locationIds[name] = (int)tx.Insert("INSERT INTO locations (name) VALUES (@n)", ("@n", name));

                foreach (var row in plan.Rows)
                {
                    object? locationId = row.Location.Length == 0 ? null : locationIds[row.Location];
                    tx.Insert(@"INSERT INTO equipment
                                (asset_tag, name, category_id, location_id, brand, model, serial_no, quantity,
                                 status, item_condition, purchase_date, purchase_cost, supplier, notes)
                                VALUES (@t, @n, @c, @l, @b, @m, @s, @q, @st, @k, @pd, @pc, @su, @no)",
                        ("@t", row.Tag), ("@n", row.Name), ("@c", categoryIds[row.Category]), ("@l", locationId),
                        ("@b", row.Brand), ("@m", row.Model), ("@s", row.Serial), ("@q", row.Quantity),
                        ("@st", row.Status), ("@k", row.Condition), ("@pd", row.PurchaseDate), ("@pc", row.Cost),
                        ("@su", row.Supplier), ("@no", row.Notes));
                }
            });

            Db.Audit("Import", "Equipment", null, $"{plan.Rows.Count} items from {plan.FileName}");
            return plan.Rows.Count;
        }

        private static Dictionary<string, int> ToMap(System.Data.DataTable table)
        {
            var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (System.Data.DataRow r in table.Rows) map[r["name"].ToString()!] = Convert.ToInt32(r["id"]);
            return map;
        }
    }
}

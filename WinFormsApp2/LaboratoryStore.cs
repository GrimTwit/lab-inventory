using System.Data;
using System.Text.RegularExpressions;

namespace WinFormsApp2
{
    /// <summary>
    /// Laboratories and the units in them. A laboratory is also a row in "locations", so its equipment
    /// shows that location everywhere else in the app. Each unit is an ordinary equipment record.
    /// </summary>
    internal static class LaboratoryStore
    {
        /// <summary>The basic equipment of every laboratory and the short code used in its asset tags.</summary>
        public static readonly (string Type, string Code)[] ItemTypes =
        {
            ("Desktop", "PC"), ("Monitor", "MON"), ("Keyboard", "KB"), ("Mouse", "MS")
        };

        public const int MaxUnitsPerAction = 200;
        private static readonly Regex PrefixPattern = new(@"^[A-Z0-9]{2,10}$");

        public static string CodeOf(string type) => ItemTypes.First(t => t.Type == type).Code;

        /// <summary>Every laboratory with how many of each basic item it holds.</summary>
        public static DataTable List() => Db.Query(@"
            SELECT l.id, loc.name, l.tag_prefix, IFNULL(l.description, '') AS description, l.location_id,
                   (SELECT COUNT(*) FROM equipment e JOIN categories c ON c.id = e.category_id WHERE e.location_id = l.location_id AND c.name = 'Desktop')  AS desktops,
                   (SELECT COUNT(*) FROM equipment e JOIN categories c ON c.id = e.category_id WHERE e.location_id = l.location_id AND c.name = 'Monitor')  AS monitors,
                   (SELECT COUNT(*) FROM equipment e JOIN categories c ON c.id = e.category_id WHERE e.location_id = l.location_id AND c.name = 'Keyboard') AS keyboards,
                   (SELECT COUNT(*) FROM equipment e JOIN categories c ON c.id = e.category_id WHERE e.location_id = l.location_id AND c.name = 'Mouse')    AS mice,
                   (SELECT COUNT(*) FROM equipment e WHERE e.location_id = l.location_id) AS total
            FROM laboratories l
            JOIN locations loc ON loc.id = l.location_id
            ORDER BY loc.name");

        /// <summary>Everything stored in one laboratory, optionally only one type.</summary>
        public static DataTable Units(int laboratoryId, string? type = null) => Db.Query(@"
            SELECT e.id, e.asset_tag, c.name AS type, e.status, e.item_condition
            FROM equipment e
            JOIN categories c ON c.id = e.category_id
            JOIN laboratories l ON l.location_id = e.location_id
            WHERE l.id = @lab AND (@t = '' OR c.name = @t)
            ORDER BY c.name, e.asset_tag",
            ("@lab", laboratoryId), ("@t", type ?? ""));

        // ---------- checks ----------
        public static string? NameProblem(string name)
        {
            if (name.Length == 0) return "Type the laboratory name.";
            if (name.Length > 80) return "A laboratory name can be at most 80 characters.";
            return null;
        }

        public static string NormalizePrefix(string prefix) => prefix.Trim().ToUpperInvariant();

        public static string? PrefixProblem(string prefix) =>
            PrefixPattern.IsMatch(NormalizePrefix(prefix))
                ? null
                : "The tag prefix must be 2 to 10 letters or numbers, with no spaces, for example LAB7.";

        // ---------- laboratories ----------
        /// <summary>Adds a laboratory (and its location) together, or neither.</summary>
        public static int Add(string name, string prefix, string? description)
        {
            int id = 0;
            Db.RunInTransaction(tx =>
            {
                long locationId = tx.Insert("INSERT INTO locations (name) VALUES (@n)", ("@n", name));
                id = (int)tx.Insert("INSERT INTO laboratories (location_id, tag_prefix, description) VALUES (@l, @p, @d)",
                    ("@l", locationId), ("@p", NormalizePrefix(prefix)), ("@d", string.IsNullOrWhiteSpace(description) ? null : description.Trim()));
            });
            return id;
        }

        /// <summary>Renames the laboratory and changes its description. The tag prefix stays, so existing tags still make sense.</summary>
        public static void Update(int id, string name, string? description)
        {
            Db.RunInTransaction(tx =>
            {
                tx.Execute("UPDATE locations SET name = @n WHERE id = (SELECT location_id FROM laboratories WHERE id = @id)", ("@n", name), ("@id", id));
                tx.Execute("UPDATE laboratories SET description = @d WHERE id = @id",
                    ("@d", string.IsNullOrWhiteSpace(description) ? null : description.Trim()), ("@id", id));
            });
        }

        /// <summary>Deletes an empty laboratory. Returns null when deleted, or the reason it was kept.</summary>
        public static string? Delete(int id)
        {
            var info = Db.Query("SELECT l.location_id, (SELECT COUNT(*) FROM equipment e WHERE e.location_id = l.location_id) AS units FROM laboratories l WHERE l.id = @id", ("@id", id));
            if (info.Rows.Count == 0) return "That laboratory no longer exists.";

            long units = Convert.ToInt64(info.Rows[0]["units"]);
            if (units > 0)
                return $"This laboratory still has {units:N0} item{(units == 1 ? "" : "s")} in it. Remove or move them first, then delete the laboratory.";

            int locationId = Convert.ToInt32(info.Rows[0]["location_id"]);
            Db.RunInTransaction(tx =>
            {
                tx.Execute("DELETE FROM laboratories WHERE id = @id", ("@id", id));
                tx.Execute("DELETE FROM locations WHERE id = @l", ("@l", locationId));
            });
            return null;
        }

        // ---------- units ----------
        /// <summary>
        /// Adds count new units of one type, with the next free tags, for example LAB1-PC-001, LAB1-PC-002.
        /// Returns the first and last tag created.
        /// </summary>
        public static (string First, string Last) AddUnits(int laboratoryId, string type, int count)
        {
            if (count < 1 || count > MaxUnitsPerAction)
                throw new ArgumentOutOfRangeException(nameof(count), $"Add between 1 and {MaxUnitsPerAction} units at a time.");

            var lab = Db.Query("SELECT l.location_id, l.tag_prefix FROM laboratories l WHERE l.id = @id", ("@id", laboratoryId));
            if (lab.Rows.Count == 0) throw new InvalidOperationException("That laboratory no longer exists.");
            int locationId = Convert.ToInt32(lab.Rows[0]["location_id"]);
            string prefix = lab.Rows[0]["tag_prefix"].ToString()!;
            string stem = $"{prefix}-{CodeOf(type)}-";

            string first = "", last = "";
            Db.RunInTransaction(tx =>
            {
                // the category is created if somebody deleted it
                tx.Execute("INSERT INTO categories (name) SELECT @t FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM categories WHERE name = @t)", ("@t", type));
                // next number = highest number already used with this stem, plus one
                var existing = Db.Query("SELECT asset_tag FROM equipment WHERE asset_tag LIKE @like", ("@like", stem + "%"));
                int next = 1;
                foreach (DataRow r in existing.Rows)
                {
                    string tag = r[0].ToString()!;
                    if (int.TryParse(tag[stem.Length..], out int n) && n >= next) next = n + 1;
                }

                for (int i = 0; i < count; i++)
                {
                    int number = next + i;
                    string tag = $"{stem}{number:000}";
                    if (i == 0) first = tag;
                    last = tag;
                    tx.Insert(@"INSERT INTO equipment (asset_tag, name, category_id, location_id, status, item_condition)
                                VALUES (@t, @n, (SELECT id FROM categories WHERE name = @type), @l, 'Available', 'Good')",
                        ("@t", tag), ("@n", $"{type} {number:000}"), ("@type", type), ("@l", locationId));
                }
            });
            return (first, last);
        }

        // ---------- moving units ----------
        /// <summary>How many units of each basic type in a laboratory are free to move (not borrowed, not disposed).</summary>
        public static Dictionary<string, int> MovableCounts(int laboratoryId)
        {
            var result = ItemTypes.ToDictionary(t => t.Type, t => 0);
            var rows = Db.Query(@"
                SELECT c.name, COUNT(*) AS n
                FROM equipment e
                JOIN categories c ON c.id = e.category_id
                JOIN laboratories l ON l.location_id = e.location_id
                WHERE l.id = @lab AND e.status NOT IN ('Borrowed', 'Disposed')
                  AND NOT EXISTS (SELECT 1 FROM borrow_records b WHERE b.equipment_id = e.id AND b.returned_at IS NULL)
                GROUP BY c.name", ("@lab", laboratoryId));
            foreach (DataRow r in rows.Rows)
                if (result.ContainsKey(r["name"].ToString()!)) result[r["name"].ToString()!] = Convert.ToInt32(r["n"]);
            return result;
        }

        /// <summary>Every basic unit in a laboratory that is free to move, by tag.</summary>
        public static DataTable MovableUnits(int laboratoryId) => Db.Query(@"
            SELECT e.id, e.asset_tag, c.name AS type
            FROM equipment e
            JOIN categories c ON c.id = e.category_id
            JOIN laboratories l ON l.location_id = e.location_id
            WHERE l.id = @lab AND c.name IN ('Desktop', 'Monitor', 'Keyboard', 'Mouse')
              AND e.status NOT IN ('Borrowed', 'Disposed')
              AND NOT EXISTS (SELECT 1 FROM borrow_records b WHERE b.equipment_id = e.id AND b.returned_at IS NULL)
            ORDER BY FIELD(c.name, 'Desktop', 'Monitor', 'Keyboard', 'Mouse'), e.asset_tag",
            ("@lab", laboratoryId));

        /// <summary>The ids of the first count movable units of one type in a laboratory (lowest tags first).</summary>
        public static List<int> PickMovable(int laboratoryId, string type, int count)
        {
            var rows = Db.Query(@"
                SELECT e.id
                FROM equipment e
                JOIN categories c ON c.id = e.category_id
                JOIN laboratories l ON l.location_id = e.location_id
                WHERE l.id = @lab AND c.name = @t AND e.status NOT IN ('Borrowed', 'Disposed')
                  AND NOT EXISTS (SELECT 1 FROM borrow_records b WHERE b.equipment_id = e.id AND b.returned_at IS NULL)
                ORDER BY e.asset_tag
                LIMIT @n", ("@lab", laboratoryId), ("@t", type), ("@n", count));
            return rows.AsEnumerable().Select(r => Convert.ToInt32(r["id"])).ToList();
        }

        /// <summary>Every location a unit can be moved to.</summary>
        public static DataTable Locations() => Db.Query("SELECT id, name FROM locations ORDER BY name");

        /// <summary>
        /// Moves units to another location and records each move. Nothing is moved if any unit can't be:
        /// borrowed units stay put, and a unit already in that place is refused. Returns null when moved, or the reason.
        /// </summary>
        public static string? MoveUnits(IReadOnlyList<int> equipmentIds, int toLocationId, string? reason)
        {
            if (equipmentIds.Count == 0) return "Pick at least one unit.";
            var ids = string.Join(",", equipmentIds.Select(i => (int)i));
            var rows = Db.Query($@"
                SELECT e.asset_tag, e.location_id, e.status,
                       (SELECT COUNT(*) FROM borrow_records b WHERE b.equipment_id = e.id AND b.returned_at IS NULL) AS open_loans
                FROM equipment e WHERE e.id IN ({ids})");
            if (rows.Rows.Count != equipmentIds.Count) return "One of the selected units no longer exists. Reload the list and try again.";

            var borrowed = rows.AsEnumerable().Where(r => r["status"].ToString() == "Borrowed" || Convert.ToInt64(r["open_loans"]) > 0)
                .Select(r => r["asset_tag"].ToString()).ToList();
            if (borrowed.Count > 0)
                return $"Borrowed units can't be moved. Return them first: {string.Join(", ", borrowed.Take(5))}{(borrowed.Count > 5 ? ", ..." : "")}.";

            var same = rows.AsEnumerable().Where(r => r["location_id"] != DBNull.Value && Convert.ToInt32(r["location_id"]) == toLocationId)
                .Select(r => r["asset_tag"].ToString()).ToList();
            if (same.Count > 0)
                return $"Already in that place: {string.Join(", ", same.Take(5))}{(same.Count > 5 ? ", ..." : "")}.";

            string? note = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
            Db.RunInTransaction(tx =>
            {
                foreach (int id in equipmentIds)
                {
                    tx.Execute(@"INSERT INTO unit_moves (equipment_id, from_location_id, to_location_id, moved_by, reason)
                                 SELECT id, location_id, @to, @by, @r FROM equipment WHERE id = @id",
                        ("@to", toLocationId), ("@by", Session.UserId), ("@r", note), ("@id", id));
                    tx.Execute("UPDATE equipment SET location_id = @to WHERE id = @id", ("@to", toLocationId), ("@id", id));
                }
            });
            return null;
        }

        /// <summary>Moves of one unit (equipmentId) or everything that came into or left one location (locationId).</summary>
        public static DataTable MoveHistory(int? equipmentId, int? locationId) => Db.Query(@"
            SELECT m.moved_at, e.asset_tag, IFNULL(f.name, '(none)') AS from_name, t.name AS to_name,
                   u.full_name AS moved_by, IFNULL(m.reason, '') AS reason
            FROM unit_moves m
            JOIN equipment e ON e.id = m.equipment_id
            LEFT JOIN locations f ON f.id = m.from_location_id
            JOIN locations t ON t.id = m.to_location_id
            JOIN users u ON u.id = m.moved_by
            WHERE (@e IS NOT NULL AND m.equipment_id = @e) OR (@e IS NULL AND (m.from_location_id = @l OR m.to_location_id = @l))
            ORDER BY m.moved_at DESC, m.id DESC",
            ("@e", equipmentId), ("@l", locationId));

        public static void UpdateUnit(int equipmentId, string status, string condition) =>
            Db.Execute("UPDATE equipment SET status = @s, item_condition = @k WHERE id = @id",
                ("@s", status), ("@k", condition), ("@id", equipmentId));

        /// <summary>Removes one unit. Returns null when removed, or the reason it was kept.</summary>
        public static string? DeleteUnit(int equipmentId)
        {
            try
            {
                int n = Db.Execute("DELETE FROM equipment WHERE id = @id", ("@id", equipmentId));
                return n == 1 ? null : "That item no longer exists.";
            }
            catch (MySqlConnector.MySqlException ex) when (ex.ErrorCode is MySqlConnector.MySqlErrorCode.RowIsReferenced or MySqlConnector.MySqlErrorCode.RowIsReferenced2)
            {
                return "This item has loan, maintenance or transfer history, so it can't be deleted. Set its status to Disposed instead.";
            }
        }
    }
}

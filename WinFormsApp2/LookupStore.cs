using System.Data;

namespace WinFormsApp2
{
    internal enum LookupKind { Category, Location }

    /// <summary>Add, rename and delete for the category and location lists.</summary>
    internal static class LookupStore
    {
        public const int MaxNameLength = 80;

        // Table and column names come from this fixed code, never from user input.
        private static string Table(LookupKind kind) => kind == LookupKind.Category ? "categories" : "locations";
        private static string ForeignKey(LookupKind kind) => kind == LookupKind.Category ? "category_id" : "location_id";
        public static string Word(LookupKind kind) => kind == LookupKind.Category ? "category" : "location";

        /// <summary>Every item with how many pieces of equipment use it.</summary>
        public static DataTable List(LookupKind kind) => Db.Query($@"
            SELECT t.id, t.name, (SELECT COUNT(*) FROM equipment e WHERE e.{ForeignKey(kind)} = t.id) AS used
            FROM {Table(kind)} t
            ORDER BY t.name");

        /// <summary>Returns a message if the name isn't acceptable, or null if it is.</summary>
        public static string? NameProblem(LookupKind kind, string name)
        {
            if (name.Length == 0) return $"Type a {Word(kind)} name first.";
            if (name.Length > MaxNameLength) return $"A {Word(kind)} name can be at most {MaxNameLength} characters.";
            return null;
        }

        public static long Add(LookupKind kind, string name) =>
            Db.Insert($"INSERT INTO {Table(kind)} (name) VALUES (@n)", ("@n", name));

        public static void Rename(LookupKind kind, int id, string name) =>
            Db.Execute($"UPDATE {Table(kind)} SET name = @n WHERE id = @id", ("@n", name), ("@id", id));

        /// <summary>
        /// Deletes the item only if no equipment uses it. Returns null when deleted, or the reason it was kept.
        /// The check and the delete happen in one statement, so nothing can slip in between.
        /// </summary>
        public static string? Delete(LookupKind kind, int id)
        {
            int deleted = Db.Execute($@"
                DELETE FROM {Table(kind)}
                WHERE id = @id AND NOT EXISTS (SELECT 1 FROM equipment WHERE {ForeignKey(kind)} = @id)",
                ("@id", id));
            if (deleted == 1) return null;

            long used = Convert.ToInt64(Db.Scalar($"SELECT COUNT(*) FROM equipment WHERE {ForeignKey(kind)} = @id", ("@id", id)) ?? 0);
            return used > 0
                ? $"{used:N0} item{(used == 1 ? " uses" : "s use")} this {Word(kind)}. Change {(used == 1 ? "it" : "them")} to another {Word(kind)} first, then delete."
                : $"That {Word(kind)} no longer exists.";
        }
    }
}

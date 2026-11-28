using System.Data;

namespace WinFormsApp2
{
    /// <summary>
    /// Units that leave for another institute. A transferred unit keeps its record (status Transferred, no location)
    /// together with who sent it, where it went, and the supporting document.
    /// </summary>
    internal static class TransferStore
    {
        public static readonly string[] DocumentExtensions = { ".pdf", ".png", ".jpg", ".jpeg" };
        private const long PreferredMaxBytes = 8 * 1024 * 1024;

        /// <summary>The biggest document the database will accept.</summary>
        public static long MaxDocumentBytes()
        {
            long packet = Convert.ToInt64(Db.Scalar("SELECT @@max_allowed_packet") ?? 1048576L);
            return Math.Max(0, Math.Min(PreferredMaxBytes, packet - 64 * 1024));
        }

        public static string? DocumentProblem(string path)
        {
            if (!File.Exists(path)) return "That document file can't be found.";
            if (!DocumentExtensions.Contains(Path.GetExtension(path).ToLowerInvariant()))
                return "Attach a PDF or an image (PNG or JPG).";
            long max = MaxDocumentBytes();
            long size = new FileInfo(path).Length;
            if (size > max)
                return $"The document is {size / 1048576.0:0.0} MB, but the database accepts up to {max / 1048576.0:0.0} MB. Use a smaller file.";
            return null;
        }

        private static string MimeOf(string path) => Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".pdf" => "application/pdf",
            ".png" => "image/png",
            _ => "image/jpeg"
        };

        /// <summary>Sends units to another institute. Admin only. Returns null when done, or the reason it wasn't.</summary>
        public static string? TransferOut(IReadOnlyList<int> equipmentIds, string institute, DateTime date,
            string? reference, string? reason, string? documentPath, out int transferId)
        {
            transferId = 0;
            if (!Session.IsAdmin) return "Only an Admin can transfer equipment to another institute.";
            institute = institute.Trim();
            if (institute.Length == 0) return "Type the name of the institute the equipment is going to.";
            if (institute.Length > 120) return "The institute name can be at most 120 characters.";
            if (equipmentIds.Count == 0) return "Pick at least one unit.";

            byte[]? data = null; string? docName = null, docType = null;
            if (!string.IsNullOrWhiteSpace(documentPath))
            {
                string? problem = DocumentProblem(documentPath);
                if (problem != null) return problem;
                data = File.ReadAllBytes(documentPath);
                docName = Path.GetFileName(documentPath);
                docType = MimeOf(documentPath);
            }

            var ids = string.Join(",", equipmentIds.Select(i => (int)i));
            var rows = Db.Query($@"
                SELECT e.asset_tag, e.status,
                       (SELECT COUNT(*) FROM borrow_records b WHERE b.equipment_id = e.id AND b.returned_at IS NULL) AS open_loans
                FROM equipment e WHERE e.id IN ({ids})");
            if (rows.Rows.Count != equipmentIds.Count) return "One of the selected units no longer exists. Reload the list and try again.";

            var blocked = rows.AsEnumerable()
                .Where(r => r["status"].ToString() is "Borrowed" or "Disposed" or "Transferred" || Convert.ToInt64(r["open_loans"]) > 0)
                .Select(r => r["asset_tag"].ToString()).ToList();
            if (blocked.Count > 0)
                return $"These can't be transferred (borrowed, disposed or already transferred): {string.Join(", ", blocked.Take(5))}{(blocked.Count > 5 ? ", ..." : "")}.";

            int newId = 0;
            Db.RunInTransaction(tx =>
            {
                newId = (int)tx.Insert(@"INSERT INTO transfers (institute, transfer_date, reference, reason, transferred_by, doc_name, doc_type, doc_data)
                                         VALUES (@i, @d, @r, @w, @u, @dn, @dt, @dd)",
                    ("@i", institute), ("@d", date.Date), ("@r", Clean(reference)), ("@w", Clean(reason)), ("@u", Session.UserId),
                    ("@dn", docName), ("@dt", docType), ("@dd", data));
                foreach (int id in equipmentIds)
                {
                    tx.Execute("INSERT INTO transfer_units (transfer_id, equipment_id, from_location_id) SELECT @t, id, location_id FROM equipment WHERE id = @id",
                        ("@t", newId), ("@id", id));
                    tx.Execute("UPDATE equipment SET status = 'Transferred', location_id = NULL WHERE id = @id", ("@id", id));
                }
            });
            transferId = newId;
            return null;
        }

        private static string? Clean(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

        /// <summary>Every transfer, newest first, with how many units are still away.</summary>
        public static DataTable List() => Db.Query(@"
            SELECT t.id, t.transfer_date, t.institute, IFNULL(t.reference, '') AS reference, IFNULL(t.reason, '') AS reason,
                   u.full_name AS by_name, IFNULL(t.doc_name, '') AS doc_name,
                   (SELECT COUNT(*) FROM transfer_units x WHERE x.transfer_id = t.id) AS units,
                   (SELECT COUNT(*) FROM transfer_units x WHERE x.transfer_id = t.id AND x.returned_at IS NULL) AS still_out
            FROM transfers t
            JOIN users u ON u.id = t.transferred_by
            ORDER BY t.transfer_date DESC, t.id DESC");

        /// <summary>The units of one transfer.</summary>
        public static DataTable Units(int transferId) => Db.Query(@"
            SELECT x.id, e.asset_tag, c.name AS type, IFNULL(f.name, '(none)') AS from_name, x.returned_at,
                   IFNULL(r.name, '') AS returned_to
            FROM transfer_units x
            JOIN equipment e ON e.id = x.equipment_id
            JOIN categories c ON c.id = e.category_id
            LEFT JOIN locations f ON f.id = x.from_location_id
            LEFT JOIN locations r ON r.id = x.returned_to_location_id
            WHERE x.transfer_id = @t
            ORDER BY e.asset_tag", ("@t", transferId));

        /// <summary>The attached document of a transfer, or null when there is none.</summary>
        public static (string Name, byte[] Data)? Document(int transferId)
        {
            var row = Db.Query("SELECT doc_name, doc_data FROM transfers WHERE id = @t", ("@t", transferId));
            if (row.Rows.Count == 0 || row.Rows[0]["doc_data"] is DBNull) return null;
            return (row.Rows[0]["doc_name"].ToString() ?? "document", (byte[])row.Rows[0]["doc_data"]);
        }

        /// <summary>Brings transferred units back into a location. Admin only. Returns null when done, or the reason.</summary>
        public static string? ReceiveBack(IReadOnlyList<int> transferUnitIds, int toLocationId, string? note)
        {
            if (!Session.IsAdmin) return "Only an Admin can receive equipment back.";
            if (transferUnitIds.Count == 0) return "Pick at least one unit.";
            var ids = string.Join(",", transferUnitIds.Select(i => (int)i));
            var rows = Db.Query($@"
                SELECT x.id, x.equipment_id, x.returned_at, e.asset_tag, t.institute
                FROM transfer_units x JOIN equipment e ON e.id = x.equipment_id JOIN transfers t ON t.id = x.transfer_id
                WHERE x.id IN ({ids})");
            if (rows.Rows.Count != transferUnitIds.Count) return "One of the selected units no longer exists. Reload and try again.";
            var already = rows.AsEnumerable().Where(r => r["returned_at"] != DBNull.Value).Select(r => r["asset_tag"].ToString()).ToList();
            if (already.Count > 0) return $"Already received back: {string.Join(", ", already.Take(5))}.";

            Db.RunInTransaction(tx =>
            {
                foreach (DataRow r in rows.Rows)
                {
                    int unitRow = Convert.ToInt32(r["id"]), equipmentId = Convert.ToInt32(r["equipment_id"]);
                    tx.Execute("UPDATE transfer_units SET returned_at = NOW(), returned_to_location_id = @l WHERE id = @id",
                        ("@l", toLocationId), ("@id", unitRow));
                    tx.Execute("UPDATE equipment SET status = 'Available', location_id = @l WHERE id = @e", ("@l", toLocationId), ("@e", equipmentId));
                    tx.Execute("INSERT INTO unit_moves (equipment_id, from_location_id, to_location_id, moved_by, reason) VALUES (@e, NULL, @l, @u, @w)",
                        ("@e", equipmentId), ("@l", toLocationId), ("@u", Session.UserId),
                        ("@w", Clean(note) ?? $"Received back from {r["institute"]}"));
                }
            });
            return null;
        }
    }
}

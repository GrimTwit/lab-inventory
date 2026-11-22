using System.Data;
using System.Text.Json;
using MySqlConnector;

namespace WinFormsApp2
{
    /// <summary>Small helper around MySQL. Connection settings come from dbsettings.json next to the app.</summary>
    internal static class Db
    {
        private static string? _connectionString;

        private static string ConnectionString
        {
            get
            {
                if (_connectionString != null) return _connectionString;

                string path = Path.Combine(AppContext.BaseDirectory, "dbsettings.json");
                if (!File.Exists(path))
                    throw new FileNotFoundException("dbsettings.json is missing next to the application.", path);

                using var doc = JsonDocument.Parse(File.ReadAllText(path));
                var root = doc.RootElement;
                _connectionString = new MySqlConnectionStringBuilder
                {
                    Server = root.GetProperty("Server").GetString(),
                    Port = root.GetProperty("Port").GetUInt32(),
                    Database = root.GetProperty("Database").GetString(),
                    UserID = root.GetProperty("User").GetString(),
                    Password = root.GetProperty("Password").GetString(),
                    ConnectionTimeout = 5
                }.ConnectionString;
                return _connectionString;
            }
        }

        public static MySqlConnection Open()
        {
            var conn = new MySqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        private static MySqlCommand Command(MySqlConnection conn, string sql, (string Name, object? Value)[] args, MySqlTransaction? tx = null)
        {
            var cmd = new MySqlCommand(sql, conn, tx);
            foreach (var (name, value) in args)
                cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
            return cmd;
        }

        /// <summary>Runs a SELECT and returns the rows.</summary>
        public static DataTable Query(string sql, params (string Name, object? Value)[] args)
        {
            using var conn = Open();
            using var cmd = Command(conn, sql, args);
            using var reader = cmd.ExecuteReader();
            var table = new DataTable();
            table.Load(reader);
            return table;
        }

        /// <summary>Runs an INSERT/UPDATE/DELETE and returns the number of rows changed.</summary>
        public static int Execute(string sql, params (string Name, object? Value)[] args)
        {
            using var conn = Open();
            using var cmd = Command(conn, sql, args);
            return cmd.ExecuteNonQuery();
        }

        /// <summary>Runs an INSERT and returns the new row's id.</summary>
        public static long Insert(string sql, params (string Name, object? Value)[] args)
        {
            using var conn = Open();
            using var cmd = Command(conn, sql, args);
            cmd.ExecuteNonQuery();
            return cmd.LastInsertedId;
        }

        public static object? Scalar(string sql, params (string Name, object? Value)[] args)
        {
            using var conn = Open();
            using var cmd = Command(conn, sql, args);
            var result = cmd.ExecuteScalar();
            return result is DBNull ? null : result;
        }

        /// <summary>Runs several statements as one all-or-nothing unit.</summary>
        public static void InTransaction(Action<Func<string, (string Name, object? Value)[], int>> work)
        {
            using var conn = Open();
            using var tx = conn.BeginTransaction();
            try
            {
                work((sql, args) =>
                {
                    using var cmd = Command(conn, sql, args, tx);
                    return cmd.ExecuteNonQuery();
                });
                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        /// <summary>Statements run inside one all-or-nothing transaction (see <see cref="RunInTransaction"/>).</summary>
        public sealed class Tx
        {
            private readonly MySqlConnection _conn;
            private readonly MySqlTransaction _tx;

            internal Tx(MySqlConnection conn, MySqlTransaction tx)
            {
                _conn = conn;
                _tx = tx;
            }

            public int Execute(string sql, params (string Name, object? Value)[] args)
            {
                using var cmd = Command(_conn, sql, args, _tx);
                return cmd.ExecuteNonQuery();
            }

            /// <summary>Runs an INSERT and returns the new row's id.</summary>
            public long Insert(string sql, params (string Name, object? Value)[] args)
            {
                using var cmd = Command(_conn, sql, args, _tx);
                cmd.ExecuteNonQuery();
                return cmd.LastInsertedId;
            }
        }

        /// <summary>Runs the work as one unit: everything is saved, or nothing is.</summary>
        public static void RunInTransaction(Action<Tx> work)
        {
            using var conn = Open();
            using var tx = conn.BeginTransaction();
            try
            {
                work(new Tx(conn, tx));
                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        /// <summary>Records who did what, for accountability.</summary>
        public static void Audit(string action, string entity, long? entityId, string details)
        {
            if (Session.UserId == 0) return;
            AuditAs(Session.UserId, action, entity, entityId, details);
        }

        /// <summary>Records an action for a specific user (used when nobody is signed in yet, such as sign-up).</summary>
        public static void AuditAs(long userId, string action, string entity, long? entityId, string details)
        {
            Execute("INSERT INTO audit_log (user_id, action, entity, entity_id, details) VALUES (@u, @a, @e, @i, @d)",
                ("@u", userId), ("@a", action), ("@e", entity), ("@i", entityId), ("@d", details));
        }

        /// <summary>Turns a database error into a message a person can act on.</summary>
        public static string Friendly(Exception ex)
        {
            if (ex is MySqlException my)
            {
                return my.ErrorCode switch
                {
                    MySqlErrorCode.DuplicateKeyEntry => "That value already exists. Use a different one.",
                    MySqlErrorCode.RowIsReferenced2 or MySqlErrorCode.RowIsReferenced =>
                        "This record is used by other records (for example loan history), so it can't be deleted.",
                    MySqlErrorCode.UnableToConnectToHost or MySqlErrorCode.ConnectionCountError =>
                        "Can't reach the database. Start MySQL in the XAMPP Control Panel and try again.",
                    _ => "Database error: " + my.Message
                };
            }
            if (ex is TimeoutException || ex.InnerException is System.Net.Sockets.SocketException)
                return "Can't reach the database. Start MySQL in the XAMPP Control Panel and try again.";
            return ex.Message;
        }
    }
}

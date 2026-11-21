namespace WinFormsApp2
{
    /// <summary>Who is signed in right now.</summary>
    internal static class Session
    {
        public static int UserId { get; private set; }
        public static string Username { get; private set; } = "";
        public static string FullName { get; private set; } = "";
        public static string Role { get; private set; } = "";

        public static bool IsAdmin => Role == "Admin";

        public static void SignIn(int id, string username, string fullName, string role)
        {
            UserId = id;
            Username = username;
            FullName = fullName;
            Role = role;
        }

        public static void Clear()
        {
            UserId = 0;
            Username = FullName = Role = "";
        }
    }
}

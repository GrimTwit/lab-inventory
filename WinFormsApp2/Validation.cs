namespace WinFormsApp2
{
    /// <summary>Input rules for passwords set from the Users screen.</summary>
    internal static class Validation
    {
        public const int MinPasswordLength = 8;

        /// <summary>Returns a message if the password isn't acceptable, or null if it is.</summary>
        public static string? PasswordProblem(string password, string confirm, string username)
        {
            if (password.Length < MinPasswordLength)
                return $"The password must be at least {MinPasswordLength} characters.";
            if (password != confirm)
                return "The two passwords don't match.";
            if (username.Length > 0 && password.Equals(username, StringComparison.OrdinalIgnoreCase))
                return "The password can't be the same as the username.";
            return null;
        }
    }
}

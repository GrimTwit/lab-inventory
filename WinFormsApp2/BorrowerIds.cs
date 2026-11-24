using System.Text.RegularExpressions;

namespace WinFormsApp2
{
    /// <summary>
    /// The ID format for each kind of borrower:
    /// Student = SD-(school number), Teacher = TCH-(number), Staff = ADM-(number).
    /// </summary>
    internal static class BorrowerIds
    {
        public static readonly string[] AllPrefixes = { "SD-", "TCH-", "ADM-" };

        public static string Prefix(string type) => type switch
        {
            "Student" => "SD-",
            "Teacher" => "TCH-",
            _ => "ADM-"
        };

        public static string Example(string type) => type switch
        {
            "Student" => "SD-2025-0101",
            "Teacher" => "TCH-1001",
            _ => "ADM-2001"
        };

        // After the prefix: a student's school number may contain dashes (2025-0101); the others are plain numbers.
        private static Regex Pattern(string type) => type switch
        {
            "Student" => new Regex(@"^SD-\d[\d-]{2,17}$"),
            "Teacher" => new Regex(@"^TCH-\d{2,12}$"),
            _ => new Regex(@"^ADM-\d{2,12}$")
        };

        /// <summary>Trims and upper-cases, so "sd-2025-0101 " is saved as "SD-2025-0101".</summary>
        public static string Normalize(string id) => id.Trim().ToUpperInvariant();

        /// <summary>Returns a message if the ID doesn't fit the borrower's type, or null if it does.</summary>
        public static string? Problem(string type, string id)
        {
            if (Pattern(type).IsMatch(Normalize(id))) return null;

            string what = type == "Student" ? "the school number" : "a number";
            return $"A {type} ID must be {Prefix(type)} followed by {what}, for example {Example(type)}.";
        }
    }
}

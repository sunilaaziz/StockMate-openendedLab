namespace StockMateUI.Helpers
{
    public static class Session
    {
        public static string Username { get; private set; } = "";
        public static string Role { get; private set; } = "";
        public static string Name { get; private set; } = "";
        public static bool IsAdmin => Role == "Admin";

        public static void Set(string username, string role, string name)
        {
            Username = username;
            Role = role;
            Name = name;
        }

        public static void Clear()
        {
            Username = "";
            Role = "";
            Name = "";
        }
    }
}

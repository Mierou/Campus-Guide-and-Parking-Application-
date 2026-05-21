namespace Campus_Guide_Menu
{
    internal static class Session
    {
        public static User CurrentUser { get; set; }

        // Convenience shortcuts used throughout the project
        public static string Role     => CurrentUser?.Role     ?? "";
        public static string FullName => CurrentUser?.FullName ?? "";
        public static int    UserID   => CurrentUser?.UserID   ?? -1;

        public static void Clear() => CurrentUser = null;
    }
}

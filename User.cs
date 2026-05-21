namespace Campus_Guide_Menu
{
    internal class User
    {
        public int    UserID   { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Role     { get; set; }  // "Admin" or "User"
    }
}

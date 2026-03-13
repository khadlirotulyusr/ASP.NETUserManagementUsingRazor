namespace UserManagementUsingRazor.Models
{
    public class UserModel
    {
        public int UserID { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Firstname { get; set; } = string.Empty;
        public string? Lastname { get; set; } = string.Empty;
        public string Password { get; set; }
        public bool IsActive { get; set; }
    }

    public class UserUpdateRequestDTO
    {
        public int UserID { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Firstname { get; set; } = string.Empty;
        public string? Lastname { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }

    public class UserLoginRequestDTO
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}

namespace EduBridge_WAPP.Models.Auth
{
    public class User
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public string? Bio { get; set; }
        public string? ProfilePhoto { get; set; }
        public bool EmailNotifications { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;

        // Navigation
        public Role? Role { get; set; }
    }
}

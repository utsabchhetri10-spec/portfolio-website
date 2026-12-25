namespace EduBridge_WAPP.Models.Auth
{
    public class UserSession
    {
        public int UserSessionId { get; set; }
        public int UserId { get; set; }
        public string SessionToken { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime ExpiresAt { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation
        public User? User { get; set; }
    }
}

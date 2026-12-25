namespace EduBridge_WAPP.Models.Admin
{
    public class AdminLog
    {
        public int AdminLogId { get; set; }
        public int AdminUserId { get; set; }
        public string Action { get; set; } = string.Empty;
        public string? Details { get; set; }
        public DateTime LoggedAt { get; set; } = DateTime.Now;
    }
}

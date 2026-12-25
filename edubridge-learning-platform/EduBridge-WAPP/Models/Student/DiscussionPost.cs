namespace EduBridge_WAPP.Models.Student
{
    public class DiscussionPost
    {
        public int DiscussionPostId { get; set; }
        public int DiscussionThreadId { get; set; }
        public int UserId { get; set; }
        public string Body { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}

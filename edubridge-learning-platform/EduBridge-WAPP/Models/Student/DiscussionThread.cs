namespace EduBridge_WAPP.Models.Student
{
    public class DiscussionThread
    {
        public int DiscussionThreadId { get; set; }
        public int CourseId { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
    }
}

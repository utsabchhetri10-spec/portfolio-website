namespace EduBridge_WAPP.Models.Educator
{
    public class Assignment
    {
        public int AssignmentId { get; set; }
        public int CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime Deadline { get; set; }
        public int TotalMarks { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}

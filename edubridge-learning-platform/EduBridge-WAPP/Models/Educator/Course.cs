namespace EduBridge_WAPP.Models.Educator
{
    public class Course
    {
        public int CourseId { get; set; }
        public int EducatorId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = "Draft"; // Draft, Published
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
    }
}

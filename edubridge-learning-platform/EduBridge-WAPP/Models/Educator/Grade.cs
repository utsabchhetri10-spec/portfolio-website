namespace EduBridge_WAPP.Models.Educator
{
    public class Grade
    {
        public int GradeId { get; set; }
        public int AssignmentSubmissionId { get; set; }
        public int EducatorId { get; set; }
        public int MarksAwarded { get; set; }
        public string? Feedback { get; set; }
        public DateTime GradedAt { get; set; } = DateTime.Now;
    }
}

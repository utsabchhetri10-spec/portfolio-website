namespace EduBridge_WAPP.Models.Student
{
    public class AssignmentSubmission
    {
        public int AssignmentSubmissionId { get; set; }
        public int AssignmentId { get; set; }
        public int UserId { get; set; }
        public string? SubmissionFile { get; set; }  // Relative path e.g. /uploads/submissions/file.pdf
        public string? Comments { get; set; }
        public DateTime SubmittedAt { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Submitted"; // Submitted, Graded, Late
    }
}

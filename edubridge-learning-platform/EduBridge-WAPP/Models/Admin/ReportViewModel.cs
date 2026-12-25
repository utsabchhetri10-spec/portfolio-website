namespace EduBridge_WAPP.Models.Admin
{
    // Holds the numbers shown on the Reports and Statistics page
    public class ReportViewModel
    {
        public Dictionary<string, int> UsersByRole { get; set; } = new();
        public Dictionary<string, int> CoursesByStatus { get; set; } = new();
        public Dictionary<string, int> SubmissionsByStatus { get; set; } = new();
        public int TotalEnrolments { get; set; }
        public int TotalQuizAttempts { get; set; }
        public int TotalThreads { get; set; }
        public int TotalAdminActions { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;
using EduBridge_WAPP.Models.Educator;
using EduBridge_WAPP.Models.Student;

namespace EduBridge_WAPP.Models.Student
{
    public class StudentDashboardViewModel
    {
        public string StudentName { get; set; } = string.Empty;
        public List<EnrolmentCourseVm> EnrolledCourses { get; set; } = new();
        public List<Assignment> UpcomingAssignments { get; set; } = new();
        public List<EduBridge_WAPP.Models.Educator.Quiz> AvailableQuizzes { get; set; } = new();
        public List<DiscussionThread> RecentThreads { get; set; } = new();
        public Dictionary<int, string> CourseTitles { get; set; } = new();
    }

    public class EnrolmentCourseVm
    {
        public int EnrolmentId { get; set; }
        public int CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime EnrolmentDate { get; set; }
        public string Status { get; set; } = "Active";
    }

    public class CourseDetailsViewModel
    {
        public Course Course { get; set; } = new();
        public bool IsEnrolled { get; set; }
        public int EnrolledCount { get; set; }
    }

    public class AssignmentSubmissionInputModel
    {
        [Required] public int AssignmentId { get; set; }
        public string AssignmentTitle { get; set; } = string.Empty;
        public int CourseId { get; set; }
        [Required(ErrorMessage = "Please select a file to upload.")]
        public IFormFile? SubmissionFile { get; set; }
        [StringLength(500)] public string? Comments { get; set; }
    }

    public class QuizAttemptInputModel
    {
        public int QuizId { get; set; }
        public string QuizTitle { get; set; } = string.Empty;
        public int TimeLimitMinutes { get; set; }
        public List<QuizQuestion> Questions { get; set; } = new();
        public Dictionary<int, string> Answers { get; set; } = new();
    }

    public class DiscussionInputModel
    {
        [Required] public int CourseId { get; set; }
        [Required, StringLength(255)] public string Title { get; set; } = string.Empty;
        [Required, StringLength(2000)] public string Body { get; set; } = string.Empty;
    }

    public class DiscussionReplyInputModel
    {
        [Required] public int DiscussionThreadId { get; set; }
        [Required, StringLength(2000)] public string Body { get; set; } = string.Empty;
    }
}

using System.ComponentModel.DataAnnotations;
using EduBridge_WAPP.Models.Auth;
using EduBridge_WAPP.Models.Educator;
using EduBridge_WAPP.Models.Student;

namespace EduBridge_WAPP.Models.Educator
{
    public class EducatorDashboardViewModel
    {
        public string EducatorName { get; set; } = string.Empty;
        public int CourseCount { get; set; }
        public int PendingSubmissions { get; set; }
        public int TotalStudents { get; set; }
        public List<Course> RecentCourses { get; set; } = new();
    }

    public class CourseFormViewModel
    {
        public int CourseId { get; set; }
        [Required, StringLength(255)] public string Title { get; set; } = string.Empty;
        [StringLength(1000)] public string? Description { get; set; }
        [Required] public string Status { get; set; } = "Draft";
    }

    public class MaterialUploadViewModel
    {
        [Required] public int CourseId { get; set; }
        [Required, StringLength(255)] public string Title { get; set; } = string.Empty;
        [StringLength(500)] public string? Description { get; set; }
        [Required(ErrorMessage = "Please select a file.")] public IFormFile? File { get; set; }
    }

    public class AssignmentFormViewModel
    {
        public int AssignmentId { get; set; }
        [Required] public int CourseId { get; set; }
        [Required, StringLength(255)] public string Title { get; set; } = string.Empty;
        [StringLength(1000)] public string? Description { get; set; }
        [Required] public DateTime Deadline { get; set; } = DateTime.Now.AddDays(7);
        [Range(1, 1000)] public int TotalMarks { get; set; } = 100;
    }

    public class QuizFormViewModel
    {
        public int QuizId { get; set; }
        [Required] public int CourseId { get; set; }
        [Required, StringLength(255)] public string Title { get; set; } = string.Empty;
        [Range(1, 300)] public int TimeLimitMinutes { get; set; } = 30;
        public DateTime? Deadline { get; set; }
    }

    public class QuizQuestionFormViewModel
    {
        [Required] public int QuizId { get; set; }
        [Required] public string QuestionText { get; set; } = string.Empty;
        [Required] public string OptionA { get; set; } = string.Empty;
        [Required] public string OptionB { get; set; } = string.Empty;
        [Required] public string OptionC { get; set; } = string.Empty;
        [Required] public string OptionD { get; set; } = string.Empty;
        [Required, RegularExpression("^[ABCD]$")] public string CorrectAnswer { get; set; } = "A";
        [Range(1, 100)] public int Marks { get; set; } = 1;
    }

    public class GradeInputViewModel
    {
        [Required] public int AssignmentSubmissionId { get; set; }
        public int UserId { get; set; }
        public int AssignmentId { get; set; }
        public int CourseId { get; set; }
        [Range(0, 100000)] public int MarksAwarded { get; set; }
        [StringLength(1000)] public string? Feedback { get; set; }
    }

    public class SubmissionListItemVm
    {
        public int AssignmentSubmissionId { get; set; }
        public string AssignmentTitle { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string? SubmissionFile { get; set; }
        public DateTime SubmittedAt { get; set; }
        public string Status { get; set; } = string.Empty;
        public int? MarksAwarded { get; set; }
        public string? Feedback { get; set; }
    }
}

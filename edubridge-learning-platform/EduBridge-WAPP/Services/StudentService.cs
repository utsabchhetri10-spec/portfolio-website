using EduBridge_WAPP.Data;
using EduBridge_WAPP.Models.Educator;
using EduBridge_WAPP.Models.Student;
using EduBridge_WAPP.Services.Interfaces;

namespace EduBridge_WAPP.Services
{
    public class StudentService : IStudentService
    {
        private readonly ApplicationDbContext _db;
        public StudentService(ApplicationDbContext db) { _db = db; }

        public List<Course> GetPublishedCourses(string? search, string? category)
        {
            var q = _db.Courses.Where(c => c.Status == "Published").AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(c => c.Title.Contains(search) || (c.Description != null && c.Description.Contains(search)));
            return q.OrderByDescending(c => c.CreatedAt).ToList();
        }

        public List<string> GetCourseCategories() => new(); // BASE Course has no Category; kept for view compatibility

        public Course? GetCourseById(int courseId) => _db.Courses.FirstOrDefault(c => c.CourseId == courseId);
        public int GetEnrolledCount(int courseId) => _db.Enrolments.Count(e => e.CourseId == courseId && e.IsActive);
        public bool IsEnrolled(int userId, int courseId) => _db.Enrolments.Any(e => e.UserId == userId && e.CourseId == courseId && e.IsActive);

        public List<Enrolment> GetMyEnrolments(int userId) =>
            _db.Enrolments.Where(e => e.UserId == userId && e.IsActive).OrderByDescending(e => e.EnrolmentDate).ToList();

        public void Enrol(int userId, int courseId)
        {
            var existing = _db.Enrolments.FirstOrDefault(e => e.UserId == userId && e.CourseId == courseId);
            if (existing == null)
            {
                _db.Enrolments.Add(new Enrolment { UserId = userId, CourseId = courseId, EnrolmentDate = DateTime.Now, IsActive = true });
            }
            else if (!existing.IsActive)
            {
                existing.IsActive = true;
                existing.EnrolmentDate = DateTime.Now;
            }
            _db.SaveChanges();
        }

        public void Withdraw(int enrolmentId, int userId)
        {
            var e = _db.Enrolments.FirstOrDefault(x => x.EnrolmentId == enrolmentId && x.UserId == userId);
            if (e != null) { e.IsActive = false; _db.SaveChanges(); }
        }

        public List<LearningMaterial> GetMaterialsForCourses(IEnumerable<int> courseIds, int? courseId)
        {
            var ids = courseIds.ToList();
            var q = _db.LearningMaterials.Where(m => ids.Contains(m.CourseId));
            if (courseId.HasValue) q = q.Where(m => m.CourseId == courseId.Value);
            return q.OrderByDescending(m => m.UploadedAt).ToList();
        }

        public List<Assignment> GetAssignmentsForCourses(IEnumerable<int> courseIds) =>
            _db.Assignments.Where(a => courseIds.Contains(a.CourseId)).OrderBy(a => a.Deadline).ToList();

        public List<AssignmentSubmission> GetMySubmissions(int userId) =>
            _db.AssignmentSubmissions.Where(s => s.UserId == userId).ToList();

        public Assignment? GetAssignmentById(int assignmentId) => _db.Assignments.FirstOrDefault(a => a.AssignmentId == assignmentId);

        public void SubmitAssignment(int assignmentId, int userId, string relativePath, string? comments)
        {
            var existing = _db.AssignmentSubmissions.FirstOrDefault(s => s.AssignmentId == assignmentId && s.UserId == userId);
            if (existing == null)
            {
                _db.AssignmentSubmissions.Add(new AssignmentSubmission
                {
                    AssignmentId = assignmentId, UserId = userId, SubmissionFile = relativePath,
                    Comments = comments, SubmittedAt = DateTime.Now, Status = "Submitted"
                });
            }
            else
            {
                existing.SubmissionFile = relativePath;
                existing.Comments = comments;
                existing.SubmittedAt = DateTime.Now;
                existing.Status = "Submitted";
            }
            _db.SaveChanges();
        }

        public Quiz? GetQuizById(int quizId) => _db.Quizzes.FirstOrDefault(q => q.QuizId == quizId);
        public List<QuizQuestion> GetQuizQuestions(int quizId) => _db.QuizQuestions.Where(q => q.QuizId == quizId).OrderBy(q => q.QuizQuestionId).ToList();
        public void SaveQuizAttempt(QuizAttempt attempt) { _db.QuizAttempts.Add(attempt); _db.SaveChanges(); }
        public List<QuizAttempt> GetMyQuizAttempts(int userId) => _db.QuizAttempts.Where(a => a.UserId == userId).OrderByDescending(a => a.AttemptedAt).ToList();
        public List<Quiz> GetQuizzesByCourseIds(IEnumerable<int> courseIds) => _db.Quizzes.Where(q => courseIds.Contains(q.CourseId)).ToList();
        public List<Grade> GetGradesForSubmissions(IEnumerable<int> submissionIds) => _db.Grades.Where(g => submissionIds.Contains(g.AssignmentSubmissionId)).ToList();
        public List<AssignmentSubmission> GetSubmissionsByIds(IEnumerable<int> submissionIds) => _db.AssignmentSubmissions.Where(s => submissionIds.Contains(s.AssignmentSubmissionId)).ToList();

        public List<DiscussionThread> GetThreads(int? courseId)
        {
            var q = _db.DiscussionThreads.Where(t => t.IsActive);
            if (courseId.HasValue) q = q.Where(t => t.CourseId == courseId.Value);
            return q.OrderByDescending(t => t.CreatedAt).ToList();
        }
        public List<DiscussionPost> GetPostsForThreads(IEnumerable<int> threadIds) =>
            _db.DiscussionPosts.Where(p => threadIds.Contains(p.DiscussionThreadId)).OrderBy(p => p.CreatedAt).ToList();
        public void CreateThread(DiscussionThread thread) { _db.DiscussionThreads.Add(thread); _db.SaveChanges(); }
        public void CreatePost(DiscussionPost post) { _db.DiscussionPosts.Add(post); _db.SaveChanges(); }

        public Dictionary<int, string> GetUserNames(IEnumerable<int> userIds) =>
            _db.Users.Where(u => userIds.Contains(u.UserId)).ToDictionary(u => u.UserId, u => u.FullName);
        public Dictionary<int, string> GetCourseTitles(IEnumerable<int> courseIds) =>
            _db.Courses.Where(c => courseIds.Contains(c.CourseId)).ToDictionary(c => c.CourseId, c => c.Title);
    }
}

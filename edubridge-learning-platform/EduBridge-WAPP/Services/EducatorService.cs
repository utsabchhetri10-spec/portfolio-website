using EduBridge_WAPP.Data;
using EduBridge_WAPP.Models.Auth;
using EduBridge_WAPP.Models.Educator;
using EduBridge_WAPP.Models.Student;
using EduBridge_WAPP.Services.Interfaces;

namespace EduBridge_WAPP.Services
{
    public class EducatorService : IEducatorService
    {
        private readonly ApplicationDbContext _db;
        public EducatorService(ApplicationDbContext db) { _db = db; }

        public List<Course> GetMyCourses(int educatorId) =>
            _db.Courses.Where(c => c.EducatorId == educatorId).OrderByDescending(c => c.CreatedAt).ToList();

        public Course? GetCourseById(int courseId, int educatorId) =>
            _db.Courses.FirstOrDefault(c => c.CourseId == courseId && c.EducatorId == educatorId);

        public void CreateCourse(Course course) { _db.Courses.Add(course); _db.SaveChanges(); }

        public void UpdateCourse(Course course)
        {
            var existing = _db.Courses.FirstOrDefault(c => c.CourseId == course.CourseId && c.EducatorId == course.EducatorId);
            if (existing == null) return;
            existing.Title = course.Title; existing.Description = course.Description;
            existing.Status = course.Status; existing.UpdatedAt = DateTime.Now;
            _db.SaveChanges();
        }

        public void DeleteCourse(int courseId, int educatorId)
        {
            var c = _db.Courses.FirstOrDefault(x => x.CourseId == courseId && x.EducatorId == educatorId);
            if (c == null) return;
            var materialIds = _db.LearningMaterials.Where(m => m.CourseId == courseId).ToList();
            var assignments = _db.Assignments.Where(a => a.CourseId == courseId).ToList();
            var assignmentIds = assignments.Select(a => a.AssignmentId).ToList();
            var submissions = _db.AssignmentSubmissions.Where(s => assignmentIds.Contains(s.AssignmentId)).ToList();
            var submissionIds = submissions.Select(s => s.AssignmentSubmissionId).ToList();
            var grades = _db.Grades.Where(g => submissionIds.Contains(g.AssignmentSubmissionId)).ToList();
            var quizzes = _db.Quizzes.Where(q => q.CourseId == courseId).ToList();
            var quizIds = quizzes.Select(q => q.QuizId).ToList();
            var questions = _db.QuizQuestions.Where(q => quizIds.Contains(q.QuizId)).ToList();
            var attempts = _db.QuizAttempts.Where(a => quizIds.Contains(a.QuizId)).ToList();
            var enrolments = _db.Enrolments.Where(e => e.CourseId == courseId).ToList();
            var threads = _db.DiscussionThreads.Where(t => t.CourseId == courseId).ToList();
            var threadIds = threads.Select(t => t.DiscussionThreadId).ToList();
            var posts = _db.DiscussionPosts.Where(p => threadIds.Contains(p.DiscussionThreadId)).ToList();

            _db.Grades.RemoveRange(grades);
            _db.AssignmentSubmissions.RemoveRange(submissions);
            _db.Assignments.RemoveRange(assignments);
            _db.QuizAttempts.RemoveRange(attempts);
            _db.QuizQuestions.RemoveRange(questions);
            _db.Quizzes.RemoveRange(quizzes);
            _db.LearningMaterials.RemoveRange(materialIds);
            _db.DiscussionPosts.RemoveRange(posts);
            _db.DiscussionThreads.RemoveRange(threads);
            _db.Enrolments.RemoveRange(enrolments);
            _db.Courses.Remove(c);
            _db.SaveChanges();
        }

        public List<LearningMaterial> GetMaterials(int courseId) =>
            _db.LearningMaterials.Where(m => m.CourseId == courseId).OrderByDescending(m => m.UploadedAt).ToList();

        public void AddMaterial(LearningMaterial material) { _db.LearningMaterials.Add(material); _db.SaveChanges(); }

        public void DeleteMaterial(int materialId, int educatorId)
        {
            var m = _db.LearningMaterials.FirstOrDefault(x => x.LearningMaterialId == materialId);
            if (m == null) return;
            var owns = _db.Courses.Any(c => c.CourseId == m.CourseId && c.EducatorId == educatorId);
            if (!owns) return;
            _db.LearningMaterials.Remove(m); _db.SaveChanges();
        }

        public List<Assignment> GetAssignmentsByCourse(int courseId) =>
            _db.Assignments.Where(a => a.CourseId == courseId).OrderBy(a => a.Deadline).ToList();

        public List<Assignment> GetAssignmentsByEducator(int educatorId)
        {
            var ids = _db.Courses.Where(c => c.EducatorId == educatorId).Select(c => c.CourseId).ToList();
            return _db.Assignments.Where(a => ids.Contains(a.CourseId)).OrderBy(a => a.Deadline).ToList();
        }

        public Assignment? GetAssignmentById(int assignmentId) => _db.Assignments.FirstOrDefault(a => a.AssignmentId == assignmentId);

        public void SaveAssignment(Assignment assignment)
        {
            if (assignment.AssignmentId == 0) _db.Assignments.Add(assignment);
            else
            {
                var ex = _db.Assignments.FirstOrDefault(a => a.AssignmentId == assignment.AssignmentId);
                if (ex == null) return;
                ex.CourseId = assignment.CourseId; ex.Title = assignment.Title;
                ex.Description = assignment.Description; ex.Deadline = assignment.Deadline;
                ex.TotalMarks = assignment.TotalMarks;
            }
            _db.SaveChanges();
        }

        public void DeleteAssignment(int assignmentId, int educatorId)
        {
            var a = _db.Assignments.FirstOrDefault(x => x.AssignmentId == assignmentId);
            if (a == null) return;
            if (!_db.Courses.Any(c => c.CourseId == a.CourseId && c.EducatorId == educatorId)) return;
            var subs = _db.AssignmentSubmissions.Where(s => s.AssignmentId == assignmentId).ToList();
            var subIds = subs.Select(s => s.AssignmentSubmissionId).ToList();
            _db.Grades.RemoveRange(_db.Grades.Where(g => subIds.Contains(g.AssignmentSubmissionId)));
            _db.AssignmentSubmissions.RemoveRange(subs);
            _db.Assignments.Remove(a); _db.SaveChanges();
        }

        public List<Quiz> GetQuizzesByEducator(int educatorId)
        {
            var ids = _db.Courses.Where(c => c.EducatorId == educatorId).Select(c => c.CourseId).ToList();
            return _db.Quizzes.Where(q => ids.Contains(q.CourseId)).OrderByDescending(q => q.CreatedAt).ToList();
        }
        public Quiz? GetQuizById(int quizId) => _db.Quizzes.FirstOrDefault(q => q.QuizId == quizId);
        public void SaveQuiz(Quiz quiz) { if (quiz.QuizId == 0) _db.Quizzes.Add(quiz); else { var ex = _db.Quizzes.Find(quiz.QuizId); if (ex!=null){ex.Title=quiz.Title;ex.CourseId=quiz.CourseId;ex.TimeLimitMinutes=quiz.TimeLimitMinutes;ex.Deadline=quiz.Deadline;} } _db.SaveChanges(); }
        public void DeleteQuiz(int quizId, int educatorId)
        {
            var q = _db.Quizzes.FirstOrDefault(x => x.QuizId == quizId);
            if (q == null) return;
            if (!_db.Courses.Any(c => c.CourseId == q.CourseId && c.EducatorId == educatorId)) return;
            _db.QuizAttempts.RemoveRange(_db.QuizAttempts.Where(a => a.QuizId == quizId));
            _db.QuizQuestions.RemoveRange(_db.QuizQuestions.Where(x => x.QuizId == quizId));
            _db.Quizzes.Remove(q); _db.SaveChanges();
        }

        public List<QuizQuestion> GetQuestionsByQuiz(int quizId) => _db.QuizQuestions.Where(q => q.QuizId == quizId).OrderBy(q => q.QuizQuestionId).ToList();
        public List<QuizQuestion> GetQuestionsByQuizIds(IEnumerable<int> quizIds) => _db.QuizQuestions.Where(q => quizIds.Contains(q.QuizId)).ToList();
        public void AddQuestion(QuizQuestion question) { _db.QuizQuestions.Add(question); _db.SaveChanges(); }
        public void DeleteQuestion(int questionId, int educatorId)
        {
            var q = _db.QuizQuestions.FirstOrDefault(x => x.QuizQuestionId == questionId);
            if (q == null) return;
            var quiz = _db.Quizzes.FirstOrDefault(z => z.QuizId == q.QuizId);
            if (quiz == null || !_db.Courses.Any(c => c.CourseId == quiz.CourseId && c.EducatorId == educatorId)) return;
            _db.QuizQuestions.Remove(q); _db.SaveChanges();
        }

        public List<Enrolment> GetEnrolmentsForCourses(IEnumerable<int> courseIds) =>
            _db.Enrolments.Where(e => courseIds.Contains(e.CourseId) && e.IsActive).ToList();

        public List<AssignmentSubmission> GetSubmissionsForAssignments(IEnumerable<int> assignmentIds) =>
            _db.AssignmentSubmissions.Where(s => assignmentIds.Contains(s.AssignmentId)).OrderByDescending(s => s.SubmittedAt).ToList();

        public List<User> GetUsersByIds(IEnumerable<int> userIds) => _db.Users.Where(u => userIds.Contains(u.UserId)).ToList();
        public Grade? GetGradeBySubmissionId(int submissionId) => _db.Grades.FirstOrDefault(g => g.AssignmentSubmissionId == submissionId);

        public void SaveGrade(Grade grade, int submissionId)
        {
            var ex = _db.Grades.FirstOrDefault(g => g.AssignmentSubmissionId == submissionId);
            if (ex == null) _db.Grades.Add(grade);
            else { ex.MarksAwarded = grade.MarksAwarded; ex.Feedback = grade.Feedback; ex.GradedAt = DateTime.Now; ex.EducatorId = grade.EducatorId; }
            var sub = _db.AssignmentSubmissions.FirstOrDefault(s => s.AssignmentSubmissionId == submissionId);
            if (sub != null) sub.Status = "Graded";
            _db.SaveChanges();
        }
    }
}

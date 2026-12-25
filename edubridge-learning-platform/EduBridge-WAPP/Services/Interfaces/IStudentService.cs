using EduBridge_WAPP.Models.Educator;
using EduBridge_WAPP.Models.Student;

namespace EduBridge_WAPP.Services.Interfaces
{
    public interface IStudentService
    {
        List<Course> GetPublishedCourses(string? search, string? category);
        List<string> GetCourseCategories();
        Course? GetCourseById(int courseId);
        int GetEnrolledCount(int courseId);
        bool IsEnrolled(int userId, int courseId);
        List<Enrolment> GetMyEnrolments(int userId);
        void Enrol(int userId, int courseId);
        void Withdraw(int enrolmentId, int userId);
        List<LearningMaterial> GetMaterialsForCourses(IEnumerable<int> courseIds, int? courseId);
        List<Assignment> GetAssignmentsForCourses(IEnumerable<int> courseIds);
        List<AssignmentSubmission> GetMySubmissions(int userId);
        Assignment? GetAssignmentById(int assignmentId);
        void SubmitAssignment(int assignmentId, int userId, string relativePath, string? comments);
        Quiz? GetQuizById(int quizId);
        List<QuizQuestion> GetQuizQuestions(int quizId);
        void SaveQuizAttempt(QuizAttempt attempt);
        List<QuizAttempt> GetMyQuizAttempts(int userId);
        List<Quiz> GetQuizzesByCourseIds(IEnumerable<int> courseIds);
        List<Grade> GetGradesForSubmissions(IEnumerable<int> submissionIds);
        List<AssignmentSubmission> GetSubmissionsByIds(IEnumerable<int> submissionIds);
        List<DiscussionThread> GetThreads(int? courseId);
        List<DiscussionPost> GetPostsForThreads(IEnumerable<int> threadIds);
        void CreateThread(DiscussionThread thread);
        void CreatePost(DiscussionPost post);
        Dictionary<int, string> GetUserNames(IEnumerable<int> userIds);
        Dictionary<int, string> GetCourseTitles(IEnumerable<int> courseIds);
    }
}

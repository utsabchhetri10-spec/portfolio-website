using EduBridge_WAPP.Models.Auth;
using EduBridge_WAPP.Models.Educator;
using EduBridge_WAPP.Models.Student;

namespace EduBridge_WAPP.Services.Interfaces
{
    public interface IEducatorService
    {
        List<Course> GetMyCourses(int educatorId);
        Course? GetCourseById(int courseId, int educatorId);
        void CreateCourse(Course course);
        void UpdateCourse(Course course);
        void DeleteCourse(int courseId, int educatorId);
        List<LearningMaterial> GetMaterials(int courseId);
        void AddMaterial(LearningMaterial material);
        void DeleteMaterial(int materialId, int educatorId);
        List<Assignment> GetAssignmentsByCourse(int courseId);
        List<Assignment> GetAssignmentsByEducator(int educatorId);
        Assignment? GetAssignmentById(int assignmentId);
        void SaveAssignment(Assignment assignment);
        void DeleteAssignment(int assignmentId, int educatorId);
        List<Quiz> GetQuizzesByEducator(int educatorId);
        Quiz? GetQuizById(int quizId);
        void SaveQuiz(Quiz quiz);
        void DeleteQuiz(int quizId, int educatorId);
        List<QuizQuestion> GetQuestionsByQuiz(int quizId);
        List<QuizQuestion> GetQuestionsByQuizIds(IEnumerable<int> quizIds);
        void AddQuestion(QuizQuestion question);
        void DeleteQuestion(int questionId, int educatorId);
        List<Enrolment> GetEnrolmentsForCourses(IEnumerable<int> courseIds);
        List<AssignmentSubmission> GetSubmissionsForAssignments(IEnumerable<int> assignmentIds);
        List<User> GetUsersByIds(IEnumerable<int> userIds);
        Grade? GetGradeBySubmissionId(int submissionId);
        void SaveGrade(Grade grade, int submissionId);
    }
}

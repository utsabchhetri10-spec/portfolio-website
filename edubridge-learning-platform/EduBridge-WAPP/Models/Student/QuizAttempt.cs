namespace EduBridge_WAPP.Models.Student
{
    public class QuizAttempt
    {
        public int QuizAttemptId { get; set; }
        public int QuizId { get; set; }
        public int UserId { get; set; }
        public int Score { get; set; }
        public int TotalMarks { get; set; }
        public DateTime AttemptedAt { get; set; } = DateTime.Now;
    }
}

namespace EduBridge_WAPP.Models.Student
{
    public class Enrolment
    {
        public int EnrolmentId { get; set; }
        public int UserId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrolmentDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
    }
}

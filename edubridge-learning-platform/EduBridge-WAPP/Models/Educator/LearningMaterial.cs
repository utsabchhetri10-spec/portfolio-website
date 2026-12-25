namespace EduBridge_WAPP.Models.Educator
{
    public class LearningMaterial
    {
        public int LearningMaterialId { get; set; }
        public int CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty; // Relative path e.g. /uploads/materials/week1.pdf
        public string? Description { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.Now;
    }
}

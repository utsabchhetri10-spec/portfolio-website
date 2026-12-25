using System.ComponentModel.DataAnnotations;

namespace EduBridge_WAPP.Models.Auth
{
    public class ProfileViewModel
    {
        public int UserId { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Bio { get; set; }

        public string? ProfilePhoto { get; set; }   // stored relative path
        public IFormFile? PhotoUpload { get; set; } // new upload

        public bool EmailNotifications { get; set; }
        public string? RoleName { get; set; }
    }
}

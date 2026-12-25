using System.ComponentModel.DataAnnotations;

namespace EduBridge_WAPP.Models.Auth
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        public bool EmailSent { get; set; } = false;
    }
}

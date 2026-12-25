using System.ComponentModel.DataAnnotations;

namespace EduBridge_WAPP.Models.Admin
{
    public class SystemSetting
    {
        public int SystemSettingId { get; set; }

        public string SettingKey { get; set; } = string.Empty;

        // Validation rules (server side). The Edit form shows these messages.
        [Required(ErrorMessage = "Value is required")]
        [StringLength(200, ErrorMessage = "Value can be at most 200 characters")]
        public string SettingValue { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}

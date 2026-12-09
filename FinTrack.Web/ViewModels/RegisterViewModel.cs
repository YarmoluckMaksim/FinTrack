using System.ComponentModel.DataAnnotations;
using FinTrack.Shared.Validation;

namespace FinTrack.Web.ViewModels
{
    // Formulář registrace
    public class RegisterViewModel
    {
        [Display(Name = "LBL_DISPLAY_NAME")]
        [Required(ErrorMessage = "ERR_DISPLAY_NAME_REQUIRED")]
        [StringLength(UserRules.DisplayNameMaxLength, ErrorMessage = "ERR_DISPLAY_NAME_TOO_LONG")]
        public string DisplayName { get; set; } = string.Empty;

        [Display(Name = "LBL_EMAIL")]
        [Required(ErrorMessage = "ERR_EMAIL_REQUIRED")]
        [EmailAddress(ErrorMessage = "ERR_EMAIL_INVALID")]
        [StringLength(UserRules.EmailMaxLength, ErrorMessage = "ERR_EMAIL_TOO_LONG")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "LBL_PASSWORD")]
        [Required(ErrorMessage = "ERR_PASSWORD_REQUIRED")]
        [StringLength(UserRules.PasswordMaxLength, MinimumLength = UserRules.PasswordMinLength, ErrorMessage = "ERR_PASSWORD_LENGTH")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "LBL_CONFIRM_PASSWORD")]
        [Required(ErrorMessage = "ERR_CONFIRM_PASSWORD_REQUIRED")]
        [Compare(nameof(Password), ErrorMessage = "ERR_PASSWORDS_MISMATCH")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}

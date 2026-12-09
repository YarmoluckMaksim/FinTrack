using System.ComponentModel.DataAnnotations;
using FinTrack.Shared.Validation;

namespace FinTrack.Web.ViewModels
{
    // Formulář přihlášení
    public class LoginViewModel
    {
        [Display(Name = "LBL_EMAIL")]
        [Required(ErrorMessage = "ERR_EMAIL_REQUIRED")]
        [EmailAddress(ErrorMessage = "ERR_EMAIL_INVALID")]
        [StringLength(UserRules.EmailMaxLength, ErrorMessage = "ERR_EMAIL_TOO_LONG")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "LBL_PASSWORD")]
        [Required(ErrorMessage = "ERR_PASSWORD_REQUIRED")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "LBL_REMEMBER_ME")]
        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }
}

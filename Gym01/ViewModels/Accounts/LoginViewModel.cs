using System.ComponentModel.DataAnnotations;

namespace Gym01.ViewModels.Accounts
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email")]
        public string Email { get; set; } = default!;
        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = default!;
        [Display(Name = "Remember me")]
        public bool RememberMe { get; set; }
    }
}

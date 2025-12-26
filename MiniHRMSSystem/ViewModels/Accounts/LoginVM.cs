using System.ComponentModel.DataAnnotations;

namespace MiniHRMSSystem.ViewModels.Accounts
{
    public class LoginVM
    {
        [Required(ErrorMessage = "Please enter your email address.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Please enter your password.")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
        public string Password { get; set; }
        public bool RememberMe { get; set; }
    }
}

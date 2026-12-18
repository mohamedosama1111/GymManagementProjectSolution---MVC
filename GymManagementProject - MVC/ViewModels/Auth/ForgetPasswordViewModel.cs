using System.ComponentModel.DataAnnotations;

namespace GymManagementProject___MVC.ViewModels.Auth
{
    public class ForgetPasswordViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        public string Email { get; set; } = default!;
    }
}
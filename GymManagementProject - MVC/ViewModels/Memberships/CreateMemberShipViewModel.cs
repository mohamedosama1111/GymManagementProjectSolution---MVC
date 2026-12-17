using System.ComponentModel.DataAnnotations;

namespace GymManagementProject___MVC.ViewModels.Memberships
{
    public class CreateMemberShipViewModel
    {
        [Required(ErrorMessage = "Member is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Please choose a member")]
        [Display(Name = "Member")]
        public int MemberId { get; set; }

        [Required(ErrorMessage = "Plan is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Please choose a plan")]
        [Display(Name = "Plan")]
        public int PlanId { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        [Display(Name = "Start date")]
        public DateTime StartDate { get; set; } = DateTime.Today;
    }
}
namespace GymManagementProject___MVC.ViewModels.Memberships
{
    public class MembershipViewModel
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; } = default!;
        public string PlanName { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int RemainingDays { get; set; }
        public string Status { get; set; } = default!;
    }
}
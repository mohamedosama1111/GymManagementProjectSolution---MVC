using GymManagementProject___MVC.Entities.Enums;

namespace GymManagementProject___MVC.Entities
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }

        // Relationships
        public ICollection<Membership> MemberSubscriptions { get; set; } = default!;
    }
}

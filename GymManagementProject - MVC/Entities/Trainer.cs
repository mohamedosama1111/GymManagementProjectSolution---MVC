using GymManagementProject___MVC.Entities.Enums;

namespace GymManagementProject___MVC.Entities
{
    public class Trainer : GymUser
    {
        public DateTime HirDatre { get; set; }
        public Specialties Specialty { get; set; }

        // Relationships
        public ICollection<Session> Sessions { get; set; } = default !;
    }
}

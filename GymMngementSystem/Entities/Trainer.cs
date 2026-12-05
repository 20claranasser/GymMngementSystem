using GymMangmentSystem.Entities.Enums;

namespace GymMangmentSystem.Entities
{
    public class Trainer : GymUser
    {
        public Speciality speciality { get; set; }

        public ICollection<Session> Sessions { get; set; }
            = new List<Session>();
    }
}

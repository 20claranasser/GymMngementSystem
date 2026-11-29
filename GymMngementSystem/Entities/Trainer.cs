using GymMangmentSystem.Entities.Enums;

namespace GymMangmentSystem.Entities
{
    public class Trainer : GymUser
    {
        
        //public DateTime hierDate { get; set; }

        public Speciality speciality { get; set; }

        public ICollection<Session>Sessions { get; set; }
    }
}

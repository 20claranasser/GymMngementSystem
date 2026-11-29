using System.Numerics;

namespace GymMangmentSystem.Entities
{
    public class Member : GymUser 
    {

        //public DateTime JoinDate { get; set; }

        public string? photo { get; set; }
        public ICollection<MemberShip> Plans { get; set; }
    }
}

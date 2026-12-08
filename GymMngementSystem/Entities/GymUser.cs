using GymMangmentSystem.Entities.Enums;
using Microsoft.AspNetCore.DataProtection.KeyManagement;

namespace GymMangmentSystem.Entities
{
    public class GymUser : BaseEntitiy<int>
    {
        public string Name { get; set; }

        public string Email { get; set; }
        public string phone { get; set; } = null!;
        public DateOnly DateOfBirth { get; set; }
        public int MyProperty { get; set; }

        public Adress adress { get; set; }


        public Gender Gender { get; set; }
    }
}

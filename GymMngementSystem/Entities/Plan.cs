namespace GymMangmentSystem.Entities
{
    public class Plan :BaseEntitiy<int>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int DurationDays { get; set; }
        public decimal price { get; set; }
        public bool isActive { get; set; }

        public Session session { get; set; }
        public ICollection<MemberShip> members { get; set; }
    }
}

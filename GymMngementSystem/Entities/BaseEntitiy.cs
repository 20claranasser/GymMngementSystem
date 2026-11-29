namespace GymMangmentSystem.Entities
{
    public class BaseEntitiy<Tkey>
    {
        public Tkey ID { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdateAt { get; set; }
    }
}

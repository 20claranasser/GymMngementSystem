namespace GymMangmentSystem.Entities
{
    public class Session : BaseEntitiy<int>
    {
        public string Description { get; set; }

        public int capacity { get; set; }
        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }
        public int TrainerId { get; set; } //FK
        public Trainer Trainer { get; set; }
    }
}
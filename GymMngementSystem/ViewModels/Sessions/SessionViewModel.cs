namespace GymMangmentSystem.ViewModels.Sessions
{
    public class SessionViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = default!;
        public string TrainerName { get; set; } = default!;
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Status is calculated from the dates — never stored in the database
        public string Status
        {
            get
            {
                var now = DateTime.Now;
                if (StartDate > now) return "Upcoming";
                if (EndDate > now) return "Ongoing";
                return "Completed";
            }
        }

        public TimeSpan Duration => EndDate - StartDate;

        public string TimeRangeDisplay => $"{StartDate:hh:mm tt} - {EndDate:hh:mm tt}";
    }
}

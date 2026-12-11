namespace GymMangmentSystem.ViewModels.Analytics
{
    public class AnalyticsViewModel
    {
        // KPI cards
        public int TotalMembers { get; set; }
        public int ActiveMembers { get; set; }
        public int Trainers { get; set; }
        public int UpcomingSessions { get; set; }
        public int OngoingSessions { get; set; }
        public int CompletedSessions { get; set; }

        public int ActivePlans { get; set; }

        // Calculated — not stored
        public int TotalSessions => UpcomingSessions + OngoingSessions + CompletedSessions;

        public int CoveragePercent => TotalMembers == 0
            ? 0
            : (int)Math.Round(ActiveMembers * 100.0 / TotalMembers);

        public double SessionPercent(int count) => TotalSessions == 0
            ? 0
            : Math.Round(count * 100.0 / TotalSessions, 2);
    }
}

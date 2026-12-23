namespace Gym01.ViewModels.Sessions
{
    public class SessionDetailsViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = null!;
        public string TrainerName { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public TimeSpan Duration => EndDate - StartDate;
        public int Capacity { get; set; }
        public string Status { get; set; } = null!;
        public string TimeRangeDisplay => $"{StartDate:hh:mm tt} - {EndDate:hh:mm tt}";
    }
}
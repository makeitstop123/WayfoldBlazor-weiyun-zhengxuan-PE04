namespace Wayfold.Domain
{
    public class Day
    {
        public int Id { get; set; }
        public int TripId { get; set; }
        public int DayNumber { get; set; }
        public DateOnly DayDate { get; set; }
        public string? Notes { get; set; }
    }
}
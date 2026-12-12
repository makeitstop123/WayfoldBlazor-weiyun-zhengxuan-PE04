namespace Wayfold.Domain
{
    public class ItineraryItem
    {
        public int Id { get; set; }
        public int DayId { get; set; }
        public int PlaceId { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public string? Description { get; set; }
    }
}
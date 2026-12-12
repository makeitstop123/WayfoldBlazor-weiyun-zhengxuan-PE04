namespace Wayfold.Domain
{
    public class ChecklistItem
    {
        public int Id { get; set; }
        public int TripId { get; set; }
        public string? Task { get; set; }
        public bool IsDone { get; set; }
    }
}
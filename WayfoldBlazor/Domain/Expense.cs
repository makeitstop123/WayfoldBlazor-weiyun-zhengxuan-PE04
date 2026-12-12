namespace Wayfold.Domain
{
    public class Expense
    {
        public int Id { get; set; }
        public int TripId { get; set; }
        public int? ItineraryItemId { get; set; }
        public decimal Amount { get; set; }
        public string? Category { get; set; }
    }
}
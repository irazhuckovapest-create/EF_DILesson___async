namespace EF_DILesson.Contracts
{
    public class SessionResponse
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public string MovieTitle { get; set; }
        public DateTimeOffset StartsAt { get; set; }
        public string HallName { get; set; }
        public decimal Price { get; set; }
        public int AvailableSeats { get; set; }
    }
}
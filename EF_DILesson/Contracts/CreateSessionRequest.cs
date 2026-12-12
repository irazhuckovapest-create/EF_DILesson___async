namespace EF_DILesson.Contracts
{
    public class CreateSessionRequest
    {
        public int MovieId { get; set; }
        public DateTimeOffset StartsAt { get; set; }
        public string HallName { get; set; } = "";
        public decimal Price { get; set; }
        public int AvailableSeats { get; set; }
    }

    public class UpdateSessionRequest : CreateSessionRequest { }
}
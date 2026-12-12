namespace EF_DILesson.Models
{
    public class MovieSession
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public Film Film { get; set; }
        public DateTime StartsAt { get; set; }  
        public string HallName { get; set; } = "";
        public decimal Price { get; set; }
        public int AvailableSeats { get; set; }
    }
}
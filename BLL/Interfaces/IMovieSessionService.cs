using EF_DILesson.Models;

namespace EF_DILesson.Interfaces
{
    public record SessionResult(MovieSession Session, string Error = null, bool NotFound = false);

    public interface IMovieSessionService
    {
        Task<List<MovieSession>> GetUpcomingAsync(int? movieId, DateTime? from, DateTime? to, decimal? maxPrice);
        Task<MovieSession> GetByIdAsync(int id);
        Task<SessionResult> CreateAsync(MovieSession data);
        Task<SessionResult> UpdateAsync(int id, MovieSession data);
        Task<bool> DeleteAsync(int id);
    }
}
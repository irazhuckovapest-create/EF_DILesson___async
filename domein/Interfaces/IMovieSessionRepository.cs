using EF_DILesson.Models;

namespace EF_DILesson.Interfaces
{
    public interface IMovieSessionRepository
    {
        Task<List<MovieSession>> GetUpcomingAsync(int? movieId, DateTime? from, DateTime? to, decimal? maxPrice);
        Task<MovieSession> GetByIdAsync(int id);
        Task<bool> HasFutureSessionsAsync(int movieId);
        Task AddAsync(MovieSession session);
        void Delete(MovieSession session);
        Task SaveChangesAsync();
    }
}
using EF_DILesson.Interfaces;
using EF_DILesson.Models;
using Microsoft.EntityFrameworkCore;

namespace EF_DILesson.Repository
{
    public class MovieSessionRepository : IMovieSessionRepository
    {
        private readonly AppDbContext _context;
        public MovieSessionRepository(AppDbContext context) => _context = context;

        public Task<List<MovieSession>> GetUpcomingAsync(int? movieId, DateTime? from, DateTime? to, decimal? maxPrice)
        {
            var now = DateTime.UtcNow;
            var query = _context.MovieSessions.Include(s => s.Film).Where(s => s.StartsAt > now);

            if (movieId != null) query = query.Where(s => s.MovieId == movieId);
            if (from != null) query = query.Where(s => s.StartsAt >= from);
            if (to != null) query = query.Where(s => s.StartsAt < to);
            if (maxPrice != null) query = query.Where(s => s.Price <= maxPrice);

            return query.OrderBy(s => s.StartsAt).ToListAsync();
        }

        public Task<MovieSession> GetByIdAsync(int id) =>
            _context.MovieSessions.Include(s => s.Film).FirstOrDefaultAsync(s => s.Id == id);

        public Task<bool> HasFutureSessionsAsync(int movieId)
        {
            var now = DateTime.UtcNow;
            return _context.MovieSessions.AnyAsync(s => s.MovieId == movieId && s.StartsAt > now);
        }

        public async Task AddAsync(MovieSession session) => await _context.MovieSessions.AddAsync(session);
        public void Delete(MovieSession session) => _context.MovieSessions.Remove(session);
        public Task SaveChangesAsync() => _context.SaveChangesAsync();
    }
}
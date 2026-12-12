using EF_DILesson.Interfaces;
using EF_DILesson.Models;

namespace EF_DILesson.Service
{
    public class MovieSessionService : IMovieSessionService
    {
        private readonly IMovieSessionRepository _sessions;
        private readonly IFilmRepository _films;

        public MovieSessionService(IMovieSessionRepository sessions, IFilmRepository films)
        {
            _sessions = sessions;
            _films = films;
        }

        public Task<List<MovieSession>> GetUpcomingAsync(int? movieId, DateTime? from, DateTime? to, decimal? maxPrice) =>
            _sessions.GetUpcomingAsync(movieId, from, to, maxPrice);

        public Task<MovieSession> GetByIdAsync(int id) => _sessions.GetByIdAsync(id);

        public async Task<SessionResult> CreateAsync(MovieSession data)
        {
            var film = await _films.GetByIdAsync(data.MovieId);
            if (film == null) return new SessionResult(null, "Фільм не знайдено");
            if (data.StartsAt <= DateTime.UtcNow) return new SessionResult(null, "Час сеансу має бути в майбутньому");

            data.Film = film;
            await _sessions.AddAsync(data);
            await _sessions.SaveChangesAsync();
            return new SessionResult(data);
        }

        public async Task<SessionResult> UpdateAsync(int id, MovieSession data)
        {
            var session = await _sessions.GetByIdAsync(id);
            if (session == null) return new SessionResult(null, "Сеанс не знайдено", true);

            var film = await _films.GetByIdAsync(data.MovieId);
            if (film == null) return new SessionResult(null, "Фільм не знайдено");

           
            bool timeChanged = Math.Abs((data.StartsAt - session.StartsAt).TotalMinutes) >= 1;
            if (timeChanged && data.StartsAt <= DateTime.UtcNow)
                return new SessionResult(null, "Новий час сеансу має бути в майбутньому");

            session.MovieId = data.MovieId;
            session.Film = film;
            session.StartsAt = data.StartsAt;
            session.HallName = data.HallName;
            session.Price = data.Price;
            session.AvailableSeats = data.AvailableSeats;

            await _sessions.SaveChangesAsync();
            return new SessionResult(session);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var session = await _sessions.GetByIdAsync(id);
            if (session == null) return false;
            _sessions.Delete(session);
            await _sessions.SaveChangesAsync();
            return true;
        }
    }
}
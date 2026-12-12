using System.Linq.Expressions;
using EF_DILesson.Dto;
using EF_DILesson.Interfaces;
using EF_DILesson.Models;

namespace EF_DILesson.Service
{
    public class FilmService : IFilmService
    {
        private readonly IFilmRepository _films;
        private readonly IMovieSessionRepository _sessions;

        public FilmService(IFilmRepository films, IMovieSessionRepository sessions)
        {
            _films = films;
            _sessions = sessions;
        }

        public Task<List<Film>> GetAllFilmsAsync() => _films.GetAllAsync();
        public Task<Film> GetFilmByIdAsync(int id) => _films.GetByIdAsync(id);

        public async Task AddFilmAsync(Film film)
        {
            await _films.AddAsync(film);
            await _films.SaveChangesAsync();
        }

        public async Task<Film> UpdateFilmAsync(int id, Film newData)
        {
            var film = await _films.GetByIdAsync(id);
            if (film == null) return null;

            film.Title = newData.Title;
            film.Description = newData.Description;
            film.PosterUrl = newData.PosterUrl;
            film.Genre = newData.Genre;
            film.Country = newData.Country;
            film.MovieUrl = newData.MovieUrl;
            film.ReleaseYear = newData.ReleaseYear;
            film.Rating = newData.Rating;

            _films.Update(film);
            await _films.SaveChangesAsync();
            return film;
        }

        public async Task<DeleteFilmStatus> DeleteFilmAsync(int id)
        {
            var film = await _films.GetByIdAsync(id);
            if (film == null) return DeleteFilmStatus.NotFound;
            if (await _sessions.HasFutureSessionsAsync(id)) return DeleteFilmStatus.HasFutureSessions;

            _films.Delete(film);
            await _films.SaveChangesAsync();
            return DeleteFilmStatus.Deleted;
        }

        public Task<List<Film>> SearchFilmsAsync(FilmFilterDto filter)
        {
            int? id = filter.Id;
            int? year = filter.Year;
            string title = filter.Title?.Trim() ?? "";
            string genre = filter.Genre?.Trim() ?? "";
            string country = filter.Country?.Trim() ?? "";
            string keyword = filter.Keyword?.Trim() ?? "";

            Expression<Func<Film, bool>> predicate = f =>
                (id == null || f.Id == id) &&
                (title == "" || f.Title.Contains(title)) &&
                (genre == "" || f.Genre == genre) &&
                (year == null || f.ReleaseYear == year) &&
                (country == "" || f.Country == country) &&
                (keyword == "" || f.Title.Contains(keyword) || f.Description.Contains(keyword));

            return _films.SearchByConditionAsync(predicate);
        }
    }
}
using EF_DILesson.Dto;
using EF_DILesson.Models;

namespace EF_DILesson.Interfaces
{
    public enum DeleteFilmStatus { Deleted, NotFound, HasFutureSessions }

    public interface IFilmService
    {
        Task<List<Film>> GetAllFilmsAsync();
        Task<Film> GetFilmByIdAsync(int id);
        Task AddFilmAsync(Film film);
        Task<Film> UpdateFilmAsync(int id, Film newData);
        Task<DeleteFilmStatus> DeleteFilmAsync(int id);
        Task<List<Film>> SearchFilmsAsync(FilmFilterDto filter);
    }
}
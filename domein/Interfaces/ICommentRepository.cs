using EF_DILesson.Models;

namespace EF_DILesson.Interfaces
{
    public interface ICommentRepository
    {
        Task<List<MovieComment>> GetByFilmIdAsync(int filmId);
        Task<MovieComment> GetByIdAsync(int id);
        Task AddAsync(MovieComment comment);
        void Delete(MovieComment comment);
        Task SaveChangesAsync();
    }
}
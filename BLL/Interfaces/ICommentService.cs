using EF_DILesson.Models;

namespace EF_DILesson.Interfaces
{
    public interface ICommentService
    {
        Task<List<MovieComment>> GetCommentsByFilmAsync(int filmId);
        Task<MovieComment> AddCommentAsync(int filmId, MovieComment comment);
        Task<MovieComment> UpdateCommentAsync(int id, MovieComment newData);
        Task<bool> DeleteCommentAsync(int id);
    }
}
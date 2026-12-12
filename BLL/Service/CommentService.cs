using EF_DILesson.Interfaces;
using EF_DILesson.Models;

namespace EF_DILesson.Service
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _comments;
        private readonly IFilmRepository _films;

        public CommentService(ICommentRepository comments, IFilmRepository films)
        {
            _comments = comments;
            _films = films;
        }

        public async Task<List<MovieComment>> GetCommentsByFilmAsync(int filmId)
        {
            if (await _films.GetByIdAsync(filmId) == null) return null;
            return await _comments.GetByFilmIdAsync(filmId);
        }

        public async Task<MovieComment> AddCommentAsync(int filmId, MovieComment comment)
        {
            if (await _films.GetByIdAsync(filmId) == null) return null;
            comment.MovieId = filmId;
            comment.CreatedAt = DateTime.UtcNow;
            await _comments.AddAsync(comment);
            await _comments.SaveChangesAsync();
            return comment;
        }

        public async Task<MovieComment> UpdateCommentAsync(int id, MovieComment newData)
        {
            var comment = await _comments.GetByIdAsync(id);
            if (comment == null) return null;
            comment.Text = newData.Text;
            await _comments.SaveChangesAsync();
            return comment;
        }

        public async Task<bool> DeleteCommentAsync(int id)
        {
            var comment = await _comments.GetByIdAsync(id);
            if (comment == null) return false;
            _comments.Delete(comment);
            await _comments.SaveChangesAsync();
            return true;
        }
    }
}
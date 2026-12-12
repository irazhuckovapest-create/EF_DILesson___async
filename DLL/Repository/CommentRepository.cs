using EF_DILesson.Interfaces;
using EF_DILesson.Models;
using Microsoft.EntityFrameworkCore;

namespace EF_DILesson.Repository
{
    public class CommentRepository : ICommentRepository
    {
        private readonly AppDbContext _context;
        public CommentRepository(AppDbContext context) => _context = context;

        public Task<List<MovieComment>> GetByFilmIdAsync(int filmId) =>
            _context.Comments.Where(c => c.MovieId == filmId).ToListAsync();
        public Task<MovieComment> GetByIdAsync(int id) =>
            _context.Comments.FirstOrDefaultAsync(c => c.Id == id);
        public async Task AddAsync(MovieComment comment) => await _context.Comments.AddAsync(comment);
        public void Delete(MovieComment comment) => _context.Comments.Remove(comment);
        public Task SaveChangesAsync() => _context.SaveChangesAsync();
    }
}
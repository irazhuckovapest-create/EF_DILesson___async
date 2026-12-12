using System.Linq.Expressions;
using EF_DILesson.Interfaces;
using EF_DILesson.Models;
using Microsoft.EntityFrameworkCore;

namespace EF_DILesson.Repository
{
    public class FilmRepository : IFilmRepository
    {
        private readonly AppDbContext _context;
        public FilmRepository(AppDbContext context) => _context = context;

        public Task<List<Film>> GetAllAsync() => _context.Films.ToListAsync();
        public Task<Film> GetByIdAsync(int id) => _context.Films.FirstOrDefaultAsync(f => f.Id == id);
        public Task<List<Film>> SearchByConditionAsync(Expression<Func<Film, bool>> predicate) =>
            _context.Films.Where(predicate).ToListAsync();
        public async Task AddAsync(Film film) => await _context.Films.AddAsync(film);
        public void Update(Film film) => _context.Films.Update(film);
        public void Delete(Film film) => _context.Films.Remove(film);
        public Task SaveChangesAsync() => _context.SaveChangesAsync();
    }
}
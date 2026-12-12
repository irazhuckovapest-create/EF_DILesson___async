using System.Linq.Expressions;
using EF_DILesson.Models;

namespace EF_DILesson.Interfaces
{
    public interface IFilmRepository
    {
        Task<List<Film>> GetAllAsync();
        Task<Film> GetByIdAsync(int id);
        Task<List<Film>> SearchByConditionAsync(Expression<Func<Film, bool>> predicate);
        Task AddAsync(Film film);
        void Update(Film film);
        void Delete(Film film);
        Task SaveChangesAsync();
    }
}
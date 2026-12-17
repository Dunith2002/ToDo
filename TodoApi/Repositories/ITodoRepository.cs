using TodoApi.Models;
using System.Linq.Expressions;

namespace TodoApi.Repositories
{
    public interface ITodoRepository
    {
        Task<IEnumerable<Todo>> GetAllAsync();
        Task<Todo?> GetByIdAsync(int id);
        Task<Todo?> FirstOrDefaultAsync(Expression<Func<Todo, bool>> predicate);
        Task<Todo> AddAsync(Todo todo);
        Task<Todo> UpdateAsync(Todo todo);
        Task DeleteAsync(Todo todo);
    }
}
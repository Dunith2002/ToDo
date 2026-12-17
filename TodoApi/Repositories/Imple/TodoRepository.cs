using TodoApi.Data;
using TodoApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;


namespace TodoApi.Repositories
{
    public class TodoRepository : ITodoRepository
    {
        private readonly ApplicationDbContext _context;

        public TodoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Todo>> GetAllAsync()
        {
            return await _context.Todos
                .OrderByDescending(t => t.Id)
                .ToListAsync();
        }

        public async Task<Todo?> GetByIdAsync(int id)
        {
            var list = await _context.Todos
                .Where(t => t.Id == id)
                .ToListAsync();

            return list.FirstOrDefault();
        }

        public async Task<Todo?> FirstOrDefaultAsync(Expression<Func<Todo, bool>> predicate)
        {
            var list = await _context.Todos.Where(predicate).ToListAsync();
            return list.FirstOrDefault();
        }

        public async Task<Todo> AddAsync(Todo todo)
        {
            await _context.Todos.AddAsync(todo);
            await _context.SaveChangesAsync();
            return todo;
        }

        public async Task<Todo> UpdateAsync(Todo todo)
        {
            _context.Todos.Update(todo);
            await _context.SaveChangesAsync();
            return todo;
        }

        public async Task DeleteAsync(Todo todo)
        {
            _context.Todos.Remove(todo);
            await _context.SaveChangesAsync();
        }
    }
}
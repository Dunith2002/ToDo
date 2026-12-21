using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Repositories
{
    public class TodoCommentRepository : ITodoCommentRepository
    {
        private readonly ApplicationDbContext _context;

        public TodoCommentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TodoComment>> GetByTodoIdAsync(int todoId)
        {
            return await _context.TodoComments
                .Where(c => c.TodoId == todoId)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<TodoComment?> GetByIdAsync(int todoId, int commentId)
        {
            var list = await _context.TodoComments
                .Where(c => c.Id == commentId && c.TodoId == todoId)
                .ToListAsync();

            return list.FirstOrDefault();
        }

        public async Task<int> CountByTodoIdAsync(int todoId)
        {
            return await _context.TodoComments.CountAsync(c => c.TodoId == todoId);
        }

        public async Task<TodoComment> AddAsync(TodoComment comment)
        {
            await _context.TodoComments.AddAsync(comment);
            await _context.SaveChangesAsync();       
            return comment;
        }

        public async Task<TodoComment> UpdateAsync(TodoComment comment)
        {
            _context.TodoComments.Update(comment);
            await _context.SaveChangesAsync();
            return comment;
        }

        public async Task DeleteAsync(TodoComment comment)
        {
            _context.TodoComments.Remove(comment);
            await _context.SaveChangesAsync();
        }
    }
}
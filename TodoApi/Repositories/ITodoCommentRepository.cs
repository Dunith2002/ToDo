using TodoApi.Models;

namespace TodoApi.Repositories

{
    public interface ITodoCommentRepository
    {
        Task<IEnumerable<TodoComment>> GetByTodoIdAsync(int todoId);
        Task<TodoComment?> GetByIdAsync(int todoId, int commentId);
        Task<int> CountByTodoIdAsync(int todoId);
        Task<TodoComment> AddAsync(TodoComment comment);
        Task<TodoComment> UpdateAsync(TodoComment comment);
        Task DeleteAsync(TodoComment comment);
    }
}
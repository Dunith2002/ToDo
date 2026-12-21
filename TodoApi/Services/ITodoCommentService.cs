using TodoApi.DTOs.Request;
using TodoApi.DTOs.Response;

namespace TodoApi.Services
{
    public interface ITodoCommentService
    {
        Task<IEnumerable<TodoCommentResponseDto>> GetCommentsAsync(int todoId);
        Task<TodoCommentResponseDto> GetCommentByIdAsync(int todoId, int commentId);
        Task<TodoCommentResponseDto> CreateCommentAsync(int todoId, CreateTodoCommentDto dto);
        Task<TodoCommentResponseDto> UpdateCommentAsync(int todoId, int commentId, UpdateTodoCommentDto dto);
        Task DeleteCommentAsync(int todoId, int commentId);
    }
}
using TodoApi.DTOs.Request;
using TodoApi.DTOs.Response;

namespace TodoApi.Services
{
    public interface ITodoService
    {
        Task<IEnumerable<TodoResponseDto>> GetAllTodosAsync();
        Task<TodoResponseDto?> GetTodoByIdAsync(int id);
        Task<TodoResponseDto> CreateTodoAsync(CreateTodoDto dto);
        Task<TodoResponseDto?> UpdateTodoAsync(int id, UpdateTodoDto dto);
        Task<bool> DeleteTodoAsync(int id);
    }
}
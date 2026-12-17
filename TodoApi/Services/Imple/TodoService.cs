using TodoApi.DTOs.Request;
using TodoApi.DTOs.Response;
using TodoApi.Mapper;
using TodoApi.Repositories;

namespace TodoApi.Services
{
    public class TodoService : ITodoService
    {
        private readonly ITodoRepository _todoRepository;

        public TodoService(ITodoRepository todoRepository)
        {
            _todoRepository = todoRepository;
        }

        public async Task<IEnumerable<TodoResponseDto>> GetAllTodosAsync()
        {
            var todos = await _todoRepository.GetAllAsync();
            return todos.Select(TodoMapper.MapToResponseDto);
        }

        public async Task<TodoResponseDto?> GetTodoByIdAsync(int id)
        {
            var todo = await _todoRepository.GetByIdAsync(id);
            return todo == null ? null : TodoMapper.MapToResponseDto(todo);
        }

        public async Task<TodoResponseDto> CreateTodoAsync(CreateTodoDto dto)
        {
            var todo = TodoMapper.MapToEntity(dto);
            var created = await _todoRepository.AddAsync(todo);
            return TodoMapper.MapToResponseDto(created);
        }

        public async Task<TodoResponseDto?> UpdateTodoAsync(int id, UpdateTodoDto dto)
        {
            var existing = await _todoRepository.GetByIdAsync(id);
            if (existing == null) return null;

            TodoMapper.MapToExistingEntity(dto, existing);
            var updated = await _todoRepository.UpdateAsync(existing);
            return TodoMapper.MapToResponseDto(updated);
        }

        public async Task<bool> DeleteTodoAsync(int id)
        {
            var existing = await _todoRepository.GetByIdAsync(id);
            if (existing == null) return false;

            await _todoRepository.DeleteAsync(existing);
            return true;
        }
    }
}
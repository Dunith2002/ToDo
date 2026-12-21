using TodoApi.DTOs.Request;
using TodoApi.DTOs.Response;
using TodoApi.Mapper;
using TodoApi.Repositories;
using TodoApi.Models;
using TodoApi.Exceptions.CustomExceptions;
using TodoApi.Constants;

namespace TodoApi.Services
{
    public class TodoService : ITodoService
    {
    private readonly ITodoRepository _todoRepository;
    private readonly ITodoCommentRepository _commentRepository; 


        public TodoService(ITodoRepository todoRepository, ITodoCommentRepository commentRepository)
        {
            _todoRepository = todoRepository;
            _commentRepository = commentRepository; 
        }

        public async Task<IEnumerable<TodoResponseDto>> GetAllTodosAsync()
        {
            var todos = await _todoRepository.GetAllAsync();
            return todos.Select(TodoMapper.MapToResponseDto);
        }

        public async Task<TodoResponseDto> GetTodoByIdAsync(int id)
        {
            var todo = await GetExistingTodoAsync(id);
            return TodoMapper.MapToResponseDto(todo);
        }

        public async Task<TodoResponseDto> CreateTodoAsync(CreateTodoDto dto)
        {
            await EnsureTitleIsUniqueAsync(dto.Title, excludeId: null);

            var todo = TodoMapper.MapToEntity(dto);
            var created = await _todoRepository.AddAsync(todo);
            return TodoMapper.MapToResponseDto(created);
        }

        public async Task<TodoResponseDto> UpdateTodoAsync(int id, UpdateTodoDto dto)
        {
            var existing = await GetExistingTodoAsync(id);          // 404 first...
            await EnsureTitleIsUniqueAsync(dto.Title, excludeId: id); // ...then 409

            TodoMapper.MapToExistingEntity(dto, existing);
            var updated = await _todoRepository.UpdateAsync(existing);
            return TodoMapper.MapToResponseDto(updated);
        }

        public async Task DeleteTodoAsync(int id)
        {
            var existing = await GetExistingTodoAsync(id);              

            var commentCount = await _commentRepository.CountByTodoIdAsync(id);
            if (commentCount > 0)                                       
            {
                throw new ResourceConflictException(
                    string.Format(TodoCommentMessages.Errors.TodoHasComments, id, commentCount));
            }

            await _todoRepository.DeleteAsync(existing);
        }


        private async Task<Todo> GetExistingTodoAsync(int id)
        {
            var todo = await _todoRepository.GetByIdAsync(id);
            if (todo == null)
            {
                throw new ResourceNotFoundException(string.Format(TodoMessages.Errors.TodoNotFound, id));
            }
            return todo;
        }

        private async Task EnsureTitleIsUniqueAsync(string title, int? excludeId)
        {
            var normalized = title.Trim().ToLower();

            // Repository method = Where(...).ToListAsync() + FirstOrDefault() in memory -> safe on 11g.
            // Becomes: WHERE LOWER("TITLE") = :p AND "ID" <> :id
            var duplicate = await _todoRepository.FirstOrDefaultAsync(t =>
                t.Title.ToLower() == normalized &&
                (excludeId == null || t.Id != excludeId));

            if (duplicate != null)
            {
                throw new DuplicateTodoException(string.Format(TodoMessages.Errors.DuplicateTitle, title));
            }
        }
    }
}
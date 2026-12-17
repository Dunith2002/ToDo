using TodoApi.DTOs.Request;
using TodoApi.DTOs.Response;
using TodoApi.Models;

namespace TodoApi.Mapper
{
    public class TodoMapper
    {
        public static TodoResponseDto MapToResponseDto(Todo todo)
        {
            return new TodoResponseDto
            {
                Id = todo.Id,
                Title = todo.Title,
                Description = todo.Description,
                IsCompleted = todo.IsCompleted==1,
                CreatedAt = todo.CreatedAt,
                UpdatedAt = todo.UpdatedAt
            };
        }

        public static Todo MapToEntity(CreateTodoDto createTodoDto)
        {
            return new Todo
            {
                Title = createTodoDto.Title,
                Description = createTodoDto.Description,
                IsCompleted = 0, 
                CreatedAt = DateTime.UtcNow
            };
        }

        public static void MapToExistingEntity(UpdateTodoDto updateTodoDto, Todo existingTodo)
        {
            existingTodo.Title = updateTodoDto.Title;
            existingTodo.Description = updateTodoDto.Description;
            existingTodo.IsCompleted = updateTodoDto.IsCompleted ? 1 : 0; 
            existingTodo.UpdatedAt = DateTime.UtcNow;
        }
    }
}
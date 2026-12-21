using TodoApi.DTOs.Request;
using TodoApi.DTOs.Response
;
using TodoApi.Models;

namespace TodoApi.Mapping
{
    public static class TodoCommentMapper
    {
        public static TodoCommentResponseDto MapToDto(TodoComment c) => new TodoCommentResponseDto
        {
            Id = c.Id,
            TodoId = c.TodoId,
            Author = c.Author,
            Content = c.Content,
            CreatedAt = c.CreatedAt,
            UpdatedAt = c.UpdatedAt
        };

        // todoId comes from the URL, not from the DTO
        public static TodoComment MapToEntity(int todoId, CreateTodoCommentDto dto) => new TodoComment
        {
            TodoId = todoId,                  // setting the FK value is all it takes to link it
            Author = dto.Author.Trim(),
            Content = dto.Content.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        public static void MapToExistingEntity(UpdateTodoCommentDto dto, TodoComment existing)
        {
            existing.Content = dto.Content.Trim();
            existing.UpdatedAt = DateTime.UtcNow;
        }
    }
}
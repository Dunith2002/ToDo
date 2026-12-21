using TodoApi.Constants;
using TodoApi.DTOs.Request;
using TodoApi.DTOs.Response;
using TodoApi.Exceptions.CustomExceptions;
using TodoApi.Mapping;
using TodoApi.Models;
using TodoApi.Repositories;

namespace TodoApi.Services
{
    public class TodoCommentService : ITodoCommentService
    {
        private readonly ITodoCommentRepository _commentRepository;
        private readonly ITodoRepository _todoRepository;          

        public TodoCommentService(ITodoCommentRepository commentRepository, ITodoRepository todoRepository)
        {
            _commentRepository = commentRepository;
            _todoRepository = todoRepository;
        }

        public async Task<IEnumerable<TodoCommentResponseDto>> GetCommentsAsync(int todoId)
        {
            await EnsureTodoExistsAsync(todoId);     
            var comments = await _commentRepository.GetByTodoIdAsync(todoId);
            return comments.Select(TodoCommentMapper.MapToDto);
        }

        public async Task<TodoCommentResponseDto> GetCommentByIdAsync(int todoId, int commentId)
        {
            var comment = await GetExistingCommentAsync(todoId, commentId);
            return TodoCommentMapper.MapToDto(comment);
        }

        public async Task<TodoCommentResponseDto> CreateCommentAsync(int todoId, CreateTodoCommentDto dto)
        {
            await EnsureTodoExistsAsync(todoId);       
            var comment = TodoCommentMapper.MapToEntity(todoId, dto);
            var created = await _commentRepository.AddAsync(comment);
            return TodoCommentMapper.MapToDto(created);
        }

        public async Task<TodoCommentResponseDto> UpdateCommentAsync(int todoId, int commentId, UpdateTodoCommentDto dto)
        {
            var existing = await GetExistingCommentAsync(todoId, commentId);
            TodoCommentMapper.MapToExistingEntity(dto, existing);
            var updated = await _commentRepository.UpdateAsync(existing);
            return TodoCommentMapper.MapToDto(updated);
        }

        public async Task DeleteCommentAsync(int todoId, int commentId)
        {
            var existing = await GetExistingCommentAsync(todoId, commentId);
            await _commentRepository.DeleteAsync(existing);
        }

        // ---- private helpers ----

        private async Task EnsureTodoExistsAsync(int todoId)
        {
            var todo = await _todoRepository.GetByIdAsync(todoId);
            if (todo == null)
            {
                throw new ResourceNotFoundException(string.Format(TodoMessages.Errors.TodoNotFound, todoId));
            }
        }

        private async Task<TodoComment> GetExistingCommentAsync(int todoId, int commentId)
        {
            await EnsureTodoExistsAsync(todoId);       // "todo 999 not found" is clearer than "comment not found"

            var comment = await _commentRepository.GetByIdAsync(todoId, commentId);
            if (comment == null)
            {
                throw new ResourceNotFoundException(
                    string.Format(TodoCommentMessages.Errors.CommentNotFound, commentId, todoId));
            }
            return comment;
        }
    }
}
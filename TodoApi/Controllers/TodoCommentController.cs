using Microsoft.AspNetCore.Mvc;
using TodoApi.DTOs.Request;
using TodoApi.Services;

namespace TodoApi.Controllers
{
    [Route("api/v1/todos/{todoId:int}/comments")]
    [ApiController]
    public class TodoCommentController : ControllerBase
    {
        private readonly ITodoCommentService _commentService;

        public TodoCommentController(ITodoCommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int todoId)
            => Ok(await _commentService.GetCommentsAsync(todoId));

        [HttpGet("{commentId:int}")]
        public async Task<IActionResult> GetById(int todoId, int commentId)
            => Ok(await _commentService.GetCommentByIdAsync(todoId, commentId));

        [HttpPost]
        public async Task<IActionResult> Create(int todoId, [FromBody] CreateTodoCommentDto dto)
        {
            var created = await _commentService.CreateCommentAsync(todoId, dto);
            return CreatedAtAction(nameof(GetById), new { todoId, commentId = created.Id }, created);
        }

        [HttpPut("{commentId:int}")]
        public async Task<IActionResult> Update(int todoId, int commentId, [FromBody] UpdateTodoCommentDto dto)
            => Ok(await _commentService.UpdateCommentAsync(todoId, commentId, dto));

        [HttpDelete("{commentId:int}")]
        public async Task<IActionResult> Delete(int todoId, int commentId)
        {
            await _commentService.DeleteCommentAsync(todoId, commentId);
            return NoContent();
        }
    }
}
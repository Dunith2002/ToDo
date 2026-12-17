using TodoApi.DTOs.Request;
using TodoApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace TodoApi.Controllers
{
    [Route("api/v1/todos")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        private readonly ITodoService _todoService;

        public TodoController(ITodoService todoService)
        {
            _todoService = todoService;
        }

        // GET all
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _todoService.GetAllTodosAsync());
        }

        // GET by id
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var todo = await _todoService.GetTodoByIdAsync(id);
            if (todo == null) return NotFound();
            return Ok(todo);
        }

        // POST 
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTodoDto dto)
        {
            var created = await _todoService.CreateTodoAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);   // 201 + Location header
        }

        // PUT by id
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTodoDto dto)
        {
            var updated = await _todoService.UpdateTodoAsync(id, dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        // DELETE by id
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _todoService.DeleteTodoAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
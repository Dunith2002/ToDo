using System.ComponentModel.DataAnnotations;

namespace TodoApi.DTOs.Request
{
    public class UpdateTodoDto
    {
        [Required]
        [StringLength(200, MinimumLength = 1)]   // matches VARCHAR2(200)
        public string Title { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        public bool IsCompleted { get; set; }
    }
}
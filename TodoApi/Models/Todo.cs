using System.ComponentModel.DataAnnotations.Schema;

namespace TodoApi.Models
{
    [Table("TODOS")]      
    public class Todo
    {
        [Column("ID")]
        public int Id { get; set; }

        [Column("TITLE")]
        public string Title { get; set; } = string.Empty;

        [Column("DESCRIPTION")]
        public string? Description { get; set; }

        [Column("IS_COMPLETED")]
        public int IsCompleted { get; set; }          
        [Column("CREATED_AT")]
        public DateTime CreatedAt { get; set; }

        [Column("UPDATED_AT")]
        public DateTime? UpdatedAt { get; set; }

        public ICollection<TodoComment> Comments { get; set; } = new List<TodoComment>();
    }
}
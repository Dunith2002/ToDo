using System.ComponentModel.DataAnnotations.Schema;

namespace TodoApi.Models
{
    [Table("TODO_COMMENTS")]
    public class TodoComment
    {
        [Column("ID")]
        public int Id { get; set; }

        [Column("TODO_ID")]
        public int TodoId { get; set; }                

        [Column("AUTHOR")]
        public string Author { get; set; } = string.Empty;

        [Column("CONTENT")]
        public string Content { get; set; } = string.Empty;

        [Column("CREATED_AT")]
        public DateTime CreatedAt { get; set; }

        [Column("UPDATED_AT")]
        public DateTime? UpdatedAt { get; set; }

        public Todo? Todo { get; set; }
    }
}
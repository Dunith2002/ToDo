namespace TodoApi.DTOs.Response
{
    public class TodoCommentResponseDto
    {
        public int Id { get; set; }
        public int TodoId { get; set; }
        public string Author { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
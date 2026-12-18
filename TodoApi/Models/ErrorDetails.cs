using System.Text.Json.Serialization;

namespace TodoApi.Models
{
    public class ErrorDetails
    {
        public int ResponseCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public string ErrorReason { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }

        
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Dictionary<string, string[]>? ValidationErrors { get; set; }
    }
}
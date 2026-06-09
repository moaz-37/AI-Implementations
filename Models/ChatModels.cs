using System.Runtime.Intrinsics.X86;

namespace AIIntegeration.Models
{
    public class ChatRequest
    {
        public string Message { get; set; } = string.Empty;
        public string? SystemPrompt { get; set; }
        public float Temperature { get; set; } = 0.7f;
        public List<ChatMessageVM> History { set; get; } = new();

    }
    public class ChatMessageVM
    {
        public string Role { get; set; } = "user";
        public string Content { get; set; } = string.Empty;
    }
}

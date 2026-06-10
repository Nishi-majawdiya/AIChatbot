namespace AIChatbot.Models
{
    public class Message
    {
        public int Id { get; set; }

        public Guid ConversationId { get; set; }

        public string Role { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public DateTime Timestamp { get; set; }
    }
}
using AIChatbot.Models;

namespace AIChatbot.Services
{
    public interface IOpenAIService
    {
        Task<string> GetResponseAsync(
            List<Message> conversationMessages);
    }
}
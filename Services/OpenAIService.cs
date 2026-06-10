using System.Text;
using System.Text.Json;
using AIChatbot.Models;

namespace AIChatbot.Services
{
    public class OpenAIService : IOpenAIService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public OpenAIService(
            IConfiguration configuration,
            IHttpClientFactory httpClientFactory)
        {
            _apiKey = configuration["Groq:ApiKey"]!;
            _httpClient = httpClientFactory.CreateClient();
        }

        public async Task<string> GetResponseAsync(
    List<Message> conversationMessages)
        {
            var url = "https://api.groq.com/openai/v1/chat/completions";
            var messages = conversationMessages
    .Select(m => new
    {
        role = m.Role.ToLower(),
        content = m.Content
    })
    .ToArray();

            var body = new
            {
                model = "llama-3.1-8b-instant",
                messages = messages
            };

            var request = new HttpRequestMessage(
                HttpMethod.Post,
                url);

            request.Headers.Add(
                "Authorization",
                $"Bearer {_apiKey}");

            request.Content = new StringContent(
                JsonSerializer.Serialize(body),
                Encoding.UTF8,
                "application/json");

            var response =
                await _httpClient.SendAsync(request);

            var result =
                await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(result);
            }

            using JsonDocument doc =
                JsonDocument.Parse(result);

            return doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString()!;
        }
    }
}
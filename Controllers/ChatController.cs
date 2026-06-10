using AIChatbot.Data;
using AIChatbot.Models;
using AIChatbot.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AIChatbot.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly IOpenAIService _openAIService;
        private readonly ApplicationDbContext _dbContext;

        public ChatController(
            IOpenAIService openAIService,
            ApplicationDbContext dbContext)
        {
            _openAIService = openAIService;
            _dbContext = dbContext;
        }

        // Send Message
        [HttpPost("send")]
        public async Task<IActionResult> SendMessage(
            ChatRequest request)
        {
            var conversationExists =
                await _dbContext.Conversations
                    .AnyAsync(c =>
                        c.ConversationId ==
                        request.ConversationId);

            if (!conversationExists)
            {
                _dbContext.Conversations.Add(
                    new Conversation
                    {
                        ConversationId =
                            request.ConversationId,
                        CreatedAt =
                            DateTime.UtcNow
                    });

                await _dbContext.SaveChangesAsync();
            }

            var userMessage = new Message
            {
                ConversationId =
                    request.ConversationId,
                Role = "User",
                Content = request.Message,
                Timestamp = DateTime.UtcNow
            };

            _dbContext.Messages.Add(userMessage);

            await _dbContext.SaveChangesAsync();

            var conversationMessages =
                await _dbContext.Messages
                    .Where(m =>
                        m.ConversationId ==
                        request.ConversationId)
                    .OrderBy(m =>
                        m.Timestamp)
                    .ToListAsync();

            var reply =
                await _openAIService
                    .GetResponseAsync(
                        conversationMessages);

            var assistantMessage =
                new Message
                {
                    ConversationId =
                        request.ConversationId,
                    Role = "Assistant",
                    Content = reply,
                    Timestamp =
                        DateTime.UtcNow
                };

            _dbContext.Messages.Add(
                assistantMessage);

            await _dbContext.SaveChangesAsync();

            return Ok(new
            {
                response = reply
            });
        }

        // Get Chat History
        [HttpGet("history/{conversationId}")]
        public async Task<IActionResult> GetHistory(
            Guid conversationId)
        {
            var messages =
                await _dbContext.Messages
                    .Where(m =>
                        m.ConversationId ==
                        conversationId)
                    .OrderBy(m =>
                        m.Timestamp)
                    .ToListAsync();

            return Ok(messages);
        }

        // New Chat
        [HttpPost("new")]
        public async Task<IActionResult> NewChat()
        {
            var conversation =
                new Conversation
                {
                    ConversationId =
                        Guid.NewGuid(),
                    CreatedAt =
                        DateTime.UtcNow
                };

            _dbContext.Conversations.Add(
                conversation);

            await _dbContext.SaveChangesAsync();

            return Ok(new
            {
                conversationId =
                    conversation.ConversationId
            });


        }

        // Delete Conversation
        [HttpDelete("{conversationId}")]
        public async Task<IActionResult> DeleteConversation(
            Guid conversationId)
        {
            var conversation =
                await _dbContext.Conversations
                    .FirstOrDefaultAsync(c =>
                        c.ConversationId ==
                        conversationId);

            if (conversation == null)
            {
                return NotFound(new
                {
                    message = "Conversation not found"
                });
            }

            var messages =
                await _dbContext.Messages
                    .Where(m =>
                        m.ConversationId ==
                        conversationId)
                    .ToListAsync();

            _dbContext.Messages.RemoveRange(messages);

            _dbContext.Conversations.Remove(conversation);

            await _dbContext.SaveChangesAsync();

            return Ok(new
            {
                message = "Conversation deleted successfully"
            });
        }

        [HttpGet("conversations")]
        public async Task<IActionResult> GetConversations()
        {
            var conversations = await _dbContext.Conversations
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new
                {
                    c.ConversationId,

                    Title = _dbContext.Messages
                        .Where(m => m.ConversationId == c.ConversationId &&
                                    m.Role == "User")
                        .OrderBy(m => m.Timestamp)
                        .Select(m => m.Content)
                        .FirstOrDefault()
                })
                .Where(x => x.Title != null)
                .ToListAsync();

            return Ok(conversations);
        }
    }
}
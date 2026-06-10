using Microsoft.EntityFrameworkCore;
using AIChatbot.Models;

namespace AIChatbot.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Message> Messages { get; set; }

        public DbSet<Conversation> Conversations { get; set; }
    }
}
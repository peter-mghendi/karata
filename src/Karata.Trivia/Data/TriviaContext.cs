using Karata.Runtime.Data;
using Karata.Trivia.Models;
using Microsoft.EntityFrameworkCore;

namespace Karata.Trivia.Data;

public class TriviaContext(DbContextOptions<TriviaContext> options) : KarataContext<User>(options)
{
    public DbSet<Topic> Topics => Set<Topic>();

    public DbSet<Choice> Choices => Set<Choice>();

    public DbSet<Game> Games => Set<Game>();

    public DbSet<Question> Questions => Set<Question>();
    
    public DbSet<Response> Responses => Set<Response>();
    
    public DbSet<Round> Rounds => Set<Round>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(UserConfiguration.Instance);
        modelBuilder.ApplyConfiguration(TopicConfiguration.Instance);
        modelBuilder.ApplyConfiguration(QuestionConfiguration.Instance);
        modelBuilder.ApplyConfiguration(ChoiceConfiguration.Instance);
        modelBuilder.ApplyConfiguration(GameConfiguration.Instance);
        modelBuilder.ApplyConfiguration(RoundConfiguration.Instance);
        modelBuilder.ApplyConfiguration(ResponseConfiguration.Instance);
    }
}
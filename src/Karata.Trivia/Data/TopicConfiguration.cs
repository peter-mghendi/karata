using Karata.Trivia.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Karata.Trivia.Data;

public sealed class TopicConfiguration : IEntityTypeConfiguration<Topic>
{
    private TopicConfiguration() { }

    public static readonly TopicConfiguration Instance = new();

    public void Configure(EntityTypeBuilder<Topic> builder)
    {
        builder
            .HasMany(topic => topic.Games)
            .WithOne(game => game.Topic)
            .HasForeignKey(game => game.TopicId)
            .OnDelete(DeleteBehavior.Restrict);
        builder
            .HasMany(topic => topic.Questions)
            .WithOne(question => question.Topic)
            .HasForeignKey(question => question.TopicId)
            .OnDelete(DeleteBehavior.Restrict);
        builder
            .Property(topic => topic.Id)
            .HasMaxLength(50);
        builder
            .Property(topic => topic.Title)
            .HasMaxLength(50);
        builder
            .Property(topic => topic.Description)
            .HasMaxLength(1000);
    }
}

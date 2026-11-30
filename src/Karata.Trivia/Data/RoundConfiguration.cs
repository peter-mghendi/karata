using Karata.Trivia.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Karata.Trivia.Data;

public sealed class RoundConfiguration : IEntityTypeConfiguration<Round>
{
    private RoundConfiguration() { }

    public static readonly RoundConfiguration Instance = new();

    public void Configure(EntityTypeBuilder<Round> builder)
    {
        builder
            .HasIndex(round => new { round.Id, round.QuestionId })
            .IsUnique();
        builder
            .HasIndex(round => new { round.GameId, round.Index })
            .IsUnique();
        builder
            .HasIndex(round => new { round.GameId, round.QuestionId })
            .IsUnique();
        builder
            .HasOne(round => round.Game)
            .WithMany(game => game.Rounds)
            .HasForeignKey(round => new { round.GameId, round.TopicId })
            .HasPrincipalKey(game => new { game.Id, game.TopicId })
            .OnDelete(DeleteBehavior.Restrict);
        builder
            .HasOne(round => round.Question)
            .WithMany()
            .HasForeignKey(round => new { round.QuestionId, round.TopicId })
            .HasPrincipalKey(question => new { question.Id, question.TopicId })
            .OnDelete(DeleteBehavior.Restrict);
    }
}

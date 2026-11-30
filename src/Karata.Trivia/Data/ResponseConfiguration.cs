using Karata.Trivia.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Karata.Trivia.Data;

public sealed class ResponseConfiguration : IEntityTypeConfiguration<Response>
{
    private ResponseConfiguration() { }

    public static readonly ResponseConfiguration Instance = new();

    public void Configure(EntityTypeBuilder<Response> builder)
    {
        builder.HasIndex(response => response.SubmittedAt);
        builder
            .HasIndex(response => new { response.RoundId, response.UserId })
            .IsUnique();
        builder
            .HasOne(response => response.User)
            .WithMany()
            .HasForeignKey(response => response.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        builder
            .HasOne(response => response.Choice)
            .WithMany()
            .HasForeignKey(response => new { response.ChoiceId, response.QuestionId })
            .HasPrincipalKey(choice => new { choice.Id, choice.QuestionId })
            .OnDelete(DeleteBehavior.Restrict);
        builder
            .HasOne(response => response.Round)
            .WithMany(round => round.Responses)
            .HasForeignKey(response => new { response.RoundId, response.QuestionId })
            .HasPrincipalKey(round => new { round.Id, round.QuestionId })
            .OnDelete(DeleteBehavior.Restrict);
        builder
            .HasOne<GameParticipant>()
            .WithMany()
            .HasForeignKey(response => new { response.GameId, response.UserId })
            .HasPrincipalKey(participant => new { participant.GameId, participant.UserId })
            .OnDelete(DeleteBehavior.Restrict);
    }
}

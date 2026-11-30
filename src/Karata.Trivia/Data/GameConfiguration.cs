using Karata.Trivia.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Karata.Trivia.Data;

public sealed class GameConfiguration : IEntityTypeConfiguration<Game>
{
    private GameConfiguration() { }

    public static readonly GameConfiguration Instance = new();

    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder
            .HasIndex(game => new { game.Id, game.TopicId })
            .IsUnique();
        builder
            .HasMany(game => game.Players)
            .WithMany(user => user.ParticipatedGames)
            .UsingEntity<GameParticipant>(
                right => right
                    .HasOne(participant => participant.User)
                    .WithMany()
                    .HasForeignKey(participant => participant.UserId)
                    .OnDelete(DeleteBehavior.Restrict),
                left => left
                    .HasOne(participant => participant.Game)
                    .WithMany(game => game.Participants)
                    .HasForeignKey(participant => participant.GameId)
                    .OnDelete(DeleteBehavior.Restrict),
                join =>
                {
                    join.HasKey(participant => new
                    {
                        participant.GameId,
                        participant.UserId
                    });
                });
    }
}

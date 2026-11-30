using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Karata.Cards.Data;

public sealed class GameConfiguration : IEntityTypeConfiguration<Game>
{
    private GameConfiguration() { }

    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    public static readonly GameConfiguration Instance = new();

    public void Configure(EntityTypeBuilder<Game> game)
    {
        game.Property(g => g.Status).HasConversion<string>();
        game
            .HasOne(g => g.Result)
            .WithOne()
            .HasForeignKey<GameResult>(r => r.GameId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);
        game
            .HasMany(g => g.Hands)
            .WithOne()
            .HasForeignKey(h => h.GameId)
            .OnDelete(DeleteBehavior.Cascade);

        game.OwnsOne(g => g.Request, builder => builder.ToJson());

        // Stacks are not supported
        // game.OwnsOne(g => g.Deck, builder => builder.ToJson());
        // game.OwnsOne(g => g.Pile, builder => builder.ToJson());

        game
            .Property(g => g.Deck)
            .HasConversion(
                deck => JsonSerializer.Serialize(deck.Reverse(), Options),
                json => JsonSerializer.Deserialize<Deck>(json, Options) ?? new Deck(),
                new ValueComparer<Deck>(
                    (s1, s2) => s1 != null && s2 != null && s1.SequenceEqual(s2),
                    s => s.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                    s => new Deck(s.Reverse())
                )
            );

        game
            .Property(g => g.Pile)
            .HasConversion(
                pile => JsonSerializer.Serialize(pile.Reverse(), Options),
                json => JsonSerializer.Deserialize<Pile>(json, Options) ?? new Pile(),
                new ValueComparer<Pile>(
                    (s1, s2) => s1 != null && s2 != null && s1.SequenceEqual(s2),
                    s => s.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                    s => new Pile(s.Reverse())
                )
            );

        game.Navigation(g => g.Result).AutoInclude();
        game.Navigation(g => g.Hands).AutoInclude();
    }
}

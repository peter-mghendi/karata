using System.Text.Json;
using Karata.Kit.Cards.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Karata.Cards.Data;

public sealed class TurnConfiguration : IEntityTypeConfiguration<Turn>
{
    private TurnConfiguration() { }

    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    public static readonly TurnConfiguration Instance = new();

    public void Configure(EntityTypeBuilder<Turn> turn)
    {
        turn.Property(t => t.Type).HasConversion<string>();
        turn.OwnsMany(t => t.CardsPlayed, builder => builder.ToJson());
        turn.OwnsMany(t => t.CardsPicked, builder => builder.ToJson());
        turn.OwnsOne(t => t.Request, builder => builder.ToJson());
        turn.OwnsOne(t => t.Delta, builder =>
        {
            builder.ToJson();
            builder.OwnsMany(d => d.Cards);
        });
        turn.OwnsOne(t => t.Problem, builder =>
        {
            builder.ToJson();
            builder.OwnsMany(p => p.Cards);
        });
        turn
            .Property(t => t.GameResult)
            .HasConversion(
                metadata => JsonSerializer.Serialize(metadata, Options),
                json => JsonSerializer.Deserialize<GameResult>(json, Options)!
            );
        turn
            .Property(t => t.GameSnapshot)
            .HasConversion(
                metadata => JsonSerializer.Serialize(metadata, Options),
                json => JsonSerializer.Deserialize<GameData>(json, Options) ?? new GameData()
            );
    }
}

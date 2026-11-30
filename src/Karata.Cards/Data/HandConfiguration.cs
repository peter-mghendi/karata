using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Karata.Cards.Data;

public sealed class HandConfiguration : IEntityTypeConfiguration<Hand>
{
    private HandConfiguration() { }

    public static readonly HandConfiguration Instance = new();

    public void Configure(EntityTypeBuilder<Hand> hand)
    {
        hand.Property(h => h.Status).HasConversion<string>();
        hand
            .HasMany(h => h.Turns)
            .WithOne(t => t.Hand)
            .HasForeignKey(t => t.HandId)
            .OnDelete(DeleteBehavior.Cascade);
        hand.OwnsMany(h => h.Cards, builder => builder.ToJson());
        hand.Navigation(h => h.Player).AutoInclude();
        hand.Navigation(h => h.Turns).AutoInclude();
    }
}

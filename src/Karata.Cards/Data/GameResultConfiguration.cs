using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Karata.Cards.Data;

public sealed class GameResultConfiguration : IEntityTypeConfiguration<GameResult>
{
    private GameResultConfiguration() { }

    public static readonly GameResultConfiguration Instance = new();

    public void Configure(EntityTypeBuilder<GameResult> result)
    {
        result.Property(gr => gr.ReasonType).HasConversion<string>();
        result.Property(gr => gr.ResultType).HasConversion<string>();
        result
            .HasOne(r => r.Winner)
            .WithMany()
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        result.Navigation(r => r.Winner).AutoInclude();
    }
}

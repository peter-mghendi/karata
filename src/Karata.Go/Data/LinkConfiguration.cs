using Karata.Go.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Karata.Go.Data;

public sealed class LinkConfiguration : IEntityTypeConfiguration<Link>
{
    private LinkConfiguration() { }

    public static readonly LinkConfiguration Instance = new();

    public void Configure(EntityTypeBuilder<Link> builder)
    {
        builder.HasKey(x => x.Slug);
        builder
            .HasOne(link => link.Creator)
            .WithMany()
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}

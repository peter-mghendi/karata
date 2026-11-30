using Karata.Trivia.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Karata.Trivia.Data;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    private UserConfiguration() { }

    public static readonly UserConfiguration Instance = new();

    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder
            .HasMany(user => user.CreatedGames)
            .WithOne(game => game.Creator)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

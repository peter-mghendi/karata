using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Karata.Cards.Data;

public sealed class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    private RoomConfiguration() { }

    public static readonly RoomConfiguration Instance = new();

    public void Configure(EntityTypeBuilder<Room> room)
    {
        room.Property(h => h.Visibility).HasConversion<string>();
        room.HasOne(r => r.Administrator).WithMany();
        room.HasOne(r => r.Creator).WithMany();
        room
            .HasOne(r => r.Game)
            .WithOne()
            .HasForeignKey<Game>(g => g.RoomId)
            .OnDelete(DeleteBehavior.Cascade);

        room.Navigation(r => r.Administrator).AutoInclude();
        room.Navigation(r => r.Creator).AutoInclude();
        room.Navigation(r => r.Game).AutoInclude();
    }
}

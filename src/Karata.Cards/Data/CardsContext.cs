using Karata.Runtime.Data;
using Microsoft.EntityFrameworkCore;

namespace Karata.Cards.Data;

public class CardsContext(DbContextOptions<CardsContext> options) : KarataContext<User>(options)
{
    public DbSet<Game> Games => Set<Game>();
    public DbSet<Hand> Hands => Set<Hand>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Turn> Turns => Set<Turn>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(RoomConfiguration.Instance);
        modelBuilder.ApplyConfiguration(GameConfiguration.Instance);
        modelBuilder.ApplyConfiguration(GameResultConfiguration.Instance);
        modelBuilder.ApplyConfiguration(HandConfiguration.Instance);
        modelBuilder.ApplyConfiguration(TurnConfiguration.Instance);
    }
}
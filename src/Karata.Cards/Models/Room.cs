using Karata.Kit.Cards.Models;
using static Karata.Kit.Cards.Models.HandStatus;

namespace Karata.Cards.Models;

public class Room
{
    public Guid Id { get; init; }
    public required RoomVisibility Visibility { get; set; }
    public required User Administrator { get; set; }
    public required User Creator { get; set; }
    public Game Game { get; init; } = new();
    public required DateTimeOffset CreatedAt { get; set; }

    public User? NextEligibleAdministrator => Game.Hands
        .Where(hand => hand.Player.Id != Administrator.Id)
        .Where(hand => hand.Status is Active)
        .OrderBy(hand => (int)hand.Status)
        .ThenBy(hand => hand.Id)
        .FirstOrDefault()?
        .Player;

    /// <summary>
    /// Passes administration to the next active player when the administrator isn't active: they left, or they're away.
    /// If nobody else is active, it stays put, and whoever joins next takes it.
    /// </summary>
    /// <returns>Whether the administrator changed.</returns>
    public bool EnsurePresentAdministrator()
    {
        if (Game.Hands.Any(hand => hand.Player.Id == Administrator.Id && hand.Status is Active)) return false;
        if (NextEligibleAdministrator is not { } next) return false;

        Administrator = next;
        return true;
    }

    public RoomData ToData() => new()
    {
        Id = Id,
        Visibility = Visibility,
        CreatedAt = CreatedAt,
        Administrator = Administrator,
        Creator = Creator,
        Game = Game
    };
}
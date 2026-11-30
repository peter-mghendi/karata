using static Karata.Kit.Cards.Models.HandStatus;

namespace Karata.Cards.Services;

public static class RoomAdministration
{
    /// <summary>
    /// Passes administration to the next active player when the administrator isn't active: they left, or they're away.
    /// If nobody else is active, it stays put, and whoever joins next takes it.
    /// </summary>
    /// <returns>Whether the administrator changed.</returns>
    public static bool EnsurePresent(Room room)
    {
        if (room.Game.Hands.Any(hand => hand.Player.Id == room.Administrator.Id && hand.Status is Active)) return false;
        if (room.NextEligibleAdministrator is not { } next) return false;

        room.Administrator = next;
        return true;
    }
}
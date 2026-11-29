using Karata.Kit.Cards.Models;

namespace Karata.Cards.Services;

public partial class RoomMembershipService
{
    public async Task LeaveAsync()
    {
        var room = (await context.Rooms.FindAsync(RoomId))!;
        var hand = room.Game.Hands.Single(h => h.Player.Id == CallerPlayerId);

        var removed = room.Game.Status is GameStatus.Lobby && room.Game.Hands.Count > 1;
        if (removed) room.Game.Hands.Remove(hand);
        else hand.Status = HandStatus.Inactive;

        // Leaving on your turn moves it on, so the game isn't held up.
        var passed = GameTurns.PassOver(room.Game, hand);

        // Someone present always holds administration.
        var handedOver = RoomAdministration.EnsurePresent(room);

        // Whoever is left alone in a game in progress wins by default.
        var result = GameEndings.EndByDefault(room.Game, hand);

        await context.SaveChangesAsync();

        await Caller.RemoveFromRoom(RoomId);

        var others = Hands(room.Game.HandsExceptPlayerId(CallerPlayerId));
        if (removed)
        {
            await others.RemoveHandFromRoom(RoomId, hand.Id);
            await RoomSpectators.RemoveHandFromRoom(RoomId, hand.Id);
        }
        else
        {
            await others.UpdateHandStatus(RoomId, hand.Id, hand.Status);
            await RoomSpectators.UpdateHandStatus(RoomId, hand.Id, hand.Status);
        }

        if (passed) await BroadcastTurnCommitted(room.Game);

        if (handedOver)
        {
            await others.UpdateAdministrator(RoomId, room.Administrator);
            await RoomSpectators.UpdateAdministrator(RoomId, room.Administrator);
        }

        if (result is not null) await BroadcastGameOver(room.Game, result);
    }
}
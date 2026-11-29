using Karata.Cards.Data;
using Karata.Cards.Hubs;
using Karata.Cards.Hubs.Clients;
using Karata.Cards.Support.Exceptions;
using Karata.Kit.Cards.Models;
using Microsoft.AspNetCore.SignalR;
using static Karata.Kit.Cards.Models.HandStatus;

namespace Karata.Cards.Services;

/// <summary>
/// Orchestrates turn processing: validation, delta generation, state mutation, notifications, and persistence.
/// </summary>
public class SetAwayService(
    IHubContext<PlayerHub, IPlayerClient> players,
    IHubContext<SpectatorHub, ISpectatorClient> spectators,
    CardsContext context,
    RoomMembershipServiceFactory membership,
    Guid roomId,
    string player
) : LiveRoomAwareService(players, spectators, roomId, player)
{
    public async Task ExecuteAsync(long voideeId)
    {
        var room = (await context.Rooms.FindAsync(RoomId))!;
        var hand = room.Game.Hands.Single(h => h.Id == voideeId);
        
        if (CallerPlayerId != room.Administrator.Id) throw new UnauthorizedActionException();
        if (room.Game.Status is GameStatus.Over) throw new GameOverException();

        // A lobby has no game to sit out: being marked away there gives up the seat, as if the player had left.
        if (room.Game.Status is GameStatus.Lobby)
        {
            await membership.Create(RoomId, hand.Player.Id).LeaveAsync();
            return;
        }

        hand.Status = Inactive;
        RecomputeTurn(room, hand);
        RoomAdministration.EnsurePresent(room);
        var result = GameEndings.EndByDefault(room.Game, hand);
        
        await context.SaveChangesAsync();
        
        foreach (var data in from each in room.Game.Hands select (Hand: each, Game: Enrich.ForHand(room.Game, each)))
            await Hand(data.Hand).TurnCommitted(RoomId, data.Game);

        await RoomSpectators.TurnCommitted(RoomId, room.Game);
        await Players(room.Game).UpdateAdministrator(RoomId, room.Administrator);
        await RoomSpectators.UpdateAdministrator(RoomId, room.Administrator);
        await Players(room.Game).UpdateHandStatus(RoomId, hand.Id, hand.Status);
        await RoomSpectators.UpdateHandStatus(RoomId, hand.Id, hand.Status);

        if (result is not null) await BroadcastGameOver(room.Game, result);
    }

    private static void RecomputeTurn(Room room, Hand player)
    {
        if (room.Game.CurrentHand.Id != player.Id) return;
        if (room.Game.Hands.Count(hand => hand.Status is Active) <= 1) return;
        
        room.Game.CurrentHand.Turns.Add(new Turn
        {
            Type = TurnType.Void,
            Hand = room.Game.CurrentHand,
            CreatedAt = DateTimeOffset.UtcNow
        });
        
        GameTurns.Advance(room.Game);
    }
}
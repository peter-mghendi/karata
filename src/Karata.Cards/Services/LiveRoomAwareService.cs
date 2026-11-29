using Karata.Cards.Hubs;
using Karata.Cards.Hubs.Clients;
using Karata.Kit.Cards.Models;
using Microsoft.AspNetCore.SignalR;

namespace Karata.Cards.Services;

/// <summary>
/// Base for services that need SignalR context and live room/user identification.
/// Provides helper methods to broadcast to specific subsets of clients.
/// </summary>
public abstract class LiveRoomAwareService(
    IHubContext<PlayerHub, IPlayerClient> players,
    IHubContext<SpectatorHub, ISpectatorClient> spectators,
    Guid room,
    string player
)
{
    protected readonly Guid RoomId = room;
    protected readonly string CallerPlayerId = player;

    protected IPlayerClient Caller => players.Clients.User(CallerPlayerId);
    protected ISpectatorClient RoomSpectators => spectators.Clients.Group(RoomId.ToString());

    protected IPlayerClient Hand(Hand hand) => players.Clients.User(hand.Player.Id);
    protected IPlayerClient Hands(HashSet<Hand> hands) => players.Clients.Users([..hands.Select(h => h.Player.Id)]);
    protected IPlayerClient PlayerConnection(string connection) => players.Clients.Client(connection);

    protected IPlayerClient Players(Game game) => Hands([..game.Hands.Where(hand => hand.Status is HandStatus.Active or HandStatus.Inactive)]);

    protected async Task BroadcastTurnCommitted(Game game)
    {
        foreach (var hand in game.Hands) await Hand(hand).TurnCommitted(RoomId, GameViews.ForPlayer(game, hand));
        await RoomSpectators.TurnCommitted(RoomId, GameViews.Public(game));
    }

    protected async Task BroadcastGameOver(Game game, GameResultData result)
    {
        // The game is over, so the public view is the whole game.
        await Players(game).UpdateGameStatus(RoomId, GameViews.Public(game));
        await RoomSpectators.UpdateGameStatus(RoomId, GameViews.Public(game));
        await Players(game).EndGame(RoomId, result);
        await RoomSpectators.EndGame(RoomId, result);
    }
}

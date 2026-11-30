using Karata.Cards.Data;
using Karata.Cards.Hubs;
using Karata.Cards.Hubs.Clients;
using Microsoft.AspNetCore.SignalR;

namespace Karata.Cards.Services;

public class SetAwayServiceFactory(
    IHubContext<PlayerHub, IPlayerClient> players,
    IHubContext<SpectatorHub, ISpectatorClient> spectators,
    CardsContext context,
    RoomMembershipServiceFactory membership
)
{
    public SetAwayService Create(Guid room, string player) => new(players, spectators, context, membership, room, player);
}
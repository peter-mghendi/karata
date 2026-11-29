using Karata.Cards.Data;
using Karata.Cards.Hubs.Clients;
using Karata.Cards.Services;
using Karata.Kit.Support.Exceptions;
using Karata.Runtime.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace Karata.Cards.Hubs;

[Authorize]
public class PlayerHub(
    CurrentUserService<CardsContext, User> currentUser,
    ILogger<PlayerHub> logger,
    RoomMembershipServiceFactory membership
) : Hub<IPlayerClient>
{
    public async Task JoinRoom(Guid roomId)
    {
        try
        {
            var user = await currentUser.RequireAsync();
            logger.LogDebug("User {User} is joining room {Room}.", user.Id, roomId);
            await membership.Create(roomId, user.Id).JoinAsync();
        }
        catch (KarataException exception)
        {
            await Clients.Caller.SystemMessage(roomId, exception.SystemMessage);
        }
    }

    public async Task LeaveRoom(Guid roomId)
    {
        try
        {
            var user = await currentUser.RequireAsync();
            logger.LogDebug("User {User} is leaving room {Room}.", user.Id, roomId);
            await membership.Create(roomId, user.Id).LeaveAsync();
        }
        catch (KarataException exception)
        {
            await Clients.Caller.SystemMessage(roomId, exception.SystemMessage);
        }
    }

    public async Task StartGame([FromServices] GameStartServiceFactory factory, Guid roomId)
    {
        try
        {
            var user = await currentUser.RequireAsync();
            logger.LogDebug("User {User} is starting the game in room {Room}.", user.Id, roomId);
            await factory.Create(roomId, user.Id).ExecuteAsync();
        }
        catch (KarataException exception)
        {
            await Clients.Caller.SystemMessage(roomId, exception.SystemMessage);
        }
    }

    public async Task PerformTurn([FromServices] TurnProcessingServiceFactory factory, Guid roomId, List<Card> cards)
    {
        try
        {
            var user = await currentUser.RequireAsync();
            logger.LogDebug("User {User} is performing a turn in room {Room}. Cards: {Cards}", user.Id, roomId, string.Join(", ", cards));
            await factory.Create(roomId, user.Id, Context.ConnectionId).ExecuteAsync(cards);
        }
        catch (KarataException exception)
        {
            await Clients.Caller.SystemMessage(roomId, exception.SystemMessage);
            await Clients.Caller.TurnAcknowledged(roomId);
        }
    }

    public async Task VoidTurn([FromServices] VoidTurnServiceFactory factory, Guid roomId, long voideeId)
    {
        try
        {
            var user = await currentUser.RequireAsync();
            logger.LogDebug("User {User} is voiding a turn in room {Room}. Player: {Player}", user.Id, roomId, voideeId);
            await factory.Create(roomId, user.Id).ExecuteAsync(voideeId);
        }
        catch (KarataException exception)
        {
            await Clients.Caller.SystemMessage(roomId, exception.SystemMessage);
        }
    }

    public async Task SetAway([FromServices] SetAwayServiceFactory factory, Guid roomId, long voideeId)
    {
        try
        {
            var user = await currentUser.RequireAsync();
            logger.LogDebug("User {User} is setting player - {Player} as away in room {Room}.", user.Id, voideeId, roomId);
            await factory.Create(roomId, user.Id).ExecuteAsync(voideeId);
        }
        catch (KarataException exception)
        {
            await Clients.Caller.SystemMessage(roomId, exception.SystemMessage);
        }
    }
}
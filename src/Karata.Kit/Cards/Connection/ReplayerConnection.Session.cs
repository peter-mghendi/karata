using Microsoft.AspNetCore.SignalR.Client;

namespace Karata.Kit.Cards.Connection;

public sealed partial class ReplayerConnection
{
    public sealed record SessionParameters : IUserConnection.ISessionParameters;

    public sealed class Session(Guid roomId, HubConnection hub, Action<Session> release) : IUserConnection.ISession
    {
        public HubConnection Hub { get; } = hub;
        public RoomEvents Events { get; } = new();
    
        public async Task JoinRoom(CancellationToken ct = default) =>
            await Hub.SendAsync(nameof(JoinRoom), roomId, cancellationToken: ct);
    
        public async Task Start(TimeSpan interval, CancellationToken ct = default) =>
            await Hub.SendAsync(nameof(Start), roomId, interval, cancellationToken: ct);

        public void Dispose()
        {
            release(this);
            Events.Dispose();
        }
    }
}
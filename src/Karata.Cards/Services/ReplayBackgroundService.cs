using System.Collections.Concurrent;
using Karata.Cards.Data;
using Karata.Cards.Hubs;
using Karata.Cards.Hubs.Clients;
using Microsoft.AspNetCore.SignalR;

namespace Karata.Cards.Services;

internal sealed record ReplayKey(Guid RoomId, string UserId);

internal sealed record ReplaySessionHandle(Task Task, CancellationTokenSource Cancellation);

public sealed class ReplayProcessor(IServiceScopeFactory factory, IHubContext<ReplayerHub, IReplayerClient> replayers)
{
    private readonly ConcurrentDictionary<ReplayKey, ReplaySessionHandle> _sessions = new();

    public async Task StartAsync(ReplayRequest request)
    {
        using var scope = factory.CreateScope();
        await using var context = scope.ServiceProvider.GetRequiredService<CardsContext>();

        var key = new ReplayKey(request.RoomId, request.UserId);
        if (_sessions.TryRemove(key, out var existing))
        {
            await existing.Cancellation.CancelAsync();
        }

        var replayer = replayers.Clients.User(request.UserId);
        var room = await context.Rooms.FindAsync(request.RoomId);
        var watcher = room!.Game.Hands.SingleOrDefault(hand => hand.Player.Id == request.UserId);
        var turns = room!.Game.Hands.SelectMany(hand => hand.Turns).OrderBy(turn => turn.CreatedAt).ThenBy(turn => turn.Id);

        var cts = new CancellationTokenSource();
        var runner = new ReplaySessionRunner(request, [.. turns], replayer, cts.Token);
        var task = Task.Run(() => runner.RunAsync(), cts.Token);

        _sessions[key] = new ReplaySessionHandle(task, cts);

        await Task.CompletedTask;
    }
}
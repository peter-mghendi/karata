using Karata.Kit.Common.Models;
using Karata.Kit.Trivia.Models;
using Karata.Runtime.Infrastructure;
using Karata.Trivia.Data;
using Karata.Trivia.Extensions;
using Karata.Trivia.Models;
using Karata.Trivia.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Karata.Trivia.Handlers;

public static class GameHandler
{
    private const int MaxPageSize = 20;

    public static async Task<Ok<Page<GameData>>> GetGames(
        [FromServices] TriviaContext context,
        [AsParameters] GameQuery query
    )
    {
        var limit = Math.Clamp(query.Limit, 1, MaxPageSize);
        var page = Math.Max(query.Page, 1);

        IQueryable<Game> games = context.Games;

        var total = await games.CountAsync();
        var items = await games
            .OrderByDescending(r => r.CreatedAt)
            .ThenBy(r => r.Id)
            .Skip((page - 1) * limit)
            .Take(limit)
            .Select(r => r.ToData())
            .ToListAsync();

        return TypedResults.Ok(new Page<GameData>(page, items.Count, total, items));
    }

    public static async Task<Results<CreatedAtRoute<GameData>, BadRequest>> CreateGame(
        [FromServices] CurrentUserService<TriviaContext, User> current,
        [FromServices] GameService service,
        [FromServices] ILoggerFactory loggers,
        [FromBody] GameRequest request
    )
    {
        var creator = await current.RequireAsync();
        loggers.CreateLogger(typeof(GameHandler))
            .LogInformation("User {UserId} is creating game in topic {TopicId}.", creator.Id, request.TopicId);

        try
        {
            var game = await service.CreateGame(creator, request);
            return TypedResults.CreatedAtRoute(game.ToData(), nameof(GetGame), new { id = game.Id });
        }
        catch (BadHttpRequestException)
        {
            return TypedResults.BadRequest();
        }
    }

    public static async Task<Results<Ok<GameData>, NotFound>> GetGame(
        [FromServices] TriviaContext context,
        [FromRoute] Guid id
    )
    {
        var game = await context.Games
            .Include(g => g.Topic)
            .Include(g => g.Players)
            .SingleOrDefaultAsync(g => g.Id == id);

        if (game is null) return TypedResults.NotFound();
        return TypedResults.Ok(game.ToData());
    }
}

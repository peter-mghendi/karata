using Karata.Kit.Platform.Models;
using Karata.Runtime.Infrastructure;
using Karata.Trivia.Data;
using Karata.Trivia.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Karata.Trivia.Handlers;

public static class UserHandler
{
    public static async Task<Ok<List<UserData>>> GetUsers(
        [FromServices] CurrentUserService<TriviaContext, User> current,
        [FromServices] TriviaContext context
    )
    {
        var user = await current.RequireAsync();
        return TypedResults.Ok(await context.Users
            .Where(u => u.Id != user.Id)
            .Select(u => u.ToData())
            .ToListAsync());
    }

    public static async Task<Results<Ok<UserData>, NotFound>> GetUser(
        [FromServices] TriviaContext context,
        [FromRoute] string id
    )
    {
        var user = await context.Users.FindAsync(id);
        if (user is null) return TypedResults.NotFound();

        return TypedResults.Ok(user.ToData());
    }
}

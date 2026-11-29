using Karata.Kit.Trivia.Models;
using Karata.Trivia.Data;
using Karata.Trivia.Extensions;
using Karata.Trivia.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Karata.Trivia.Handlers;

public static class TopicHandler
{
    public static async Task<Ok<List<TopicData>>> GetTopics([FromServices] TriviaContext context) =>
        TypedResults.Ok(await context.Topics.Select(t => t.ToData()).ToListAsync());

    public static async Task<Results<Ok<TopicData>, NotFound>> GetTopic(
        [FromServices] TriviaContext context,
        [FromRoute] long id
    )
    {
        var topic = await context.Topics.FindAsync(id);
        if (topic is null) return TypedResults.NotFound();

        return TypedResults.Ok(topic.ToData());
    }

    public static async Task<Results<NoContent, BadRequest, NotFound>> PutTopic(
        [FromServices] TriviaContext context,
        [FromRoute] long id,
        [FromBody] Topic topic
    )
    {
        if (id != topic.Id) return TypedResults.BadRequest();

        context.Entry(topic).State = EntityState.Modified;

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException) when (!TopicExists(context, id))
        {
            return TypedResults.NotFound();
        }

        return TypedResults.NoContent();
    }

    public static async Task<CreatedAtRoute<TopicData>> PostTopic(
        [FromServices] TriviaContext context,
        [FromBody] Topic topic
    )
    {
        context.Topics.Add(topic);
        await context.SaveChangesAsync();

        return TypedResults.CreatedAtRoute(topic.ToData(), nameof(GetTopic), new { id = topic.Id });
    }

    public static async Task<Results<NoContent, NotFound>> DeleteTopic(
        [FromServices] TriviaContext context,
        [FromRoute] long id
    )
    {
        var topic = await context.Topics.FindAsync(id);
        if (topic is null) return TypedResults.NotFound();

        context.Topics.Remove(topic);
        await context.SaveChangesAsync();

        return TypedResults.NoContent();
    }

    private static bool TopicExists(TriviaContext context, long id) => context.Topics.Any(e => e.Id == id);
}

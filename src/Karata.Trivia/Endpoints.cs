using Karata.Trivia.Handlers;
using Karata.Trivia.Security;

namespace Karata.Trivia;

public static class Endpoints
{
    extension(IEndpointRouteBuilder endpoints)
    {
        public void MapEndpoints()
        {
            var api = endpoints.MapGroup("/api")
                .RequireAuthorization();

            var games = api.MapGroup("/games");
            games.MapGet("", GameHandler.GetGames)
                .WithName(nameof(GameHandler.GetGames))
                .RequireAuthorization(nameof(GamePolicy.QueryGames));
            games.MapPost("", GameHandler.CreateGame)
                .WithName(nameof(GameHandler.CreateGame));
            games.MapGet("/{id:guid}", GameHandler.GetGame)
                .WithName(nameof(GameHandler.GetGame));

            var rounds = api.MapGroup("/games/{identifier:guid}/rounds");
            rounds.MapGet("", RoundHandler.GetRounds)
                .WithName(nameof(RoundHandler.GetRounds));
            rounds.MapGet("/{index:int}", RoundHandler.GetRound)
                .WithName(nameof(RoundHandler.GetRound));

            var responses = api.MapGroup("/games/{identifier:guid}/rounds/{index:int}/responses");
            responses.MapPost("", ResponseHandler.PostResponse)
                .WithName(nameof(ResponseHandler.PostResponse));

            var topics = api.MapGroup("/topics");
            topics.MapGet("", TopicHandler.GetTopics)
                .WithName(nameof(TopicHandler.GetTopics))
                .AllowAnonymous();
            topics.MapGet("/{id:long}", TopicHandler.GetTopic)
                .WithName(nameof(TopicHandler.GetTopic));
            topics.MapPut("/{id:long}", TopicHandler.PutTopic)
                .WithName(nameof(TopicHandler.PutTopic))
                .RequireAuthorization(nameof(TopicPolicy.ManageTopics));
            topics.MapPost("", TopicHandler.PostTopic)
                .WithName(nameof(TopicHandler.PostTopic))
                .RequireAuthorization(nameof(TopicPolicy.ManageTopics));
            topics.MapDelete("/{id:long}", TopicHandler.DeleteTopic)
                .WithName(nameof(TopicHandler.DeleteTopic))
                .RequireAuthorization(nameof(TopicPolicy.ManageTopics));

            var users = api.MapGroup("/users");
            users.MapGet("", UserHandler.GetUsers)
                .WithName(nameof(UserHandler.GetUsers));
            users.MapGet("/{id}", UserHandler.GetUser)
                .WithName(nameof(UserHandler.GetUser));
        }
    }
}

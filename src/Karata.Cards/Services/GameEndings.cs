using Karata.Kit.Cards.Models;

namespace Karata.Cards.Services;

public static class GameEndings
{
    /// <summary>
    /// Ends a game in progress once only one player is still active: they win by default.
    /// </summary>
    /// <param name="game">The game to end.</param>
    /// <param name="departed">The hand that just left or was marked away. The result goes on a turn of theirs, so a replay ends too.</param>
    /// <returns>The result, if the game ended.</returns>
    public static GameResultData? EndByDefault(Game game, Hand departed)
    {
        if (game.Status is not GameStatus.Ongoing) return null;
        if (game.Hands.Where(hand => hand.Status is HandStatus.Active).ToList() is not [var last]) return null;

        var data = GameResultData.WinByDefault(last.Player);
        game.Result = new GameResult
        {
            Winner = last.Player,
            Reason = data.Reason,
            ReasonType = data.ReasonType,
            ResultType = data.ResultType,
            CompletedAt = data.CompletedAt
        };
        game.Status = GameStatus.Over;

        departed.Turns.Add(new Turn
        {
            Type = TurnType.Void,
            Hand = departed,
            CreatedAt = data.CompletedAt,
            GameResult = game.Result,
            GameSnapshot = game.ToData()
        });

        return data;
    }
}
using Karata.Kit.Cards.Models;
using static Karata.Kit.Cards.Models.HandStatus;

namespace Karata.Cards.Services;

public static class GameTurns
{
    extension(Game game)
    {
        public void AdvanceTurn() => Advance(game);
    }
    
    /// <summary>
    /// Moves the turn on when the hand to play has just left or been marked away, so the game isn't held up waiting for them.
    /// </summary>
    /// <returns>Whether the turn moved.</returns>
    public static bool PassOver(Game game, Hand departed)
    {
        if (game.Status is not GameStatus.Ongoing) return false;
        if (game.CurrentHand.Id != departed.Id) return false;
        if (game.Hands.Count(hand => hand.Status is Active) <= 1) return false;

        game.CurrentHand.Turns.Add(new Turn
        {
            Type = TurnType.Void,
            Hand = game.CurrentHand,
            CreatedAt = DateTimeOffset.UtcNow
        });

        Advance(game);
        return true;
    }

    /// <summary>
    ///  Encapsulates logic to determine the next playable turn in a game.
    /// </summary>
    /// <remarks>
    /// - Does not validate against games with insufficient playable turns.
    /// - Assumes that the current turn has already been added, and will start evaluating the following turn.
    /// </remarks>
    public static void Advance(Game game)
    {
        var skip = game.CurrentHand.Turns.LastOrDefault()?.Delta?.Advance ?? 1;

        // process skip turns, counting only connected hands.
        while (skip > 0)
        {
            game.CurrentTurn = game.NextTurn;
            switch (game.CurrentHand.Status)
            {
                case Active:
                    if (--skip > 0)
                    {
                        game.CurrentHand.Turns.Add(new Turn
                        {
                            Type = TurnType.Skip,
                            Hand = game.CurrentHand,
                            CreatedAt = DateTimeOffset.UtcNow
                        });
                    }

                    break;
                case Inactive:
                    game.CurrentHand.Turns.Add(new Turn
                    {
                        Type = TurnType.Void,
                        Hand = game.CurrentHand,
                        CreatedAt = DateTimeOffset.UtcNow
                    });

                    break;
            }
        }

        // correct to the next available player
        while (game.CurrentHand.Status is Inactive)
        {
            game.CurrentHand.Turns.Add(new Turn
            {
                Type = TurnType.Void,
                Hand = game.CurrentHand,
                CreatedAt = DateTimeOffset.UtcNow
            });
            game.CurrentTurn = game.NextTurn;
        }
    }
}
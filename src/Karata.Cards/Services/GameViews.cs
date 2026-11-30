using Karata.Kit.Cards.Models;

namespace Karata.Cards.Services;

/// <summary>
/// What each viewer may see of a game. The server stores every card; these decide what leaves it.
/// Once a game is over, nothing is hidden from anyone.
/// </summary>
public static class GameViews
{
    /// <summary>The game as one player sees it: their own cards, but no other hand and not the deck.</summary>
    public static GameData ForPlayer(Game game, Hand player) => Hide(game.ToData(), visible: player.Id);

    /// <summary>The game as anyone without a seat sees it: no hand and not the deck.</summary>
    public static GameData Public(Game game) => Hide(game.ToData(), visible: null);

    public static RoomData ForPlayer(Room room, Hand player) => room.ToData(ForPlayer(room.Game, player));

    public static RoomData Public(Room room) => room.ToData(Public(room.Game));

    private static GameData Hide(GameData game, long? visible)
    {
        if (game.Status is GameStatus.Over) return game;

        return game with
        {
            Deck = new Deck(Enumerable.Repeat(new Card(), game.Deck.Count)),
            Hands =
            [
                ..game.Hands.Select(hand => hand.Id == visible
                    ? hand
                    : hand with { Cards = [..Enumerable.Repeat(new Card(), hand.Cards.Count)] })
            ]
        };
    }
}

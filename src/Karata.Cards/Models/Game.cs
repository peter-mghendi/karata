using System.ComponentModel.DataAnnotations.Schema;
using Karata.Kit.Cards.Models;
using static Karata.Kit.Cards.Models.CardRequestLevel;
using static Karata.Pips.Card.CardFace;

namespace Karata.Cards.Models;

public class Game
{
    public int Id { get; set; }

    public GameStatus Status { get; set; }
    public bool IsReversed { get; set; }

    public Card? Request { get; set; }

    public CardRequestLevel RequestLevel => Request switch
    {
        null => NoRequest,
        { Face: None } => SuitRequest,
        { Face: not None } => CardRequest
    };

    public uint Pick { get; set; }
    public int CurrentTurn { get; set; }

    public int NextTurn => IsReversed ? (CurrentTurn - 1 + Hands.Count) % Hands.Count : (CurrentTurn + 1) % Hands.Count;

    public Deck Deck { get; init; } = Deck.Standard;
    public Pile Pile { get; init; } = new();

    public GameResult? Result { get; set; }

    public Guid RoomId { get; set; }

    public List<Hand> Hands { get; set; } = [];

    [NotMapped] public Hand CurrentHand => Hands[CurrentTurn];

    public HashSet<Hand> HandsExceptPlayerId(string playerId) => Hands.Where(h => h.Player.Id != playerId).ToHashSet();

    /// <summary>The whole game, with every card real. Never send this as it is: send a view from <see cref="Services.GameViews"/>.</summary>
    public GameData ToData() => new()
    {
        IsReversed = IsReversed,
        Status = Status,
        Request = Request,
        Pick = Pick,
        CurrentTurn = CurrentTurn,
        Deck = new Deck(Deck.Reverse()),
        Pile = new Pile(Pile.Reverse()),
        Hands = [..Hands.Select(hand => hand.ToData() with { Cards = [..hand.Cards] })],
        Result = Result?.ToData(),
    };
}
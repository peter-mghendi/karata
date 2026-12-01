using Karata.Pips;
using static Karata.Pips.Card.CardFace;

namespace Karata.Surface.Extensions;

public static class CardExtensions
{
    extension(Card card)
    {
        public string ImageSource(bool faceUp = true)
        {
            if (!faceUp) return "_content/Karata.Surface/img/cards/Back.svg";
        
            return card is { Face: Joker }
                ? $"_content/Karata.Surface/img/cards/{card.Suit.ToString()}.svg"
                : $"_content/Karata.Surface/img/cards/{card.Face.ToString()}{card.Suit.ToString()}.svg";
        }
    }
}
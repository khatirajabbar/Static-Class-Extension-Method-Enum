namespace ConsoleApp14;

public class CardService : ICardService
{
    private static Card[] Cards =[];

    public Card AddCard(Card card)
    {
        Array.Resize(ref Cards, Cards.Length + 1);
        Cards[Cards.Length - 1] = card;
        return card;
    }
    public Card this[string cardNumber]
    {
        get
        {
            foreach (var item in Cards)
            {
                if (item.CardNumber == cardNumber)
                    return item;
            }
            return null;
        }
    }
}
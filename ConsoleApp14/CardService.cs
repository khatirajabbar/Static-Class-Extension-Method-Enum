namespace ConsoleApp14;
public class CardService : ICardService
{
    private static Card[] Cards = [];

    public bool AddCard(Card card)
    {
        foreach (var existingCard in Cards)
        {
            if (existingCard.CardNumber == card.CardNumber)
            {
                Console.WriteLine("ERROR: Card number already exists!");
                return false;
            }
        }
        Array.Resize(ref Cards, Cards.Length + 1);
        Cards[Cards.Length - 1] = card;
        return true;
    }

    public Card this[string cardNumber]
    {
        get
        {
            foreach (var item in Cards)
            {
                if (item.CardNumber == cardNumber) return item;
            }
            return null;
        }
    }
}
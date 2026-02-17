namespace ConsoleApp14;

public interface ICardService
{
    public Card AddCard(Card card);
    Card this[string s] { get; }
}
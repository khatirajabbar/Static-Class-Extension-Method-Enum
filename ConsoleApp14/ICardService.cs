namespace ConsoleApp14;

public interface ICardService
{
    public bool AddCard(Card card);
    Card? this[string s] { get; }
}
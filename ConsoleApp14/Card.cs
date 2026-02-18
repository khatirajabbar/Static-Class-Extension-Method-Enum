namespace ConsoleApp14;

public abstract class Card
{
    public int Id;
    public decimal Balance;
    public decimal Bonus;
    public Bank BankName;
    private string _cardNumber;

    public string CardNumber
    {
        get => _cardNumber;
        set
        {
            if (value.Length == 16) _cardNumber = value;
            else throw new ("Invalid card number.");
        }
        
    }

    public abstract bool WithDraw(decimal amount);
}
    
    

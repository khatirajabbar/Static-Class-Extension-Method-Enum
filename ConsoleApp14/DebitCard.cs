namespace ConsoleApp14;

public sealed class DebitCard : Card
{
    public override bool WithDraw(decimal amount)
    {
        if (Balance >= amount)
        {
            Balance -= amount;
            return true;
        }
        return false;
    }
    public override string ToString()
    {
        return $" Card ID: {Id}, Balance: {Balance}, Bonus: {Bonus}, Bank Name: {BankName}";
    }
    
    
    
    
    
}

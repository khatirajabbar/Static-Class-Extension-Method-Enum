namespace ConsoleApp14;

public class CreditCard : Card
{   
    private decimal _limit;
    public decimal Limit 
    {
        get
        {
            return _limit;
        }
        set
        { if(value >= 0)
            _limit = value;
        } 
    }
    override public bool WithDraw(decimal amount)
    {
        if (Balance >= amount)
        {
            Balance -= amount;
            return true;
        }
        else if (Balance + Limit >= amount)
        {
            amount -= Balance;
            Balance = 0;
            Limit -= amount;
            return true;
        }
        return false;
    }

    public override string ToString()
    {
        return $" Card ID: {Id}, Balance: {Balance}, Bonus: {Bonus}, Bank Name: {BankName},  Credit Card Limit {Limit}";
    }
}
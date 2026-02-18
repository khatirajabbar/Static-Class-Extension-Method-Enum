namespace ConsoleApp14;

public sealed class CreditCard : Card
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
   public override bool WithDraw(decimal amount)
    {
        if (Balance >= amount)
        {
            Balance -= amount;
            return true;
        }
        else if (Balance + Limit >= amount)
        {
            decimal diff = amount - Balance;
            Balance = 0;
            Limit -= diff;
            return true;
        }
        return false;
    }

    public override string ToString()
    {
        return $" Card ID: {Id}, Balance: {Balance}, Bonus: {Bonus}, Bank Name: {BankName},  Credit Card Limit {Limit}";
    }
}
namespace ConsoleApp14;

public static class CardExtensions
{
    public static string MaskCardNumber(this Card card)
    {
        return $"{card.CardNumber.Substring(0, 4)} **** **** {card.CardNumber.Substring(12, 4)}";
    }

    public static void ExpenseWithBonus(this Card card, decimal amount)
    {
        if (card.WithDraw(amount))
        {
            decimal bonusRate;
            switch (card.BankName)
            {
                case Bank.ABB:
                    bonusRate = 0.02m;
                    break;
                case Bank.Leo:
                    bonusRate = 0.04m;
                    break;
                case Bank.Kapital:
                    bonusRate = 0.05m;
                    break;
                default:
                    bonusRate = 0;
                    break;
            }
        }
    }
}
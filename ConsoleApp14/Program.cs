
namespace ConsoleApp14;


class Program
{
    static void Main(string[] args)
    {
        DebitCard[] debitCards = new DebitCard[5]
        {
            new DebitCard { Balance = 10000, BankName = Bank.ABB, Bonus = 500, CardNumber = "1234567890123456", Id = 1 },
            new DebitCard { Balance = 500, BankName = Bank.Leo, Bonus = 200, CardNumber = "1234567890123456", Id = 1 },
            new DebitCard { Balance = 1000, BankName = Bank.Kapital, Bonus = 50, CardNumber = "1234567890123456", Id = 1 },
            new DebitCard { Balance = 800, BankName = Bank.ABB, Bonus = 150, CardNumber = "1234567890123456", Id = 1 },
            new DebitCard { Balance = 300, BankName = Bank.Leo, Bonus = 250, CardNumber = "1234567890123456", Id = 1 }
        };
        
        ICardService cardService = new CardService();
        Card searchCard = cardService["1234567812345678"];
        Console.WriteLine(searchCard);
    }
}
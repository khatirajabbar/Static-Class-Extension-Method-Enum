namespace ConsoleApp14;

class Program
{
    static void Main(string[] args)
    {
        ICardService cardService = new CardService();
        DebitCard card1 = new DebitCard { Id = 1, Balance = 500m, BankName = Bank.ABB, CardNumber = "1111222233334444" };
        DebitCard card2 = new DebitCard { Id = 2, Balance = 1000m, BankName = Bank.Leo, CardNumber = "5555666677778888" };
        
        cardService.AddCard(card1);
        cardService.AddCard(card2);
        DebitCard duplicateCard = new DebitCard { Id = 3, CardNumber = "1111222233334444" };
        bool isAdded = cardService.AddCard(duplicateCard); 

        if (isAdded) 
            Console.WriteLine("Card added.");
        else 
            Console.WriteLine("Card is already in the system. It can't be added.");
        Card searchCard = cardService["1111222233334444"];
        if (searchCard != null)
         {
            Console.WriteLine($"Balance of founded card: {searchCard.Balance} AZN");
         }
    }
}
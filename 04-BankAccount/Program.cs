namespace BankApp;

class Program
{
    static void Main(string[] args)
    {
        BankAccount account = new BankAccount { AccountNumber = "ACC001" };
        
        Console.WriteLine("=== Bank Account Transactions ===");
        Console.WriteLine($"Account: {account.AccountNumber} | Initial Balance: ");
        
        account.Deposit(1000);
        account.Withdraw(300);
        account.Deposit(500);
        account.Withdraw(1500);
        account.Withdraw(200);
        account.Deposit(-100);
        
        Console.WriteLine($"\nFinal Balance: ");
    }
}

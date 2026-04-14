namespace TransferApp;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Bank Transfer System ===\n");
        
        BankAccount acc1 = new BankAccount { AccountNumber = "ACC001" };
        BankAccount acc2 = new BankAccount { AccountNumber = "ACC002" };
        
        Console.WriteLine("--- Initial Deposits ---");
        acc1.Deposit(1000);
        acc2.Deposit(500);
        
        Console.WriteLine("\n--- Transfer Operations ---");
        
        acc1.Transfer(acc2, 300);
        acc1.Transfer(acc2, 200);
        acc1.Transfer(acc2, 1000);
        
        // Test null check
        Console.WriteLine("\n--- Testing Null Target ---");
        acc1.Transfer(null, 100);
        
        Console.WriteLine("\n--- Final Balances ---");
        Console.WriteLine($"[{acc1.AccountNumber}] Final Balance: ");
        Console.WriteLine($"[{acc2.AccountNumber}] Final Balance: ");
    }
}

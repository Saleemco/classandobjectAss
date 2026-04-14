namespace TransferApp;

public class BankAccount
{
    public string AccountNumber { get; set; } = string.Empty;
    public double Balance { get; private set; }

    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            Balance += amount;
            Console.WriteLine($"[{AccountNumber}] Deposited:  | Balance: ");
        }
        else
        {
            Console.WriteLine($"[{AccountNumber}] Error: Deposit amount must be positive");
        }
    }

    public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine($"[{AccountNumber}] Error: Withdrawal amount must be positive");
            return;
        }
        
        if (amount <= Balance)
        {
            Balance -= amount;
            Console.WriteLine($"[{AccountNumber}] Withdrew:  | Balance: ");
        }
        else
        {
            Console.WriteLine($"[{AccountNumber}] Insufficient funds! Balance: , Requested: ");
        }
    }

    public void Transfer(BankAccount target, double amount)
    {
        if (target == null)
        {
            Console.WriteLine("[Error] Target account cannot be null");
            return;
        }
        
        if (amount <= 0)
        {
            Console.WriteLine("[Error] Transfer amount must be positive");
            return;
        }
        
        if (amount <= Balance)
        {
            Balance -= amount;
            target.Balance += amount;
            Console.WriteLine($"\n[TRANSFER]  from {AccountNumber} to {target.AccountNumber}");
            Console.WriteLine($"  Source [{AccountNumber}]: ");
            Console.WriteLine($"  Target [{target.AccountNumber}]: ");
        }
        else
        {
            Console.WriteLine($"[TRANSFER FAILED] Insufficient funds in {AccountNumber}");
        }
    }
}

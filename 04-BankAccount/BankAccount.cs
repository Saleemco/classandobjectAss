namespace BankApp;

public class BankAccount
{
    public string AccountNumber { get; set; } = string.Empty;
    public double Balance { get; private set; }

    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            Balance += amount;
            Console.WriteLine($"[Deposit]  added. Account: {AccountNumber} | Balance: ");
        }
        else
        {
            Console.WriteLine("[Error] Deposit amount must be positive.");
        }
    }

    public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("[Error] Withdrawal amount must be positive.");
            return;
        }
        
        if (amount <= Balance)
        {
            Balance -= amount;
            Console.WriteLine($"[Withdraw]  deducted. Account: {AccountNumber} | Balance: ");
        }
        else
        {
            Console.WriteLine($"[Error] Insufficient funds in Account: {AccountNumber}. Current Balance: , Requested: ");
        }
    }
}

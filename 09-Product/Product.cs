namespace ProductApp;

public class Product
{
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public double Price { get; set; }

    public void UpdateStock(int amount)
    {
        Quantity += amount;
        string action = amount > 0 ? "INCREASED" : "DECREASED";
        Console.WriteLine($"[{action}] {Name}: {Math.Abs(amount)} units. New Stock: {Quantity}");
    }
}

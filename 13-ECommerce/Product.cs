namespace CartApp;

public class Product
{
    public string Name { get; set; } = string.Empty;
    public double Price { get; set; }

    public void DisplayInfo()
    {
        Console.WriteLine($"  - {Name}: ");
    }
}

namespace RectangleApp;

class Program
{
    static void Main(string[] args)
    {
        Rectangle r1 = new Rectangle { Length = 10, Width = 5 };
        Rectangle r2 = new Rectangle { Length = 7.5, Width = 3.2 };

        Console.WriteLine("=== Rectangle Areas ===");
        Console.WriteLine($"Rectangle 1 (Length: {r1.Length}, Width: {r1.Width}) - Area: {r1.CalculateArea()}");
        Console.WriteLine($"Rectangle 2 (Length: {r2.Length}, Width: {r2.Width}) - Area: {r2.CalculateArea()}");
    }
}

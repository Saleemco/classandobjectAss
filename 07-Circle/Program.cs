namespace CircleApp;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Circle Calculations ===");
        
        Circle c1 = new Circle { Radius = 5 };
        Circle c2 = new Circle { Radius = 10.5 };
        Circle c3 = new Circle { Radius = 3.75 };

        DisplayCircleInfo(c1);
        DisplayCircleInfo(c2);
        DisplayCircleInfo(c3);
    }

    static void DisplayCircleInfo(Circle c)
    {
        Console.WriteLine($"\nRadius: {c.Radius}");
        Console.WriteLine($"  Area: {c.CalculateArea():F2}");
        Console.WriteLine($"  Circumference: {c.CalculateCircumference():F2}");
    }
}

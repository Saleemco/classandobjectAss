namespace CalculatorApp;

class Program
{
    static void Main(string[] args)
    {
        Calculator calc = new Calculator();
        
        Console.WriteLine("=== Calculator Operations ===\n");
        
        double num1 = 10, num2 = 5;
        
        Console.WriteLine($"Numbers: {num1} and {num2}");
        Console.WriteLine($"Add:       {calc.Add(num1, num2)}");
        Console.WriteLine($"Subtract:  {calc.Subtract(num1, num2)}");
        Console.WriteLine($"Multiply:  {calc.Multiply(num1, num2)}");
        Console.WriteLine($"Divide:    {calc.Divide(num1, num2)}");
        
        Console.WriteLine("\n--- Testing Division by Zero ---");
        Console.WriteLine($"10 / 0 = {calc.Divide(10, 0)}");
        
        Console.WriteLine("\n--- Additional Calculations ---");
        Console.WriteLine($"25 * 4 = {calc.Multiply(25, 4)}");
        Console.WriteLine($"100 - 30 = {calc.Subtract(100, 30)}");
    }
}

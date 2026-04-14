namespace CarApp;

public class Car
{
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }

    public void StartCar()
    {
        Console.WriteLine($"{Brand} {Model} ({Year}) is starting... Vroom!");
    }
}

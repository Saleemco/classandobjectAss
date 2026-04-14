namespace CarApp;

class Program
{
    static void Main(string[] args)
    {
        Car car1 = new Car { Brand = "Toyota", Model = "Corolla", Year = 2023 };
        Car car2 = new Car { Brand = "Honda", Model = "Civic", Year = 2022 };

        Console.WriteLine("=== Starting Cars ===");
        car1.StartCar();
        car2.StartCar();
    }
}

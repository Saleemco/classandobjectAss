namespace VehicleApp;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Vehicle Management System (OOP) ===\n");
        
        Vehicle car = new Car { Brand = "Toyota", Speed = 120 };
        Vehicle bike = new Bike { Brand = "Trek", Speed = 25 };
        Vehicle sportsCar = new Car { Brand = "Ferrari", Speed = 280 };
        Vehicle mountainBike = new Bike { Brand = "Giant", Speed = 35 };
        
        Console.WriteLine("--- Vehicle Movements ---\n");
        
        car.Move();
        bike.Move();
        sportsCar.Move();
        mountainBike.Move();
        
        Console.WriteLine("\n--- Vehicle Details ---");
        DisplayVehicleInfo(car);
        DisplayVehicleInfo(bike);
        DisplayVehicleInfo(sportsCar);
        DisplayVehicleInfo(mountainBike);
    }
    
    static void DisplayVehicleInfo(Vehicle v)
    {
        string typeName = v?.GetType().Name ?? "Unknown";
        string brand = v?.Brand ?? "Unknown";
        int speed = v?.Speed ?? 0;
        Console.WriteLine($"Type: {typeName}, Brand: {brand}, Speed: {speed} km/h");
    }
}

namespace VehicleApp;

public class Bike : Vehicle
{
    public override void Move()
    {
        Console.WriteLine($""{Brand}"" bike is pedaling on the path at {Speed} km/h");
    }
}

namespace VehicleApp;

public class Car : Vehicle
{
    public override void Move()
    {
        Console.WriteLine($""{Brand}"" car is driving on the road at {Speed} km/h");
    }
}

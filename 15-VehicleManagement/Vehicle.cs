namespace VehicleApp;

public abstract class Vehicle
{
    public string Brand { get; set; } = string.Empty;
    public int Speed { get; set; }

    public abstract void Move();
}

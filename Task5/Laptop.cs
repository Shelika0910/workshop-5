public class Laptop : ElectronicDevice
{
    // Constructor using base class constructor
    public Laptop(string brand, double price) : base(brand, price)
    {
    }

    // Extra method
    public void TurnOnBattery()
    {
        Console.WriteLine("Laptop battery is now turned on.");
    }

    // Override ShowInfo()
    public override void ShowInfo()
    {
        Console.WriteLine("Laptop Information:");
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Price: ${Price}");
    }
}

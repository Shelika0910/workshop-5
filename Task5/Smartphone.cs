public class Smartphone : ElectronicDevice
{
    // Constructor using base class constructor
    public Smartphone(string brand, double price) : base(brand, price)
    {
    }

    // Extra method
    public void EnableCamera()
    {
        Console.WriteLine("Smartphone camera is now enabled.");
    }

    // Override ShowInfo()
    public override void ShowInfo()
    {
        Console.WriteLine("Smartphone Information:");
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Price: ${Price}");
    }
}

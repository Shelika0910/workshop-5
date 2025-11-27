class Program
{
    static void Main(string[] args)
    {
        // Car object
        Car car = new Car();
        Console.WriteLine("=== Car ===");
        car.Display();
        car.StartEngine();
        car.StopEngine();

        Console.WriteLine();

        // Bike object
        Bike bike = new Bike();
        Console.WriteLine("=== Bike ===");
        bike.Display();
        bike.StartEngine();
        bike.StopEngine();

        Console.ReadLine();
    }
}

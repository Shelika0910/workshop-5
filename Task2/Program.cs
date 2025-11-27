class Program
{
    static void Main(string[] args)
    {
        // Car object
        Car car = new Car()
        {
            Brand = "Toyota",
            Speed = 180,
            Seats = 5
        };

        // Motorcycle object
        Motorcycle bike = new Motorcycle()
        {
            Brand = "Yamaha",
            Speed = 120,
            HasCarrier = true
        };

        // Demonstrate code reusability (using base class methods)
        Console.WriteLine("=== Car Details ===");
        car.Start();
        car.DisplayInfo();
        car.Stop();

        Console.WriteLine("\n=== Motorcycle Details ===");
        bike.Start();
        bike.DisplayInfo();
        bike.Stop();

        Console.ReadLine();
    }
}

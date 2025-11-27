class Program
{
    static void Main(string[] args)
    {
        // Create store object
        ElectronicsStore store = new ElectronicsStore();

        // Create devices
        Laptop laptop = new Laptop("Dell", 1200.50);
        Smartphone phone = new Smartphone("Samsung", 850.75);

        // Add devices to the store
        store.AddDevice(laptop);
        store.AddDevice(phone);

        // Show details of all devices
        store.ShowAllDeviceDetails();

        Console.ReadLine();
    }
}

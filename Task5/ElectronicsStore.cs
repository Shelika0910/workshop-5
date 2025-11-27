using System;
using System.Collections.Generic;

public class ElectronicsStore
{
    // List to store ElectronicDevice objects
    private List<ElectronicDevice> devices = new List<ElectronicDevice>();

    // Add device to the store
    public void AddDevice(ElectronicDevice device)
    {
        devices.Add(device);
        Console.WriteLine($"{device.Brand} added to the store.");
    }

    // Remove device from the store
    public void RemoveDevice(ElectronicDevice device)
    {
        if (devices.Contains(device))
        {
            devices.Remove(device);
            Console.WriteLine($"{device.Brand} removed from the store.");
        }
        else
        {
            Console.WriteLine("Device not found in the store.");
        }
    }

    // Display all devices and call specific child methods
    public void ShowAllDeviceDetails()
    {
        Console.WriteLine("\n--- Store Device List ---");

        foreach (var device in devices)
        {
            // Call overridden ShowInfo()
            device.ShowInfo();

            // Downcasting to call subclass-specific methods
            if (device is Laptop laptop)
            {
                laptop.TurnOnBattery();   // Child-specific method
            }
            else if (device is Smartphone phone)
            {
                phone.EnableCamera();     // Child-specific method
            }

            Console.WriteLine(); // spacing
        }
    }
}

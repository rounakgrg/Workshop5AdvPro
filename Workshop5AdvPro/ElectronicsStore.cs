using System;
using System.Collections.Generic;

namespace Workshop5AdvPro
{
    internal class ElectronicsStore
    {
        private readonly List<ElectronicDevice> _devices = new();

        public void AddDevice(ElectronicDevice device)
        {
            if (device == null) throw new ArgumentNullException(nameof(device));
            if (_devices.Contains(device)) return;
            _devices.Add(device);
        }

        public bool RemoveDevice(ElectronicDevice device)
        {
            if (device == null) throw new ArgumentNullException(nameof(device));
            return _devices.Remove(device);
        }

        public void ShowAllDeviceDetails()
        {
            if (_devices.Count == 0)
            {
                Console.WriteLine("No devices in the store.");
                return;
            }

            Console.WriteLine("Devices in store:");
            foreach (var device in _devices)
            {
                // Display base-class info
                device.ShowInfo();

                // Downcast and call child-specific behavior
                if (device is Laptop laptop)
                {
                    laptop.TurnOnBattery();
                }
                else if (device is Smartphone phone)
                {
                    phone.EnableCamera();
                }

                Console.WriteLine("-----");
            }
        }
    }
}
using System;

namespace Workshop5AdvPro
{
    internal class Smartphone : ElectronicDevice
    {
        public Smartphone(string brand, decimal price) : base(brand, price)
        {
        }

        public void EnableCamera()
        {
            Console.WriteLine($"{Brand} smartphone camera enabled.");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Smartphone - Brand: {Brand}, Price: {Price:C}");
        }
    }
}
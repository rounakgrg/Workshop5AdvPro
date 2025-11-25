using System;

namespace Workshop5AdvPro
{
    internal abstract class Vehicle
    {
        public string Brand { get; set; }
        public int Speed { get; set; }

        protected Vehicle(string brand, int speed)
        {
            Brand = brand;
            Speed = speed;
        }

        public abstract void StartEngine();
        public abstract void StopEngine();

        public void Display()
        {
            Console.WriteLine("This is a vehicle");
        }
    }

    internal class Car : Vehicle
    {
        public int Seats { get; set; }

        public Car(string brand, int speed, int seats) : base(brand, speed)
        {
            Seats = seats;
        }

        public override void StartEngine()
        {
            Console.WriteLine($"{Brand} car engine started.");
        }

        public override void StopEngine()
        {
            Console.WriteLine($"{Brand} car engine stopped.");
        }
    }

    internal class Bike : Vehicle
    {
        public bool HasSidecar { get; set; }

        public Bike(string brand, int speed, bool hasSidecar) : base(brand, speed)
        {
            HasSidecar = hasSidecar;
        }

        public override void StartEngine()
        {
            Console.WriteLine($"{Brand} bike engine started.");
        }

        public override void StopEngine()
        {
            Console.WriteLine($"{Brand} bike engine stopped.");
        }
    }
}
using System;

namespace Workshop5AdvPro
{
    internal abstract class ElectronicDevice
    {
        private string _brand;
        private decimal _price;

        public string Brand
        {
            get => _brand;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Brand must be provided.", nameof(Brand));
                _brand = value;
            }
        }

        public decimal Price
        {
            get => _price;
            set
            {
                if (value < 0m)
                    throw new ArgumentOutOfRangeException(nameof(Price), "Price cannot be negative.");
                _price = value;
            }
        }

        protected ElectronicDevice(string brand, decimal price)
        {
            Brand = brand;
            Price = price;
        }

        public abstract void ShowInfo();
    }
}
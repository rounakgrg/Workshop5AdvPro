using System;

namespace Workshop5AdvPro
{
    internal static class Program
    {
        static void Main(string[] args)
        {
            // Task 1: Vehicle hierarchy demo
            var car = new Car("Toyota", 120, 5);
            var bike = new Bike("Harley-Davidson", 90, false);

            Console.WriteLine("Vehicle Demo:");
            Console.WriteLine("Car:");
            car.Display();
            car.StartEngine();
            car.StopEngine();

            Console.WriteLine();

            Console.WriteLine("Bike:");
            bike.Display();
            bike.StartEngine();
            bike.StopEngine();

            Console.WriteLine();
            Console.WriteLine("-----");

            // Task 2: BankAccount demo
            var account = new BankAccount("ACC123", 1000.0);

            Console.WriteLine("Bank Account Demo:");
            Console.WriteLine($"Account Number: {account.AccountNumber}");
            Console.WriteLine($"Starting Balance: {account.Balance:C}");

            account.Deposit(500.0);
            Console.WriteLine($"After Deposit: {account.Balance:C}");

            try
            {
                account.Withdraw(200.0);
                Console.WriteLine($"After Withdrawal: {account.Balance:C}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Withdrawal failed: {ex.Message}");
            }

            Console.WriteLine();
            Console.WriteLine(account.ToString());

            Console.WriteLine();
            Console.WriteLine("-----");

            // Task 3: Printer demo
            var printer = new Printer();
            printer.Print("Hello, Printer!");
            printer.Print(42);
            printer.Print("Repeat me", 3);

            Console.WriteLine();
            Console.WriteLine("-----");

            // Task 4: Teacher demo
            var nepaliTeacher = new NepaliTeacher { Name = "Ram" };
            var englishTeacher = new EnglishTeacher { Name = "John" };

            Console.WriteLine("Teacher Demo:");

            Console.WriteLine($"Nepali Teacher: {nepaliTeacher.Name}");
            nepaliTeacher.Teaching();
            nepaliTeacher.SalaryInfo();

            Console.WriteLine();

            Console.WriteLine($"English Teacher: {englishTeacher.Name}");
            englishTeacher.Teaching();
            englishTeacher.SalaryInfo();

            Console.WriteLine();
            Console.WriteLine("-----");

            // Task 5: ElectronicsStore demo
            var store = new ElectronicsStore();

            var laptop = new Laptop("Dell", 1299.99m);
            var phone = new Smartphone("Samsung", 899.50m);

            store.AddDevice(laptop);
            store.AddDevice(phone);

            Console.WriteLine("Electronics Store Demo:");
            store.ShowAllDeviceDetails();
        }
    }
}
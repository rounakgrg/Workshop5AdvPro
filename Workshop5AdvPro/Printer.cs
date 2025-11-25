using System;

namespace Workshop5AdvPro
{
    internal class Printer
    {
        public void Print(string message)
        {
            if (message == null) throw new ArgumentNullException(nameof(message));
            Console.WriteLine(message);
        }

        public void Print(int number)
        {
            Console.WriteLine(number);
        }

        public void Print(string message, int count)
        {
            if (message == null) throw new ArgumentNullException(nameof(message));
            if (count <= 0) throw new ArgumentException("Count must be positive.", nameof(count));
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(message);
            }
        }
    }
}

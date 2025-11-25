using System;

namespace Workshop5AdvPro
{
    internal class Teacher
    {
        public string Name { get; set; }

        public virtual void Teaching()
        {
            Console.WriteLine("Teacher teaches in English");
        }

        // Non-virtual method — cannot be overridden by derived classes
        public void SalaryInfo()
        {
            Console.WriteLine("Salary information: Paid monthly according to contract.");
        }
    }

    internal class NepaliTeacher : Teacher
    {
        public override void Teaching()
        {
            Console.WriteLine("Teacher teaches in Nepali");
        }
    }

    internal class EnglishTeacher : Teacher
    {
        // Intentionally does not override Teaching(); uses base implementation.
    }
}

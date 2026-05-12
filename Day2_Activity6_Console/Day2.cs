using System;
namespace Day2_Activity6_Console
{
    class Day2
    {
        static void Main()
        {
            Console.WriteLine("Enter the Year :");
            int year = int.Parse(Console.ReadLine());
            if (year % 4 == 0)
            {
                Console.WriteLine($"{year}: It's is a Leap Year");
            }
            else 
            {
                Console.WriteLine($"!!!{year}: It's Not a Leap year!!!");
            }
        }
    }
}

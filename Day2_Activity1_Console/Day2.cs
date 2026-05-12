using System;
namespace Day2_Activity1_Console
{
    class Day2
    {
        static void Main()
        {
            Console.WriteLine("Enter Your Age : ");
            int userAge = int.Parse(Console.ReadLine());
            if (userAge >=18)
            {
                Console.WriteLine("You are eligible to vote.");
            } else {
                Console.WriteLine("You are not eligible to vote");
                    };
            Console.ReadKey();
        }
    }
}
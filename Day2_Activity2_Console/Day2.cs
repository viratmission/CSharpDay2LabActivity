using System;
namespace Day2_Activity2_Console
{
    class Day2
    {
        static void Main()
        {
            Console.WriteLine("Enter Your Marks : ");
            int marks = int.Parse (Console.ReadLine());

            if (marks >= 90 && marks <= 100)
            {
                Console.WriteLine("Grade A");
            }
            else if (marks >= 80 && marks <= 89)
            {
                Console.WriteLine("Grade B");
            }
            else if (marks >= 70 && marks <= 79)
            {
                Console.WriteLine("Grade C");
            }
            else if (marks >= 60 && marks <= 69)
            {
                Console.WriteLine("Grade D");
            }
            else if (marks < 60)
            {
                Console.WriteLine("Grade F");
            }
            else
            {
                Console.WriteLine("Invalid Input Noticed !!");
            }
        }
    }
}

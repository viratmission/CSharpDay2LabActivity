using System;
namespace Day2_Activity5_Console
{
    class Day2
    {
        static void Main()
        {
            double basePrice = 12.5;
            Console.WriteLine("your age : ");
            int age = int.Parse (Console.ReadLine());
            Console.WriteLine ("You are a student pls tell 'Yes' or 'No'");
            string student = Console.ReadLine();
            double finalPrice = basePrice * 0.5;
            if (age <= 12 || age >= 65)
            {
                Console.WriteLine("You have eligible for 50% discount");
                Console.WriteLine($"Base price is {basePrice},\nNow your Final price is : {finalPrice}");
            }
            else if (student == "Yes")
            {
                Console.WriteLine("You have eligible for 25% discount");
            }
            else if (student == "No")
            {
                Console.WriteLine("You haven't eligible for 25% discount");

            }
            else {
                Console.WriteLine("Invalid Input Noticed !!!");
            }

        }
    }
}
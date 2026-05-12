using System;
namespace Day2_Activity3_Console
{
    class Day2
    {
        static void Main()
        {
            Console.WriteLine("Your Weight In kg :");
            double Weight = double.Parse(Console.ReadLine());
            
            Console.WriteLine("Your Height Meters : ");
            double height = double.Parse (Console.ReadLine());
            
            double BMI = Weight / (height * height);
            
            if (BMI < 18.5) 
            {
                Console.WriteLine("Underweight");
            }
            else if (BMI > 18.5 && BMI  <= 24.9)
            {
                Console.WriteLine("Normal weight");
            }
            else if (BMI > 25 && BMI <= 29.9)
            {
                Console.WriteLine("Overweight");
            }
            else if (BMI > 30)
            {
                Console.WriteLine("Obesity");
            }
        }
    }
}
using System;
namespace TestProject1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GradeCalculator calculator = new GradeCalculator();
            Console.Write("Enter your mark: ");
            int score = Convert.ToInt32(Console.ReadLine());
            char grade = calculator.CalculateGrade(score);
            Console.WriteLine("Your Gade: " + grade);
        }
    }
        
  }

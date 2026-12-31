using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GradeCalculator
{


    public class GradeCalculator
    {
        public char CalculateGrade(int score)
        {
            if (score < 0 || score > 100)
                throw new ArgumentOutOfRangeException(nameof(score));

            if (score >= 70) return 'A';
            if (score >= 50) return 'B';
            if (score >= 40) return 'C';
            return 'F';

        }
    }
}

namespace GradeCalculator
{


    internal class Program
    {
        static void Main(string[] args)
        {
            GradeCalculator calculator = new GradeCalculator();
            Console.Write("enter your grade: ");
            int score = Convert.ToInt32(Console.ReadLine());
            char grade = calculator.CalculateGrade(score);
            Console.WriteLine($"Your grade is: {grade}");
        }
    }
}

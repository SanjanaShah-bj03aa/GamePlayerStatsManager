using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



public class GradeCalculator
{
    public char CalculateGrade(int score)
    {
        if (score < 0 || score > 100)
            throw new ArgumentOutOfRangeException(nameof(score));
        if (score >=70) return 'A';
        if (score >= 50) return 'B';
        if (score >=40) return 'C';
        return 'F';
    }
}

class Program
{
    static void Main(string[] args)
    {

    }
}

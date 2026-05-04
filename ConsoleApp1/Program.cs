using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
                int[] num = {115,182,191,31,196,1099,5,172,10,179,83,21,20,21,186,177,195,193,188,199,62,109,105,183,110};

        int n = num.Length;
        int sum = 0;
        int max = num[0];
        int min = num[0];

        for (int i = 0; i < n; i++)
        {
            sum = sum + num[i];

            if (num[i] > max)
                max = num[i];

            if (num[i] < min)
                min = num[i];
        }

        double mean = (double)sum / n;
        int range = max - min;

        Console.WriteLine("Count = " + n);
        Console.WriteLine("Sum = " + sum);
        Console.WriteLine("Mean = " + mean);
        Console.WriteLine("Max = " + max);
        Console.WriteLine("Min = " + min);
        Console.WriteLine("Range = " + range);

        Console.WriteLine("Outlier Numbers:");

        for (int i = 0; i < n; i++)
        
            if (num[i] > 500)
            {
                Console.WriteLine(num[i]);
            }


        }
    }
}

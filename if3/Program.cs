using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace if3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"Введите число от 1000 до 9999");
            int a = Convert.ToInt32(Console.ReadLine());
            int b;
            int c;
            int d;
            int e;
            b = a / 1000;
            c = a % 10;
            if (b == c)
            {
                b = a / 100;
                d = b % 10;
                c = a % 100;
                e = c / 10;
                if (d == e)
                {
                    Console.WriteLine($"Число симметричное");
                }
                else
                    Console.WriteLine($"Число несимметричное");
            }
            else
                Console.WriteLine($"Число несимметричное");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace if4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"Введите трехзначное число");
            int a = Convert.ToInt32(Console.ReadLine());
            int b;
            int c;
            int d;
            b = a / 100;
            c = a / 10;
            c = c % 10;
            d = a % 10;
            if (b < c)
            {
                if (c < d)
                {
                    Console.WriteLine($"Yes");
                }
                else
                    Console.WriteLine($"No");
            }
            else
                Console.WriteLine($"No");
        }
    }
}

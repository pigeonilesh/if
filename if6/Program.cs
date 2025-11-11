using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace if6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"Есть два промежутка от -30 до -2 и от 7 до 25 ");
            int a = Convert.ToInt32(Console.ReadLine());
            if (a > -30 && a <= -2 || a > 7 && a <= 25)
            {
                Console.WriteLine($"Число принадлежит");
            }
            else
                Console.WriteLine($"Число не принадлежит");
        }
    }
}

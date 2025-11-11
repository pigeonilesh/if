using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace @if
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = Convert.ToInt32(Console.ReadLine());
            a = a % 10;
            if (a % 2 == 0)
            {
                Console.WriteLine($"Yes");
            }
            else
                Console.WriteLine($"No");
        }
    }
}

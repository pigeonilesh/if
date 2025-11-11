using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace if2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = Convert.ToInt32(Console.ReadLine());
            if (a % 2 == 0)
            {
                a = a + 2;
                Console.WriteLine(a);
            }
            else
            {
                a = a + 1;
                Console.WriteLine(a);
            }
        }
    }
}

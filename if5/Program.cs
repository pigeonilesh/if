using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace if5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"В футбольную команду набирают мальчиков от 12 до 18 лет.");
            Console.WriteLine($"Введите свой возраст");
            int age = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Введите свой пол: m - если мужской, f - женский");
            string pol = Console.ReadLine();
            if (age >= 12 && age <= 18 && pol == "m")
            {
                Console.WriteLine($"Yes");
            }
            else
                Console.WriteLine($"No");
        }
    }
}

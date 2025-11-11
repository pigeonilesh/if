using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace if7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"Введите стоимость дневной аренды:");
            int day = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Введите количество бесплатных минут:");
            int kol = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Введите фактическкую длительность поездки:");
            int t = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Введите стоимость одной дополнительной минуты после привышения лимита:");
            int dop = Convert.ToInt32(Console.ReadLine());
            int kolt = t - kol;
            int cen = kolt * dop;
            int summ = day + cen;
            Console.WriteLine($"Стоимость аренды: {summ}");
        }
    }
}

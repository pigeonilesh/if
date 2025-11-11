using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace if8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"Цена билета");
            int bil = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Стоимость места у окна");
            int okn = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Стоимость бортового питания");
            int pit = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Масса ручной клади");
            int klad = Convert.ToInt32(Console.ReadLine());
            int summ = bil + okn + pit;
            if (klad <= 3)
            {
                Console.WriteLine($"Общая сумма: {summ}");
            }
            else
            {
                klad = 200 * (klad - 3);
                summ = bil + okn + pit + klad;
                Console.WriteLine($"Общая сумма: {summ}");
            }
        }
    }
}

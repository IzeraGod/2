using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace проект_мозоль_2
{
    internal class GUIconsol : Math
    {
        public void start()
        {
            int count = 0;
            while (count < 3)
            {
                Console.WriteLine("Сумма - 1");
                Console.WriteLine("Максимум - 2");
                Console.WriteLine("Минимум - 3");
                Console.WriteLine("Факториал - 4");

                var answer = Console.ReadLine();
                if (answer == "1")
                {
                    var nums = InputNumbers();
                    Console.WriteLine(Sum(nums));
                }
                else if (answer == "2")
                {
                    var nums = InputNumbers();
                    Console.WriteLine(Max(nums));
                }
                else if (answer == "3")
                {
                    var nums = InputNumbers();
                    Console.WriteLine(Min(nums));
                }
                else if (answer == "4")
                {
                    Console.WriteLine("Место для числа");
                    double n = double.Parse(Console.ReadLine());
                    Console.WriteLine(factorial(n));
                }
                else
                {
                    Console.WriteLine("Неверно");
                }
                count++;
            }

        }
        private double[] InputNumbers()
        {
            Console.WriteLine("место для числа");
            string[] parts = Console.ReadLine().Split(' ');
            double[] numbers = new double[parts.Length];

            for (int i = 0; i < parts.Length; i++)
            {
                numbers[i] = double.Parse(parts[i]);
            }
            return numbers;
        }

    }

}



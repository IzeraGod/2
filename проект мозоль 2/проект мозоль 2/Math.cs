using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace проект_мозоль_2
{
    public abstract class Math
    {
        public double Sum(double[] numbers)
        {
            var result = 0.0;
            foreach (var elm in numbers)
                result += elm;
            return result;
        }
        public double Max(double[] numbers)
        {
            var result = numbers[0];
            foreach (var elm in numbers) 
                if (elm > result)
                    result = elm;
            return result;
        }
        public double Min(double[] numbers)
        {
            var result = numbers[0];
            foreach (var elm in numbers)
                if (elm < result)
                    result = elm;
            return result;
        }
        public double factorial(double number)
        {
            double result = 1;
            for (var i = number; i > 1; i--)
                    result *= i;
            return result;
        }
    }
}
    


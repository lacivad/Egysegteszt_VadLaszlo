using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Egysegteszt_VadLászló
{
    public class Rectangle
    {
        public double CalculateArea(double a, double b)
        {
            try
            {
                if (a > -1 && b > -1)
                {
                    return a * b;
                }
                else
                {
                    throw new ArgumentException();
                };
            }
            catch (ArgumentException)
            {
                throw;
            }
        }
        public static void Main(string[] args)
        {
            var calc = new Rectangle();
            int height = 0;
            int width = 0;
            Console.Write("A téglalap egyik oldala: ");
            height = Convert.ToInt32(Console.ReadLine());
            Console.Write("A téglalap másik oldala: ");
            width = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"A téglalap területe: {calc.CalculateArea(height, width)}");
        }

        
        
    }
}

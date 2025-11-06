using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tamrin_4_fasl_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num = int.Parse(Console.ReadLine());
            int num1 = num % 10;
            
            switch (num1)
            {
                case 2:
                case 4:
                case 6:
                case 8:
                    Console.WriteLine("OK");
                    break;
                default:
                    Console.WriteLine("NOK");
                    break;

            }
           

        }
    }
}

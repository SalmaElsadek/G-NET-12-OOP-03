using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP02
{
    internal class HelperFun
    {
            private static int counter = 0; 
            public static double CalcGroupDiscount(int count, double price)
            {
                double total = count * price;
                return (count >= 5) ? total * 0.9 : total;
            }

            public static string GenerateBookingReference()
            {
                counter++;
                return $"BK-{counter}";
            }
        }
}

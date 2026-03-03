using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lopez_Genesis_V.BSIT2D
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Calculate Your Electricity Bill");
            Console.WriteLine("Enter your Consumption Per Hour");
            int ch = Convert.ToInt32(Console.ReadLine());
            int watts = 5;
            int bill = ch * watts;
            Console.WriteLine("Here's Your Electricity Bill = "+bill);
            Console.ReadKey();

        }
    }
}

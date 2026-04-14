using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _AI202411C1_10C_Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int value = 0;
            for (int i = 1; i <= 50; i++)
            {
                value += i;
            }
                Console.WriteLine($"The sum of i is : {value}");
        }
    }
}

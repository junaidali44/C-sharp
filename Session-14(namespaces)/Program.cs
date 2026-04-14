

using Session_14_namespaces_.Samsung;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_14_namespaces_
{

    internal class Program
    {
        static void Main(string[] args)
        {
            int num1;
            int num2;
            int num3;
            try
            {
            Console.WriteLine("Enter number 1");
            num1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter number 1");
            num2 = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter number 1");
            num3 = int.Parse(Console.ReadLine());

           
                Console.WriteLine("Num 1 plus num2 Devided by num3 is");
                Console.WriteLine(num1 + num2 / num3);
            }
            catch (DivideByZeroException ex)
            {  
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.M);
            }
        }
    }
}

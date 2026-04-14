using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jaggedArray
{
    internal class Program
    {
        //static void Tables(int num1, int num2)
        //{
        //    for (int i = 1; i <= num2; i++)
        //    {
        //        int result = num1 * i;
        //        Console.WriteLine($"{num1} X {i} = {result}");
        //    }
        //}
        static void Main(string[] args)
        {
            //Console.WriteLine("Enter a number for table");
            //int ui1 =Convert.ToInt32( Console.ReadLine());
            //Console.WriteLine("Enter a number where you want to print table");
            //int ui2 = Convert.ToInt32(Console.ReadLine());

            //Tables(ui1,ui2);

            //jaggedArray array
            int[][] jaggedArray = {
            new[] {1, 2},
            new[] {3, 4, 5},
            new[] {6, 7, 8, 9}
            };
            for(int i = 0; i < jaggedArray.Length; i++)
            {
                for(int j = 0;j < jaggedArray.Length; j++)
            }

        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dowhileloop_task_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("values of string array");
            string[] students = new string[] { "Ali", "Farhan", "zain","kashif" };
            Console.WriteLine(students[3]);
            for (int i = 0; i < students.Length; i++)
            {
                Console.WriteLine(students[i]);
            }
            Console.WriteLine("values of int array");
            int[] numbers = new int[] { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100 };
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine(numbers[i]);
            }

        }
    }
}

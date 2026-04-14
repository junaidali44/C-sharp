using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Task 1
            //string[] users = new string[4];

            //for (int i = 0 ; i < users.Length; i++) 
            //{
            //    Console.Write($"enter {i} values: ");
            //    users[i] = Console.ReadLine();
            //}
            //for (int i = 0; i < users.Length; i++)
            //{
            //    Console.WriteLine($"User no {i} is {users[i]}");
            //}

            //Task 2
            //int[,] numbers = new int[3, 3];

            //numbers[0, 0] = 10;
            //numbers[0, 1] = 20;
            //numbers[0, 2] = 30;

            //numbers[1, 0] = 4;
            //numbers[1, 1] = 5;
            //numbers[1, 2] = 6;

            //numbers[2, 0] = 7;
            //numbers[2, 1] = 8;
            //numbers[2, 2] = 9;
            //for (int i = 0; i < numbers.GetLength(0); i++)
            //{
            //    for (int j = 0; j < numbers.GetLength(0); j++)
            //    {
            //        Console.WriteLine(numbers[i, j] + " ");
            //    }
            //}

            Console.WriteLine("Enter number 1");
            int sumone = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter number 2");
            int sumtwo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the symbol of operation to perform");
            Char operation = Convert.ToChar(Console.ReadLine());

            Console.WriteLine($"{sumone} {operation} {sumtwo}");

        }
    }
}

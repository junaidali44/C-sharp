
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__tasks
{
    class Grade_calculator
    {
        public string grade = "";

       public  string calculator(double percentage)
        {
            if (percentage < 60)
            {
                grade = "D";
            }
            if (percentage > 60)
            {
                grade = "C";
            }
            if (percentage > 80)
            {
                grade = "B";
            }
            if (percentage > 90)
            {
                grade = "A";
            }
            return grade;
        }
    
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            //Task1\

            string student =  "Ali";
            string std_Class =  "9";
            string sub1 =  "English";
            string sub2 =  "Computer";
            string sub3 =  "Urdu";
            string sub4 =  "Maths";
            int obtain_marks_Eng =50;
            int obtain_marks_Urdu =40;
            int obtain_marks_maths =50;
            int obtain_marks_com =48;

            Console.WriteLine($"------------Student Marksheet--------------");
            Console.WriteLine($"-- Subjects ----Total Marks----Obtain Marks---");
            Console.WriteLine();
            Console.WriteLine($"------ {sub1} --------{50}------------{obtain_marks_Eng}---");
            Console.WriteLine($"------ {sub2} -------{50}------------{obtain_marks_com}---");
            Console.WriteLine($"------ {sub3} -----------{50}------------{obtain_marks_Urdu}---");
            Console.WriteLine($"------ {sub4} ----------{50}------------{obtain_marks_maths}---");
            Console.WriteLine("------------------------------------------------");
            Console.WriteLine($"Total marks {200} ");
            int obtain_total = obtain_marks_Urdu + obtain_marks_maths + obtain_marks_Eng + obtain_marks_com;
            int total =200;
            double percentage = (obtain_total * 100.0) / total;
            Console.WriteLine($"Student name is {student} ");
            Console.WriteLine($"Student class is {std_Class} ");
            Console.WriteLine($"Student total marks are : {obtain_total}");
            Console.WriteLine($"Percentage is {percentage}%");
            Grade_calculator grade = new Grade_calculator();
            Console.WriteLine($"Grade is {grade.calculator(percentage)}");

            //Task 2
            Console.WriteLine("===============================================");
            Console.WriteLine("Star * Pattern");
            for (int i = 1; i <= 6; ++i)
            {
                for (int j = 1; j <= i; ++j)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
            //Task 3
            Console.WriteLine("===============================================");
            Console.WriteLine("Table using Loop");

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"2 X {i} = { 2 * i}");   
            }

            //Task 4
            Console.WriteLine("============================================");
            Console.WriteLine("Cofee system");
            string Coffee = "Capichino";

            switch (Coffee)
            {
                case "Mocha":
                    Console.WriteLine("  Mocha  ");
                    break;
                case "Capichino":
                    Console.WriteLine("  Capichino  ");
                    break;
                default:
                    Console.WriteLine("Other ");
                    break;
            }
        }
    }
}

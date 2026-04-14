using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace session7_Oop_
{
    class Person
    {
        public string name;
        public int age;
        public Person(string name,int age) 
        {
            this.name = name;
            this.age = age;
        }
    }

    //class Bank
    //{
    //    public String tittle = "Ali";
    //    public Double amount = 45000;

    //    public void deposit(double value)
    //    {
    //        amount += value;
    //    }
    //}

    //class Car
    //{
    //    public string carname ;
    //    public string carcolor ;

    //    public  Car (string carname ,string carcolor )
    //    {
    //        this.carname = carname;
    //        this.carcolor = carcolor;
    //    }
    //}
    internal class Program
    {
        static void Main(string[] args)
        {
            //Bank bank = new Bank();

            //Console.WriteLine("Your bank account details are:");
            //Console.WriteLine("Title: " + bank.tittle);
            //Console.WriteLine("Amount: " + bank.amount);
            //Console.WriteLine();

            //Console.WriteLine("Enter amount to deposit:");

            //double toenter = Convert.ToDouble(Console.ReadLine());


            //bank.deposit(toenter);

            //Console.WriteLine(); // Add a newline for readability
            //Console.WriteLine("Your updated details are:");
            //Console.WriteLine("Title: " + bank.tittle);
            //Console.WriteLine("New Amount: " + bank.amount);
            //Console.WriteLine("Enter car name");
            //string entername = Console.ReadLine();
            //Console.WriteLine("Enter car color");
            //string entercolor = Console.ReadLine();

            //Car car = new Car(entername,entercolor);

            Console.WriteLine("Enter your name");
            string entername = Console.ReadLine();
            Console.WriteLine("Enter your age");
            int enterage =Convert.ToInt32( Console.ReadLine());
            Person p1 = new Person(entername, enterage);
            Console.WriteLine($"Person name is : {entername} and age is : {enterage}");




        }
    }
}

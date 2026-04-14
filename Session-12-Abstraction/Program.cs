using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_12_Abstraction
{
    //abstract class Person
    //{
    //    protected string name = "";
    //    protected string role = "";
    //    protected int age = 0;

    //    public Person(string name,string role, int age)
    //    {
    //        this.name = name;
    //        this.role = role;
    //        this.age = age;
    //    }
    //    public string GetName() { return name; }
    //    public string GetRole() { return role; }
    //    public int GetAge() { return age; }

    //    public void SetName(string name) { this.name = name; } 
    //    public void SetRole(string role) { this.role = role; }
    //    public void SetAge(int age) { this.age = age; }
    //    public abstract void Details();
    //}
    //class Student : Person
    //{
    //    public  Student(string name,string role , int age) : base(name,role,age)
    //    {
    //    }
    //    public override void Details() 
    //    {
    //        Console.WriteLine($"The person is {role} name is {name} and age is {age}");
    //    }
    //}
    //class Employee : Person
    //{
    //    public Employee(string name, string role, int age) : base(name, role, age)
    //    {
    //    }
    //    public override void Details()
    //    {
    //        Console.WriteLine($"The person is {role} name is {name} and age is {age}");
    //    }
    //}

     abstract class Bank
    {
        protected string title = "";
        protected double balance = 0;

        public Bank(string title,double balance) 
        {
            this.title = title;
            this.balance = balance;
        }

        public string Gettitle() { return title; }
        public double Getbalance() { return balance; }

        public void Settitle(string title) { this.title = title; }
        public void Setbalance(double balance) { this.balance = balance; }

        abstract public void Deduction();
    }
    class MezaanBank : Bank
    {
        public double deduction = 1200;
        public MezaanBank(string title, double balance) : base(title, balance)
        {
           
        }
        public override void Deduction() 
        {
            this.balance -= deduction;
            Console.WriteLine($"The mezaan bank deducted the amount {deduction} from your bank {title} current balance is {balance}");

        }
    }
    class HBLBank : Bank
    {
        public double deduction = 2200;
        public HBLBank(string title, double balance) : base(title, balance)
        {

        }
        public override void Deduction()
        {
            this.balance -= deduction;
            Console.WriteLine($"The HBL bank deducted the amount {deduction} from your bank account : {title} current balance is {balance}");
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Enter name");
            //string name = Console.ReadLine();
            //Console.WriteLine("Enter Role");
            //string role = Console.ReadLine();
            //Console.WriteLine("Enter Age");
            //int age = int.Parse(Console.ReadLine());
            //Student std1 = new Student(name,role,age);
            //Employee emp1 = new Employee(name,role,age);
            //if (role == "employee")
            //{
            //emp1.Details();
            //}
            //else
            //{
            //std1.Details();
            //}
            MezaanBank mez = new MezaanBank("Ahmed raza", 98000);
            mez.Deduction();
            HBLBank hbl1 = new HBLBank("Ahmed raza",85000);
            hbl1.Deduction();


        }
    }
}

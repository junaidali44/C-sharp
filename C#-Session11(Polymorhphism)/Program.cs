using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Session10_Polymorhphism_
{
    //Static polymorphism (method overloading)
    //class Add
    //{
    //    public int add(int num1 ,int num2)
    //    {
    //        return num1 + num2;
    //    }
    //    public int add(int num1, int num2,int num3)
    //    {
    //        return (num1 + num2) * num3;
    //    }
    //    public string add(string num1, string num2)
    //    {
    //        return num1 + num2;
    //    }
    //}

    //Constructor overloading 

    //class Employee
    //{
    //    public int id;
    //    public string name;
    //    public string age;

    //    public Employee(int id, string name)
    //    {
    //        this.id = id;
    //        this.name = name;
    //    }
    //    public Employee(int id, string name, string age)
    //    {
    //        this.id = id;
    //        this.name = name;
    //        this.age = age;
    //    }
    //    public Employee( string name, string age)
    //    {
    //        this.name = name;
    //        this.age = age;
    //    }
    //}

    //Dynamic polymorphism (method overriding)
    //class Person
    //{
    //    protected string name;

    //    public Person(string name)
    //    {
    //        this.name = name; 
    //    }
    //    public virtual void details()
    //    {
    //        Console.WriteLine($"{name} is  a person");
    //    }
    //}
    //class Employees : Person
    //{

    //}


    //TASK 
//    Create a base class Vehicle which consists of two fields i.e.brandName, doorsCount and virtual method vehicle Details.
//Class 2 derived classes i.e.Car, Motorcycle which overrides.method vehicle Details.
//Create each instance of both classes and use vehicle Details method.

    class Vehicle
    {
        protected string BrandName;
        protected string DoorCount;

        public Vehicle(string bname,string dcount) 
        {
            this.BrandName = bname;
            this.DoorCount = dcount;
        }

        public virtual string details()
        {
            return $"The vehicle brand name is {BrandName} And door count is {DoorCount}";
        } 
    }
    class Motorcycle : Vehicle
    {
        public Motorcycle(string bname, string dcount) : base(bname,dcount) 
        {
        }
        public override string details()
        {
            return $"Motorcycle brand name is {BrandName} and Door Count is {DoorCount}";
        }
    }
    class Car : Vehicle
    {
        public Car(string bname, string dcount) : base(bname, dcount)
        {
        }
        public override string details()
        {
            return $"Car brand name is {BrandName} and Door Count is {DoorCount}";
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //Task 

            //Vehicle veh1 = new Vehicle("Toyota","4");
            Vehicle bike1 = new Motorcycle("Honda","0");
            Vehicle car1 = new Car("Honda","4");

            //Console.WriteLine(veh1.details());
            Console.WriteLine(bike1.details());
            Console.WriteLine(car1.details());


            //Method overloading
            //Add sum = new Add();
            //Console.WriteLine(sum.add(2,2));
            //Console.WriteLine(sum.add(2,2,5));
            //Console.WriteLine(sum.add("Hello ","Ahmed"));

            //contstructor overloading
            //Employee emp1 = new Employee(101,"Ahmed");
            //Employee emp2 = new Employee(105 ,"Ahmed",22);
            //Employee emp3 = new Employee("Ahmed",22);

            //Person p1 = new Person("Ali");
            //p1.details();
        }
    }
}

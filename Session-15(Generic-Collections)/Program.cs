using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;
namespace Session_15_Generic_Collections_
{
    // generic class
    //class Nongeneric<T>
    //{
    //T value;
    //public Nongeneric(T value) { this.value = value; }
    //public void PrintValue()
    //{
    //    Console.WriteLine($"value is {value}");
    //}
    //}

    // generic methods

    //class Exampleclass
    //{
    //    public void Print<T>(T value)
    //    {
    //        Console.WriteLine($"value is {value}");
    //    }
//}

    //Generic class and inheritance

    //class Base<T>
    //{
    //    public T Value { get; set; }
    //    public Base(T value)
    //    {
    //        Value = value;
    //    }
    //    public void Print(T value)
    //    {
    //        Console.WriteLine($"value is {value}");
    //    }

    //}
    //class Derived<T> : Base<T>
    //{
    //    public  Derived(T value) : base(value)
    //    {

    //    }

    //}


    internal class Program
    {
        static void Main(string[] args)
        {
            //Nongeneric<int> obj1 = new Nongeneric<int>(35);
            //Nongeneric<string> obj2 = new Nongeneric<string>("Ali ahmed");
            //Nongeneric<double> obj3 = new Nongeneric<double>(24.5);
            //obj1.PrintValue();
            //obj2.PrintValue();
            //obj3.PrintValue();


            //Exampleclass obj1 = new Exampleclass();
            //Exampleclass obj2 = new Exampleclass();
            //Exampleclass obj3 = new Exampleclass();
            //obj1.Print<string>("Ali");
            //obj1.Print<int>(25);
            //obj1.Print<double>(50.9);


            //Dictionary Generic
            //Dictionary<int, string> myclass = new Dictionary<int, string>();
            //myclass.Add(1001, "Ali");
            //myclass.Add(1002, "Ahmed");
            //myclass.Add(1003, "Atif");
            //myclass.Add(1004, "Zubair");

            //IDictionaryEnumerator myclassEnumerator = myclass.GetEnumerator();

            //while (myclassEnumerator.MoveNext())
            //{
            //    Console.WriteLine($"The key is {myclassEnumerator.Key} and value is {myclassEnumerator.Value}");
            //}

        }
    }
}

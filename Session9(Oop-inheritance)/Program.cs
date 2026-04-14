using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Oop_session9_inheritance_
{
    //class Vehicle
    //{
    //    private string brandName ="";
    //    private string Color ="";

    //    public string getBrandName() {return brandName;}
    //    public string getColor() { return Color; }

    //    public void setBrandName(string brandName) {this.brandName = brandName; }
    //    public void setColor(string Color) { this.Color = Color; }
    //}
    //class car : Vehicle
    //{

    //}

    class Person
    {
        private string name="";
        private int age=0;

        public Person( string name, int age)
        {
            this.name = name;
            this.age = age; 
        }
        public string getName() {return name;}
        public void setName(string name) {this.name = name;}
        public int getAge() { return age; }
        public void setAge(int age) {this.age = age;}

    }

    internal class Program
    {
        static void Main(string[] args)
        {
            
            //Vehicle vehicle1 = new Vehicle();
            //vehicle1.setBrandName("abcd");
            //vehicle1.setColor("Blue");
            //Console.WriteLine(vehicle1.getBrandName());
            //Console.WriteLine(vehicle1.getColor());

            //car c1 = new car();
            //vehicle1.setBrandName("abcd");
            //vehicle1.setColor("Blue");
            //Console.WriteLine(c1.getBrandName());
            //Console.WriteLine(c1.getColor());

        }
    }
}

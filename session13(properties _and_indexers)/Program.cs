using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace session13_properties__and_indexers_
{

    public abstract class Figure
    {
        public abstract float DimensionOne { set;  }
        public abstract float DimensionTwo { set; }

    }
    class Rectangle : Figure
    {
        float _dimensionOne;
        float _dimensionTwo;

        public override float DimensionOne 
        {
            set
            {
                if(value <= 0)
                {
                    _dimensionOne=0;
                }
                else
                {
                    _dimensionOne = value;
                }
            }
        }
        public override float DimensionTwo
        {
            set
            {
                if(value <= 0)
                {
                    _dimensionTwo=0;
                }
                else
                {
                    _dimensionOne = value;
                }
            }
        }
        float Area()
        {
            return _dimensionOne * _dimensionTwo;
        }

    }
    //class Employee
    //{
        //Auto incrementing properties
        //public string EmployeeName { get; set; }

        //private string empName = "Asif";
        //Properties
        //read only
        //public string EmployeeName { get { return empName; } }

        //write only
        //public string EmployeeName { set { empName = value; } }

        //Read and write 
        //public string EmployeeName
        //{
        //    get { return empName; }
        //    set { empName = value; }

        //}

    //}
    internal class Program
    {
        static void Main(string[] args)
        {
            //Employee emp = new Employee();
            //write only
            //emp.EmployeeName = "Ahmed";

            //read only
            //Console.WriteLine(emp.EmployeeName);

            //Read and write
            //Console.WriteLine(emp.EmployeeName);

            //emp.EmployeeName = "xyz";
            //Console.WriteLine(emp.EmployeeName);


        }
    }
}

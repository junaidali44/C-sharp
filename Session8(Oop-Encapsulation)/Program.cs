using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session7_Oop_Encapsulation_
{
    //class Department
    //{
    //    public string departmentName ="";
    //    public int empCount =0;

    //    public Department(string departmentName, int empCount)
    //    {
    //        this.departmentName = departmentName;
    //        this.empCount = empCount;
    //    }
    //    public string Details()
    //    {
    //        return $"Department name is : {departmentName} and employees count is : {empCount}";
    //}


    class Employees
    {
        private int employeeid;
        private string empname;

        public Employees(int employeeid, string empname)
        {
            this.employeeid = employeeid;
            this.empname = empname;
        }

        public int getEmployeeid()
        {
            return employeeid;
        }

        public string getEmployeename()
        {
            return empname;
        }

        
        public void setEmployeeid(int employeeid)
        {
            this.employeeid = employeeid;
        }

        public void setEmployeename(string empname)
        {
            this.empname = empname;
        }
        public string Details()
        {
            return $"Employee name is {empname} and id is {employeeid}";
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Enter department name ");
            //string inputname = Console.ReadLine();
            //Console.WriteLine("Enter employee count ");
            //int inputage = int.Parse(Console.ReadLine());

            //Department dep1 = new Department(inputname,inputage);
            //Console.WriteLine(dep1.Details());

            Console.WriteLine("Enter employee ID ");
            int inputid = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Employee  name ");
            string inputname = Console.ReadLine();
            Employees emp1 = new Employees(inputid,inputname);
            Console.WriteLine(emp1.Details());
        }
    }
}

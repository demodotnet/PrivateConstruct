using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrivateConstruct
{
    /*
     * while defining a constructor if we have used private access modifier that constructor
     * is called as private constructor.
     * if a class is having private constructor we cannot create an object for concern class.
     */
    class Employee
    {
        int eid;
        string ename;
        double esal;
        private Employee(int Eid, string Ename, double Esal)
        {
            eid = Eid;
            ename = Ename;
            esal = Esal;

        }
        internal void Display()
        {
            Console.WriteLine("Employee id is " + eid);
            Console.WriteLine("Employee name is "+ename);
            Console.WriteLine("Employee salary is "+esal);
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee e = new Employee(101, "ABC", 20000);
            e.Display();
        }
    }
}

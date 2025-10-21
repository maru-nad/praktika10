using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13
{
    internal class Employee
    {
        private string name;
        private double salary;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public double Salary
        {
            get { return salary; }
            set
            {
                if (value < 0 && value > 1000000)
                {
                    Console.WriteLine("Зарплата должна находиться в диапазоне от 0 до 1000000.");
                    salary = 1;
                }
                else
                {
                    salary = value;
                }
            }
        }
        public Employee(String name, double salary)
        {
            this.name = name;
            this.salary = salary;
        }
        public Employee(String name)
        {
            this.name = name;
            this.salary = 50000;
        }
        public void Work()
        {
            Console.WriteLine($"{name} работает,зарплата: {salary}");
        }
    }

}

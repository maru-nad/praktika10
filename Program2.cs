using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee employee1 = new Employee("ann",20000);
            employee1.Work();
            Employee employee2 = new Employee("mary");
            employee2.Work();
        }
    }
}

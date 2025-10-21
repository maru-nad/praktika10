using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Laptop laptop = new Laptop(30,50,"Samsung");
            laptop.PowerOn();
            laptop.Work();
        }
    }
}

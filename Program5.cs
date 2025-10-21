using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cat cat1 =new Cat("sofa",8);
            cat1.Speak();
            cat1.Meow();
            Cat cat2 = new Cat("dasha",6);
            cat2.Speak();
            cat2.Meow();


        }
    }
}

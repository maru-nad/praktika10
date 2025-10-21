using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Point point1 = new Point(5,6);
            point1.Show();
            Point point2 = new Point(7);
            point2.Show();
            Point point3 = new Point();
            point3.Show();
        }
    }
}

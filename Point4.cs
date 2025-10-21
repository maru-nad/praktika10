using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    internal class Point
    {
        private double x;
        private double y;
        public double X { get { return x; } set { x = value; } }
        public double Y { get { return y; } set { y = value; } }
        public Point(double x, double y)
        {
            this.x = x;
            this.y = y;
        }
        public Point( double value) 
        {
            this.x =value;  
            this.y = value;
            this.x=this.y;
        }
        public Point()
        {
            this.x = 0;
            this.y = 0;
        }
        public void Show()
        {
            Console.WriteLine($"Точка:{x},{y}");
        }
    }
}

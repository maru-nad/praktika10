using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book1 = new Book("aaaa",60);
            book1.Read();
            Book book2 = new Book("dddd");
            book2.Read();
            Book book3 = new Book();
            book3.Read();
        }
    }
}

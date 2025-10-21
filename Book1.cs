using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace ConsoleApp12
{
    internal class Book
    {
        private String title;
        private int pages;
        public string Title
        {
            get { return title; }
            set { title = value; }
        }
        public int Pages
        {
            get { return pages; }
            set
            {
                if (value <1&&value>5000)
                {
                    Console.WriteLine("Страниц должно быть от  1 до 5000!");
                    pages = 1;
                }
                else
                {
                    pages = value;
                }
            }
        }
        public Book(String title, int pages)
        {
            this.title = title;
            this.pages = pages;
        }
        public Book(String title)
        {
            this.title = title;
            this.pages = 100;
        }
        public Book()
        {
            this.title = "Без названия";
            this.pages = 1;
        }
        public void Read()
        {
            Console.WriteLine($"Читаю книгу {title},страниц: {pages}");
        }
    }
}

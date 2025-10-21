using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp14
{
    internal class Laptop:Device
    {
        private int ram;
        private int battery;
        public int Ram
        { get { return ram; } 
            set 
            { 
                if(value<1&&value>64)
                {
                    Console.WriteLine("Число гб должно быть в диапазоне от 1 до 64.");
                    ram = 1;
                }
                else
                {
                    ram = value;
                }
                
            }
        }
        public int Battery
        {
            get { return battery; }
            set
            {
                if (value < 0 && value > 100)
                {
                    Console.WriteLine("Число процентов должно быть в диапазоне от 1 до 100.");
                    ram = 1;
                }
                else
                {
                    battery = value;
                }

            }
        }
        public Laptop(int ram, int battery,string brand):base(brand)
        {
            this.ram = ram;
            this.battery = battery;
        }
        public void Work()
        {
            Console.WriteLine($"Ноутбук {Brand},ОЗУ:{ram}ГБ,заряд:{battery}%");
        }

    }
}

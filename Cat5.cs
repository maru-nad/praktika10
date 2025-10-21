using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp16
{
    internal class Cat:Animal
    {
        private int lives;
        public int Lives
        {  get { return lives; }
            set
            {
                if (value < 1 && value > 9)
                {
                    Console.WriteLine("Количество жизней должно быть в диапазоне от 1 до 9.");
                    lives = 1;
                }
                else
                {
                    lives = value;
                }
            }
        }
        public Cat(string name, int lives ) : base(name)
        
        {
            this.lives = lives;
            this.Name = name;
        }
        public void Meow()
        {
            lives--;
            Console.WriteLine($"{Name} мяукнул,осталось жизней: {lives}");
        }
    }
}

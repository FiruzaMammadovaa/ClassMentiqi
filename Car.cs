using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class Car
    {
        private int _speed { get; set; }
        public int Speed
        {
            get
            {
                return _speed;
            }

            set
            {
                if (value >= 0)
                    _speed = value;
            }

            
        }

        public void Drive()
        {
            Console.WriteLine("Car is Driving");
        }
    }
}
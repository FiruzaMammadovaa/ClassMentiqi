using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car1=new Car();
            car1.Speed = 12;
            car1.Drive();
            Console.WriteLine(car1.Speed);
           
            
        }


        
    }
}

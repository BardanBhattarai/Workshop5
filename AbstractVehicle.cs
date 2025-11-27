using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop_5
{
    public abstract class AbstractVehicle
    {
        public abstract void StartEngine();
        public abstract void StopEngine();


        public void Display()
        {
            Console.WriteLine("It is a vehicle");
        }
    }
}
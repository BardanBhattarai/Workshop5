using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop_5
{
    public class Motorcycle : Vehicle
    {
        public string Type { get; set; }


        public override void DisplayInfo()
        {
            Console.WriteLine($"Motorcycle Brand: {Brand}, Speed: {Speed} km/h, Type: {Type}");
        }
    }
}
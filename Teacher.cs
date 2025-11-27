using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop_5
{

    public class Teacher
    {
        public string Name { get; set; }

        public virtual void Teaching()
        {
            Console.WriteLine("Teacher teaches in English");
        }

        // Not virtual, so child classes CANNOT override
        public void SalaryInfo()
        {
            Console.WriteLine("Salary details cannot be overridden.");
        }
    }
}
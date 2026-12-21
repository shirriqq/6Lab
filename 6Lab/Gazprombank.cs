using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6Lab
{
    public class Gazprombank : IBankService
    {
        public string Name => "Газпромбанк";

        public double CalculateSalary(double salary)
        {
            return salary * 0.985; // 1.5% комиссия
        }
    }
}

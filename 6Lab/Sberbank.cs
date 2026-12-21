using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6Lab
{
    public class Sberbank : IBankService
    {
        public string Name => "Сбербанк";

        public double CalculateSalary(double salary)
        {
            return salary * 0.99; // 1% комиссия
        }
    }
}

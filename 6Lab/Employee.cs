using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6Lab
{
    public abstract class Employee
    {
        
        public static int _nextId = 1;

        public int Id { get; set; }
        public string Name { get; set; }
        public double BaseSalary { get; set; }
        public IBankService BankService { get; set; }

        protected Employee(string name, double baseSalary, IBankService bankService)
        {
            Id = _nextId++;
            Name = name;
            BaseSalary = baseSalary;
            BankService = bankService;
        }

        public abstract string GetInfo();

        public double CalculateSalary()
        {
            if (BankService == null) return BaseSalary;
            return BankService.CalculateSalary(BaseSalary);
        }
    }
}

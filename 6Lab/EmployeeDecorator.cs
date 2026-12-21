using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6Lab
{
    public abstract class EmployeeDecorator : Employee
    {
        protected Employee _employee;


        public Employee InnerEmployee
        {
            get { return _employee; }
        }

        protected EmployeeDecorator(Employee employee)
            : base(employee.Name, employee.BaseSalary, employee.BankService)
        {
            _employee = employee;
            this.Id = employee.Id;
        }

        public override string GetInfo()
        {
            return _employee.GetInfo();
        }
    }
}

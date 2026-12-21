using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6Lab
{
    public class IntermediateEnglish : EmployeeDecorator
    {
        public string ExamTitle { get; set; }
        public int YearOfCertificate { get; set; }  

        public IntermediateEnglish(Employee employee, string examTitle, int year)
            : base(employee)
        {
            ExamTitle = examTitle;
            YearOfCertificate = year;
        }

        public override string GetInfo()
        {
            return $"{_employee.GetInfo()}, Английский (Intermediate): {ExamTitle} ({YearOfCertificate} г.)";
        }
    }
}

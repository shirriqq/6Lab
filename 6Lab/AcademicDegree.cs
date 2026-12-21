using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6Lab
{
    public class AcademicDegree : EmployeeDecorator
    {
        public string DissertationTitle { get; set; }
        public int Year { get; set; }
        public string ScienceArea { get; set; }

        public AcademicDegree(Employee employee, string dissertationTitle, string scienceArea, int year)
            : base(employee)
        {
            DissertationTitle = dissertationTitle;
            ScienceArea = scienceArea;
            Year = year;
        }

        public override string GetInfo()
        {
            return $"{_employee.GetInfo()}, Ученая степень ({ScienceArea}): {DissertationTitle} ({Year} г.)";
        }
    }
}

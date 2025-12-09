using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComplexLinqQueries.Models
{
    public class Employee
    {
        public int EmpId { get; set; }
        public string Name { get; set; }
        public int DeptId { get; set; }
        public int Age { get; set; }
        public double Salary { get; set; }

        //public Department Department { get; set; }

    }
}

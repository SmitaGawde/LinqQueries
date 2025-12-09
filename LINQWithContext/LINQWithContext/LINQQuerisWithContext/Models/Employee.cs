using System.ComponentModel.DataAnnotations;

namespace LINQQuerisWithContext.Models
{
    public class Employee
    {
        [Key]
        public int EmpId { get; set; }
        public string Name { get; set; }
        public int DeptId { get; set; }
        public int Age { get; set; }
        public double Salary { get; set; }
        public string City { get; set; }
        public Department Department { get; set; }
    }
}

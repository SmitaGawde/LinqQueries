using ComplexLinqQueries;
using ComplexLinqQueries.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net.NetworkInformation;
class Program
{
    static void Main(string[] args)
    {


        var departments = new List<Department>
        {
            new Department { DeptId = 1, DeptName = "HR" },
            new Department { DeptId = 2, DeptName = "IT" },
            new Department { DeptId = 3, DeptName = "Finance" },
            new Department { DeptId = 4, DeptName = "Admin" }
        };

        var employees = new List<Employee>
        {
            new Employee { EmpId = 1, Name = "Alice", DeptId = 1, Age = 25, Salary = 30000 },
            new Employee { EmpId = 2, Name = "Bob", DeptId = 2, Age = 28, Salary = 45000 },
            new Employee { EmpId = 3, Name = "Charlie", DeptId = 2, Age = 35, Salary = 70000 },
            new Employee { EmpId = 4, Name = "David", DeptId = 3, Age = 32, Salary = 55000 },
            new Employee { EmpId = 5, Name = "Eva", DeptId = 3, Age = 40, Salary = 80000 },
            new Employee { EmpId = 6, Name = "Frank", DeptId = 1, Age = 30, Salary = 40000 },
             new Employee { EmpId = 7, Name = "Angel", DeptId = 1, Age = 31, Salary = 20000 },
        };



        /*

        // Aggregate function 
        Console.WriteLine("Aggregate function ");
        var totSal = employees.Select(x => x.Salary).Aggregate((a, b) => a + b);
        Console.WriteLine (totSal.ToString());

        

       // Complex Filtering with Multiple Conditions
       Console.WriteLine("Complex Filtering with Multiple Conditions");
       var filtr = employees.Where(e => e.Age > 25 && e.Salary > 40000 && e.Name.StartsWith('C'));


       foreach (var emp in filtr)
       {
           Console.WriteLine($"Name {emp.Name} Salary : {emp.Salary}  ");
       }





       // Using ToLookup() for Fast Group Access
       Console.WriteLine("Using ToLookup() for Fast Group Access");
       var lookup = employees.ToLookup(e => e.DeptId);

       foreach (var emp in lookup)
       {
           Console.WriteLine($"Dept {emp.Key} : {string.Join (",",emp.Select(x=> x.Name))}");
       }





       // Joining Multiple Tables (Simulated)
       Console.WriteLine("Joining Multiple Tables (Simulated)");
       var multijoin = from e in employees
                       join d in departments on e.DeptId equals d.DeptId
                       where e.Salary > 40000 && e.Age < 40
                       select new { e.Name, d.DeptName, e.Age, e.Salary };

       foreach (var emp in multijoin)
       {
           Console.WriteLine($"Emp Name: {emp.Name} Dept Name:{emp.DeptName} Age:{emp.Age} Salary:{emp.Salary}");
       }



       // deptsWithHighEarners 
       Console.WriteLine("deptsWithHighEarners ");
       var deptsWithHighEarners = departments.Where(
           d => employees.Any(e => e.DeptId == d.DeptId && e.Salary > 40000));

       foreach (var emp in deptsWithHighEarners)
       {
           Console.WriteLine(emp.DeptId);
       }* 


       //  Finding Second Highest Salary
       var scndhighSal= employees.OrderByDescending(e=> e.Salary).Skip(1).First();
       Console.WriteLine(scndhighSal.Name + "," + scndhighSal.Salary);

       // Group Join with Aggregation
       Console.WriteLine("Group Join with Aggregation");
       var deptsal = departments.GroupJoin(
           employees,
           d => d.DeptId,
           e => e.DeptId,
           (d, emps) => new { d.DeptName, Total = emps.Sum(e => e.Salary) });
       foreach (var emp in deptsal)
       {
           Console.WriteLine(emp);
       }

       // Distinct and Projection
       Console.WriteLine("Distinct and Projection");
       var dist = employees.Select(e => e.DeptId).Distinct();

       foreach (var emp in dist)
       {
           Console.WriteLine(emp);
       }
       //Cross join
       Console.WriteLine("Cross join");
       var crossjoin = from e in employees
                       from d in departments
                       select new { e.Name, d.DeptName };
       foreach (var emp in crossjoin)
       {
           Console.WriteLine($"Dept Name : {emp.DeptName} Emp Name: {emp.Name}");
       }

       // total salary by Department
       Console.WriteLine("total salary by Department");
       var totSalbyDepart = employees.GroupBy(e => e.DeptId).
                       Select(g => new { DeptId = g.Key, TotalSal = g.Sum(x => x.Salary) });
       foreach (var emp in totSalbyDepart)
       {
           Console.WriteLine($"Dept Id : {emp.DeptId} Total Salary: {emp.TotalSal}");
       }


       // Inner Join with Anonymous Projection
       Console.WriteLine("Inner Join with Anonymous Projection");
       var innrJoin = employees.Join(departments,
           e => e.DeptId,
           d => d.DeptId,
           (e, d) => new { e.Name, d.DeptName });

       foreach (var emp in innrJoin)
       {
           Console.WriteLine($"Emp Name: {emp.Name} Dept Name: {emp.DeptName}  ");
       }

       // Partitioning – Skip and Take
       Console.WriteLine("Partitioning – Skip and Take");

       var partin = employees.OrderBy (x=> x.Salary).Skip(2).Take(2);
       foreach (var emp in partin)
       {
           Console.WriteLine($"Emp Salary: {emp.Salary} Name: {emp.Name}  ");
       }

       // Order by Multiple Fields
       Console.WriteLine("Order by Multiple Fields");
       var orderbyMulti = employees.OrderBy(e=> e.Age).ThenBy(e=> e.Name);
       foreach (var emp in orderbyMulti)
       {
           Console.WriteLine($"Emp Age: {emp.Age} Name: {emp.Name}  ");
       } 

       //Left Join (using GroupJoin + SelectMany)
       Console.WriteLine("Left Join (using GroupJoin + SelectMany)");
       var leftjoin = from d in departments
                      join e in employees on d.DeptId equals e.DeptId into empGroup
                      from emp in empGroup.DefaultIfEmpty()
                      select new { Department = d.DeptName, EmpName = emp?.Name ?? "No Employee" };
       foreach (var emp in leftjoin)
       {
           Console.WriteLine($"Dept Name: {emp.Department} EmpName: {emp.EmpName}  ");
       }

       // Multi-Key Grouping (by Dept and Age Range)
       var groupMulti = employees.GroupBy(e => new { e.DeptId, Agegroup = e.Age / 10 * 10 }).
           Select(g => new { g.Key, Count = g.Count() });
       foreach (var emp in groupMulti)
       {
           Console.WriteLine($"DeptId: {emp.Key.DeptId} AgeGroup: {emp.Key.Agegroup} : {emp.Count} ");
       }


       // Nested Query (Employees above Department Average)
       Console.WriteLine("Nested Query (Employees above Department Average)");
       var avgsal = employees.Where(e => e.Salary >
                   employees.Where(x => x.DeptId == e.DeptId).Average(x => x.Salary)).OrderBy(x=> x.DeptId);
       foreach (var emp in avgsal)
       {
           Console.WriteLine($"Name: {emp.Name} DeptId: {emp.DeptId} Highest Salary: {emp.Salary}  ");
       }

       // Find Highest Paid Employee per Department
       Console.WriteLine("Find Highest Paid Employee per Department");
       var highsalrybydept = employees.GroupBy(e => e.DeptId).Select(e => e.OrderByDescending(e => e.Salary).First());

       foreach (var emp in highsalrybydept)
       {
           Console.WriteLine($"Name: {emp.Name} DeptId: {emp.DeptId} Highest Salary: {emp.Salary}  ");
       }

       // Group by Department and Count Employees
       Console.WriteLine("Group by Department and Count Employees");
       var deptwiseCount = employees.GroupBy(e => e.DeptId).Select(e => new { DeptId = e.Key, count = e.Count() });
       foreach (var emp in deptwiseCount)
       {
           Console.WriteLine($"DeptId : {emp.DeptId} Count: {emp.count}  ");
       }


     // Join with Filtering and Projection
       Console.WriteLine("Join with Filtering and Projection");
       var joinqry = from e in employees
                     join d in departments on e.DeptId equals d.DeptId
                     where e.Salary > 40000
                     select new { e.Name, d.DeptName, e.Salary, e.Age };

       foreach (var emp in joinqry)
       {
           Console.WriteLine($"Name : {emp.Name} Department: {emp.DeptName} Age: {emp.Age} Salary: {emp.Salary} ");
       }
       // Using Aggregate() for Custom Reduction
       var totalSal = employees.Select(e=> e.Salary).Aggregate((a,b) => a + b);

       Console.WriteLine($"Total Salary = {totalSal} ");

       // 🔹 19. Complex Filtering with Multiple Conditions
       var filter = employees.Where(e => e.Age >= 25 && e.Salary > 10000 && e.Name.StartsWith("A"));
       foreach (var g in filter)
       {
           Console.WriteLine($"{g.Name} - {g.Salary}");
       }

       //18. Using ToLookup() for Fast Group Access
       var lookup = employees.ToLookup(x => x.DeptId);

       foreach (var g in lookup)
       {
           Console.WriteLine($"Dept {g.Key}: {string.Join(", ", g.Select(x => x.Name))}");
       }

       //17. Joining Multiple Tables (Simulated)
       Console.WriteLine("17. Joining Multiple Tables (Simulated)");
       var queryMultiJoin = from e in employees
                            join d in departments on e.DeptId equals d.DeptId
                            where e.Salary > 40000 && e.Age > 20
                            select new { e.Name, e.Age, e.Salary, d.DeptName };
       foreach (var emp in queryMultiJoin)
       {
           Console.WriteLine(emp.Name + "," + emp.Age + "," + emp.Salary + "," + emp.DeptName);
       }

       // 16. Filtering Using Any()
       Console.WriteLine("16. Filtering Using Any() DeptWithHighEarners");
       var DeptWithHighEarners = departments.Where(
           d => employees.Any(e => e.DeptId == d.DeptId && e.Salary > 60000));


       foreach (var emp in DeptWithHighEarners)
       {
           Console.WriteLine(emp.DeptName  + "," + emp.DeptId);
       }

       //15. Group Join with Aggregation
       Console.WriteLine("15. Group Join with Aggregation");
       var deptSalary = departments.GroupJoin(employees,
           d => d.DeptId,
           e => e.DeptId,
           (e, d) => new { e.DeptName, totalSal = d.Sum(e => e.Salary) });

       foreach (var emp in deptSalary)
       {
           Console.WriteLine(emp);
       }

       // 12. Distinct and Projection
       Console.WriteLine("12. Distinct and Projection");
       //var DeptNames = employees.Select(e => new { DeptId = e.DeptId,maxsalary =e.Salary  } ).Distinct();
       var DeptNames = employees.Select(e => e.DeptId).Distinct();
       foreach (var emp in DeptNames)
       {
           Console.WriteLine(emp);
       }

       // 11. Cross Join (Cartesian Product)
       Console.WriteLine("11. Cross Join (Cartesian Product)");
       var crossjoin = from e in employees
                       from d in departments
                       select new { e.Name, d.DeptName };

       foreach (var emp in crossjoin)
       {
           Console.WriteLine($"Dept {emp.DeptName} : {emp.Name}");
       }

       //Aggregation – Total Salary by Department
       Console.WriteLine("Aggregation – Total Salary by Department");
       var totsalbydept = employees.GroupBy(e => e.DeptId).
           Select(g => new { deptid = g.Key, TotalSal = g.Sum(x => x.Salary) });

       foreach (var emp in totsalbydept)
       {
           Console.WriteLine($"Dept {emp.deptid} : {emp.TotalSal}"); 
       }

       // 9. Inner Join with Anonymous Projection
       Console.WriteLine("9. Inner Join with Anonymous Projection");
       var joinQuery = employees.Join(departments,
           e => e.DeptId,
           d => d.DeptId,
           (e, d) => new { d.DeptName ,  e.Name, e.Salary }).OrderByDescending(e => e.DeptName ).ThenBy(e=> e.Name);

       foreach (var emp in joinQuery)
       {
           Console.WriteLine( emp.DeptName + "," +  emp.Name + "," + emp.Salary);
       }

       // 8. Partitioning – Skip and Take
       Console.WriteLine("8. Partitioning – Skip and Take");
       var paged = employees.OrderByDescending(e=> e.Salary).Skip(2).Take(2);
       foreach (var emp in paged)
       {
           Console.WriteLine(emp.Name + "," + emp.Salary);
       }


       // Find 3rd highest salary 
       Console.WriteLine("Find 3rd highest salary ");
       var thirdHighSalary = employees.OrderByDescending(x => x.Salary).Skip(2).FirstOrDefault();
       Console.WriteLine(thirdHighSalary.Name + ", " + thirdHighSalary.Salary);

       // Find 3rd highest salary by department
       Console.WriteLine("Find 3rd highest salary by department ");
       //var thirdHighSalarybyDept = employees.GroupBy(e => e.DeptId).Select(x => new { DeptId = x.Key, HighestSalry = x.OrderByDescending(c=> c.Salary).FirstOrDefault() });
       var thirdHighestByDept =
       employees
       .GroupBy(e => e.DeptId)
       .Select(g => new
       {
           DeptId = g.Key,
           ThirdHighestSalary = g
               .OrderByDescending(e => e.Salary)
               .Skip(2)      // Skip 1st & 2nd highest
               .Select(e => e.Salary)
               .FirstOrDefault()
       });
       foreach (var emp in thirdHighestByDept)
       {
           Console.WriteLine(emp.DeptId + ", " + emp.ThirdHighestSalary);
       }

       // Order by Multiple Fields
       Console.WriteLine("Order by Multiple Fields");

       var ordered = employees.OrderByDescending(e => e.Salary).ThenBy(x => x.Name);

       foreach (var emp in ordered)
       {
           Console.WriteLine(emp.Name + ", " + emp.Salary);
       }

       //6. Left Join (using GroupJoin + SelectMany)
       Console.WriteLine("Left Join (using GroupJoin + SelectMany)");
       var leftjoin = from d in departments
                      join e in employees on d.DeptId equals e.DeptId into empGroup
                      from emp in empGroup.DefaultIfEmpty()
                      select new { Department = d.DeptName, Employee = emp?.Name ?? "No Employee" };


       foreach (var emp in leftjoin)
       {
           Console.WriteLine(emp.Department + 
               ", " + emp.Employee);
       }

       // Multi-Key Grouping (by Dept and Age Range)
       Console.WriteLine("Multi-Key Grouping (by Dept and Age Range)");
       var groupMulti = employees.GroupBy(e => new { e.DeptId, AgeGroup = e.Age / 10 * 10 }).Select(
           e => new { DeptId = e.Key, Count = e.Count() }); 
       //.OrderBy(x=> x.DeptId);

       foreach (var emp in groupMulti)
       {
           Console.WriteLine( emp.DeptId + ",Count = " + emp.Count);
       }

       // 🔹 4. Nested Query (Employees above Department Average)
       Console.WriteLine("Nested Query (Employees above Department Average)");
       var aboveavg = employees.Where (e=> e.Salary > 
       employees.Where (x=> x.DeptId == e.DeptId).Average(x=> x.Salary)).OrderBy(x=> x.DeptId);

       foreach (var emp in aboveavg)
       {
           Console.WriteLine("Name = " + emp.Name + ", Dept Id =" + emp.DeptId + ",Salary = " + emp.Salary);
       }

       //Find Highest Paid Employee per Department

       var HIghSalaryByDept = employees.GroupBy(e => e.DeptId).Select(e => e.OrderByDescending(s => s.Salary).First());
       Console.WriteLine("Find Highest Paid Employee per Department");
       foreach (var emp in HIghSalaryByDept)
       {
           Console.WriteLine ("Name = " + emp.Name + ", Dept Id =" + emp.DeptId + ",Salary = " + emp.Salary);
       }
       // 🔹 2. Group by Department and Count Employees
       Console.WriteLine("Group by Department and Count Employees");
       var empCountbyDept = employees.GroupBy(e => e.DeptId).Select(e => new { Deptid = e.Key, count = e.Count() });

       foreach (var emp in empCountbyDept)
       {
           Console.WriteLine(emp);
       }

        //ComplexQuery1 c1 = new ComplexQuery1();
       //c1.getlist();

//1. Join with Filtering and Projection

Console.WriteLine("Get employee details who have salary above 40000");
var query = from e in employees
           join d in departments on e.DeptId equals d.DeptId
           where e.Salary > 40000
           select new { e.Name, d.DeptName, e.Salary };

foreach (var emp in query)
{
   Console.WriteLine(emp);
}


//Group by Department and Count Employees
Console.WriteLine("Group by Department and Count Employees");
var deptCounts = employees.GroupBy(x => x.DeptId).Select(x => new { DeptId = x.Key,Count = x.Count() }).ToList();
Console.WriteLine("Group by Department and Count Employees");
foreach (var dept in deptCounts)
{
   Console.WriteLine(dept);
}

//Find Highest Paid Employee per Department
Console.WriteLine("Find Highest Paid Employee per Department");
var highSalPerDept = employees.GroupBy(x=> x.DeptId).Select(e=> e.OrderByDescending(x=> x.Salary).First()).ToList();
Console.WriteLine("Find Highest Paid Employee per Department");
foreach (var emp in highSalPerDept)
{
   Console.WriteLine("Name=" +  emp.Name + ",Salary=" + emp.Salary);
}

// Nested Query (Employees above Department Average)
Console.WriteLine("Nested Query (Employees above Department Average)");
var aboveAvg = employees.Where (e=> e.Salary > employees.Where (x=> x.DeptId == e.DeptId).Average(x=> x.Salary)).ToList();
foreach (var emp in aboveAvg)
{
   Console.WriteLine("Name=" + emp.Name + ",Salary=" + emp.Salary);
}
// Multi-Key Grouping (by Dept and Age Range)
Console.WriteLine("Multi-Key Grouping (by Dept and Age Range"); 
var deptwiseAvgSalary = employees.GroupBy (e=> e.DeptId).Select (e=> new { deptId = e.Key, salary = e.Average(x => x.Salary) }).ToList() ;
foreach (var emp in deptwiseAvgSalary)
{
   Console.WriteLine( "Deptid = " + emp.deptId  + ",Avg = " + emp.salary);
}

var groupMulti = employees
   .GroupBy(e => new { e.DeptId, AgeGroup = e.Age / 10 * 10 })
   .Select(g => new { g.Key, Count = g.Count() });

foreach (var g in groupMulti)
   Console.WriteLine($"Dept {g.Key.DeptId}, Age {g.Key.AgeGroup}s: {g.Count}");

*/
    }
}

using LINQQuerisWithContext.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace LINQQuerisWithContext.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LINQController : ControllerBase
    {
        private readonly AppDBContext context;
        public LINQController(AppDBContext _context) 
        {
            context = _context;
        }

        // Dynamic Search by Name or Department
        [HttpGet("search")]
        public async Task<IActionResult> GetDepartment(string strSearch)
        {
            if (string.IsNullOrEmpty(strSearch))
                return BadRequest("Search text is required.");
            var Result = await context.Employees.
             Include(e => e.Department).Where(e =>  e.Department.DeptName.Contains(strSearch))
             .ToListAsync();
            return Ok(Result);   
        }

        //Pagination (Page 2, Page Size 5)
        [HttpGet("Pagination")]
        public async Task<IActionResult> Pagination (int page ,int size)
        {
            var result = context.Employees.OrderBy(e=> e.EmpId).Skip((page-1) * size).Take(size);
            return Ok(result);  
        }

        //Filter by Multiple Cities (Using Contains)
        [HttpGet("FilterbyCity")]
        public async Task<IActionResult> FilterDatabyCity (string strCity)
        {
            var result = context.Employees.Where (e=> e.City.Contains(strCity)).ToListAsync();
            return Ok(result);
        }

        //Dynamic Sorting(OrderBy String Property)
        [HttpGet("orderby")]
        public async Task<IActionResult> DynamicOrderBy(string Sortby,bool descending = true)
        {
            try
            {
                var query = descending ? context.Employees.OrderByDescending(e => EF.Property<object>(e, Sortby)) :
                    context.Employees.OrderBy(e => EF.Property<object>(e, Sortby));
                return Ok(query);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //Search Employees with Salary Range
        [HttpGet("getEmpwithSalRange")]
        public async Task<IActionResult> getEmpwithSalRange(double minSal,double MaxSal)
        {
            var result = context.Employees.Where(e => e.Salary >= minSal && e.Salary <=MaxSal).ToListAsync();
            return Ok(result);
        }

        //Employees Grouped by City then Department
        [HttpGet("getEmpgroubyCityDept")]
        public async Task<IActionResult> getEmpgroubyCityDept()
        {
            var result = context.Employees.GroupBy(e=> new {e.Department.DeptName, e.City }).
                Select (g=> new { 
                g.Key.City,
                g.Key.DeptName,
                count = g.Count(),
                AvgSalary = g.Average(e=> e.Salary)
                });
            return Ok(result);
        }

        //Department with Total Employee Salary > 100000
        [HttpGet("GetDeptWithTotSal")]
        public async Task<IActionResult> GetDeptWithTotSal()
        {
            var result = context.Departments.Where(
                d => d.Employees.Sum(e => e.Salary) > 100000).
                Select(d => new { d.DeptName, Total = d.Employees.Sum(e => e.Salary) }).ToList();
            return Ok(result);
        }

        //Employees Hired Recently (Top N by ID or Date)

        [HttpGet("getEmpHiredRecently")]
        public async Task<IActionResult> getEmpHiredRecently(int topN  )
        {
            var result = context.Employees.OrderByDescending(e=> e.EmpId).Take(topN).ToList();
            return Ok(result);
        }

        //Group by with Filtered Aggregation
        [HttpGet("FilteredAggregation")]
        public async Task<IActionResult> FilteredAggregation()
        {
            var result = context.Employees.GroupBy(e=>e.Department.DeptName).Select(
                g=> new { 
                g.Key,
                HighEarners=g.Where(x=> x.Salary>50000).Count(),
                Count = g.Count()
                }).ToList();
            return Ok(result);
        }

        // Find Employees Who Earn More Than Department Average

        [HttpGet("getEmpwhoEarnmorethnAvg")]
        public async Task<IActionResult> getEmpwhoEarnmorethnAvg()
        {
            var result = context.Employees.Where(
                e => e.Salary > e.Department.Employees.Average(e => e.Salary)).ToList();
            return Ok(result);
        }


        // . Department with Maximum Employee Count

        [HttpGet("getDeptwithMaxEmpCount")]
        public async Task<IActionResult> getDeptwithMaxEmpCount()
        {
            var result = context.Departments.
                Select(d => new { d.DeptName, Count = d.Employees.Count() }).
                OrderByDescending(x => x.Count).
                First();
            return Ok(result);
        }


        // Employees Starting with Letter (Case-Insensitive)

        [HttpGet("getEmpwithStartingLetter")]
        public async Task<IActionResult> getEmpwithStartingLetter(string letter)
        {
            var result = context.Employees.Where(
                e=> e.Name.StartsWith(letter,StringComparison.OrdinalIgnoreCase)).ToList();
            return Ok(result);
        }

        // Complex Projection with Aggregation

        [HttpGet("ComplexAggregation")]
        public async Task<IActionResult> ComplexAggregation()
        {
            var result = context.Departments.Select(
                e => new
                {
                    deptName = e.DeptName,
                    TotalSalary = e.Employees.Sum(x => x.Salary),
                    Highest = e.Employees.Select(x => x.Salary).DefaultIfEmpty().Max(),
                    Lowest = e.Employees.Select(x => x.Salary).DefaultIfEmpty().Min(),
                    Count = e.Employees.Count()
                });


            return Ok(result);
        }

        // Join and Filter on Aggregate Result

        [HttpGet("joinFilterAggre")]
        public async Task<IActionResult> joinFilterAggre()
        {
            var result = from e in context.Employees
                         join d in context.Departments
                         on e.DeptId equals d.DeptId
                         where d.Employees.Sum(x => x.Salary) > 80000
                         select new { e.Name, e.Salary };


            return Ok(result);
        }

        //Find Top 2 Salaries per Department
        [HttpGet("top2salperdept")]
        public async Task<IActionResult> top2salperdept()
        {
            var result = context.Departments.Select(
                d => new
                {
                    d.DeptName,
                    topsal = d.Employees.OrderByDescending(x => x.Salary).Take(2)
                }
                );
            return Ok(result);
        }

        //Find Department Having Employee Named “John”
        [HttpGet("findempnamedJohn")]
        public async Task<IActionResult> findempnamedJohn(string strname)
        {
            var result = context.Employees.Where(
                x => x.Name.Contains(strname)).ToList();
            return Ok(result);
        }

        //Use of Aggregate() – Concatenate Names

        [HttpGet("AggregateConcatenate")]
        public async Task<IActionResult> AggregateConcatenate()
        {
            var result = context.Employees.Select(
                e=> e.Name ).AsEnumerable().DefaultIfEmpty().Aggregate((a,b)=> a + "," +  b);
            return Ok(result);
        }

        //Dynamic Filtering with PredicateBuilder


        // end of class


    }
}

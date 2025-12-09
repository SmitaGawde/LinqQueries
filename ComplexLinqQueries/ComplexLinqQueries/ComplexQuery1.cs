using ComplexLinqQueries.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComplexLinqQueries
{
    public class ComplexQuery1
    {
        public void getlist()
        {
            var data = new List<Record>
            {
                new Record { Year = 2025, Id = 1, Date = new DateTime(2025, 10, 10), Stage = 1 },
                new Record { Year = 2025, Id = 2, Date = new DateTime(2025, 10, 11), Stage = 0 },
                new Record { Year = 2024, Id = 3, Date = new DateTime(2025, 10, 10), Stage = 1 },
                new Record { Year = 2024, Id = 4, Date = new DateTime(2025, 10, 12), Stage = 1 },
                new Record { Year = 2024, Id = 5, Date = new DateTime(2025, 10, 13), Stage = 0 },
                new Record { Year = 2023, Id = 6, Date = new DateTime(2025, 10, 14), Stage = 1 }
            };
            var result = data.Where(x => x.Stage == 1).
                GroupBy(x => x.Year).
                Select(g => g.OrderByDescending(x => x.Date).First()).ToList();
            foreach (var item in result)
            {
                Console.WriteLine("Year = " + item.Year + ",Id= " + item.Id + ",Date=" + item.Date + ",Stage=" + item.Stage);
            }
        }
}
}

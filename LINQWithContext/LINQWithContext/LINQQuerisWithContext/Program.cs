using LINQQuerisWithContext.Data;
using LINQQuerisWithContext.Models;
using Microsoft.EntityFrameworkCore;
using System;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers().
    AddJsonOptions(options=>
    {
        options.JsonSerializerOptions.ReferenceHandler =
        System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
    })
    ;
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<AppDBContext>(options =>
options.UseInMemoryDatabase("TestDB")

);
//var options = new DbContextOptionsBuilder<AppDBContext>()
//    .UseInMemoryDatabase("TestDB")
//    .Options;

//using var context = new AppDBContext(options);


var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDBContext>();

    if (!context.Departments.Any())
    {
        var departments = new List<Department>
    {
        new Department{ DeptId = 1 ,DeptName ="HR"},
        new Department{ DeptId = 2,DeptName="IT"},
        new Department{ DeptId = 3,DeptName="Finance"},
        new Department{ DeptId = 4,DeptName="Admin"}
    };

        var employees = new List<Employee>
    {
        new Employee { EmpId = 1, Name = "John", DeptId = 1, Age = 30, Salary = 50000, City = "Mumbai" },
        new Employee { EmpId = 2, Name = "Amit", DeptId = 2, Age = 28, Salary = 70000, City = "Pune" },
        new Employee { EmpId = 3, Name = "Sita", DeptId = 2, Age = 26, Salary = 65000, City = "Delhi" },
        new Employee { EmpId = 4, Name = "Rohit", DeptId = 3, Age = 32, Salary = 72000, City = "Chennai" }
    };

        context.Departments.AddRange(departments);
        context.Employees.AddRange(employees);
        context.SaveChanges();

    }

}
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

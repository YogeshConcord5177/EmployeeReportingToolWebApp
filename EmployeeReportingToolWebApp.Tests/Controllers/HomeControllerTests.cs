using Microsoft.EntityFrameworkCore.InMemory;
using EmployeeReportingToolWebApp.Data;
using EmployeeReportingToolWebApp.Models;
using EmployeeReportingToolWebApp.Controllers;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace EmployeeReportingToolWebApp.Tests.Controllers;

[TestClass]
public class HomeControllerTests
{

    //through this method we are creating a new instance of the ApplicationDbContext class with an in-memory database for testing purposes. This allows us to test the HomeController without affecting the actual database.
    private ApplicationDbContext GetDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: "TestDatabase")
            .Options;
        return new ApplicationDbContext(options);
    }

    // This test method is testing the AddEmployee method of the HomeController class. It creates a new instance of the ApplicationDbContext and HomeController, then creates a new Employee object and calls the AddEmployee method to add it to the database. Finally, it asserts that the number of employees in the database is equal to 1, indicating that the employee was successfully added.
    [TestMethod]
    public void AddEmployee_Should_Add_New_Employee()
    {
        var context = GetDbContext();
        var controller = new HomeController(context);
        var employee = new Employee
        {
            Name = "John Doe",
            Email = "john@gmail.com",
            ContactNumber = "1234567890",
            Salary = 50000,
            Department = "IT",
            Rating = 4.5f,
            JoiningDate = DateTime.Now
        };
        controller.AddEmployee(employee);
        Assert.AreEqual(1, context.Employees.Count());
    }
}

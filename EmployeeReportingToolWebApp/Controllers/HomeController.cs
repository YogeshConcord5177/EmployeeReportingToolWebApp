using EmployeeReportingToolWebApp.Data;
using EmployeeReportingToolWebApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Localization;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Diagnostics;
using System.Globalization;

namespace EmployeeReportingToolWebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        public IActionResult Index()
        {
            return View();
        }
        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public IActionResult AddEmployee(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Employees.Add(employee);
                _context.SaveChanges();
                if (TempData != null)
                {
                    TempData["SuccessMessage"] = "Employee added successfully!";
                }
                return RedirectToAction("AddEmployee");
            }
            return View(employee);
        }
        public IActionResult SearchEmployee(string searchText, int? editId)
        {
            ViewBag.EditId = editId;
            var employees = _context.Employees.Where(x => x.EmployeeId.ToString().Equals(searchText) || x.Name.Contains(searchText)).ToList();
            return View("Employees", employees);
        }
        public IActionResult EditEmployee(int id)
        {
            var employee = _context.Employees.FirstOrDefault(x => x.EmployeeId == id);
            if (employee == null)
            {
                return NotFound();
            }
            return View(employee);

        }

        public IActionResult SearchEmployeeByDept(string searchText)
        {
            List<Employee> employees;

            if (string.IsNullOrEmpty(searchText))
            {
                employees = null;
            }
            else
            {
                employees = _context.Employees
                                    .Where(x => x.Department == searchText)
                                    .ToList();
            }

            return View("FilterByDept", employees);
        }

        [HttpPost]
        public IActionResult EditEmployee(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Employees.Update(employee);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Employee updated successfully";
                return RedirectToAction("Employees");

            }
            return View(employee);
        }


        [HttpPost]
        public IActionResult DeleteEmployee(int employeeId)
        {
            var employee = _context.Employees.FirstOrDefault(x => x.EmployeeId == employeeId);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Employee Deleted Successfully";
            }
            return View("Employees");
        }
        public IActionResult AddEmployee()
        {
            return View();
        }

        public IActionResult Employees()
        {
            //var employees = _context.Employees.ToList();
            return View();
        }

        public IActionResult FilterByDept()
        {
            return View();
        }

        public IActionResult TopPerformers()
        {
            var topEmployees = _context.Employees
                .OrderByDescending(e => e.Rating)
                .ThenByDescending(e => e.Salary)
                .ThenBy(e => e.JoiningDate)
                .Take(10)
                .ToList();
            return View(topEmployees);
        }

        public IActionResult GroupByDept()
        {
            var departments = new List<string>
            {
                "IT",
                "HR",
                "Finance",
                "Sales",
                "Marketing"
            };

            var employeeSummary = _context.Employees
                .GroupBy(e => e.Department)
                .ToDictionary(
                    g => g.Key,
                    g => new
                    {
                        TotalEmployees = g.Count(),
                        AverageSalary = g.Average(e => e.Salary ?? 0),
                        AverageRating = g.Average(e => e.Rating ?? 0)
                    });

            ViewBag.DepartmentSummary = departments.Select(d => new
            {
                Department = d,
                TotalEmployees = employeeSummary.ContainsKey(d)
                                    ? employeeSummary[d].TotalEmployees
                                    : 0,

                AverageSalary = employeeSummary.ContainsKey(d)
                                    ? employeeSummary[d].TotalEmployees > 0
                                        ? employeeSummary[d].AverageSalary.ToString("C")
                                        : "-"
                                    : "-",

                AverageRating = employeeSummary.ContainsKey(d)
                                    ? employeeSummary[d].TotalEmployees > 0
                                        ? "⭐ " + employeeSummary[d].AverageRating.ToString("0.00")
                                        : "-"
                                    : "-"
            }).ToList();

            return View();

        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


    }
}

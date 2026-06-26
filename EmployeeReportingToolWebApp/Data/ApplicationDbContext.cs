using EmployeeReportingToolWebApp.Models;
using Microsoft.EntityFrameworkCore;
namespace EmployeeReportingToolWebApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
    }
}

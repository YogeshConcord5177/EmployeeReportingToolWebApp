using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace EmployeeReportingToolWebApp.Models
{
    public class Employee
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int  EmployeeId { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; } 
        public string? ContactNumber { get; set; }
        public long? Salary { get; set; }
        public string? Department { get; set; }
        public float? Rating { get; set; }
        public DateTime? JoiningDate { get; set; }
    }
}

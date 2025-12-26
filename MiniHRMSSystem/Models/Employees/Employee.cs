using Microsoft.EntityFrameworkCore;
using MiniHRMSSystem.Models.Attendances;
using MiniHRMSSystem.Models.Departments;
using MiniHRMSSystem.Models.LeaveTypes;
using MiniHRMSSystem.Models.Projects;
using MiniHRMSSystem.Models.Salarys;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniHRMSSystem.Models.Employees
{
    [Index(nameof(Email), IsUnique = true)]
    [Index(nameof(Phone), IsUnique = true)]
    public class Employee:BaseEntity
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [ForeignKey("ApplicationUser")]
        public string UserId { get; set; }     // FK to AspNetUsers
        [Required, MaxLength(50)]
        public string FirstName { get; set; }
        [Required, MaxLength(50)]
        public string LastName { get; set; }
        [Required, MaxLength(100), EmailAddress]
        public string Email { get; set; }
        [Required, MaxLength(20)]
        public string Phone { get; set; }
        [ForeignKey("Department")]
        public int? DepartmentId { get; set; }
        [Required, MaxLength(200)]
        public string PhotoFileName { get; set; }
        [Required, MaxLength(300)]
        public string PhotoFilePath { get; set; }

        // Navigation Property
        [ForeignKey(nameof(DepartmentId))]
        public Department? Department { get; set; }
        [ForeignKey(nameof(UserId))]
        public ApplicationUser User { get; set; } // Identity user
        public ICollection<EmployeeDocument> Documents { get; set; }
        public ICollection<Attendance> Attendances { get; set; }
        public ICollection<LeaveRequest> LeaveRequests { get; set; }
        public ICollection<Salary> Salaries { get; set; }
        public ICollection<SalarySlip> SalarySlips { get; set; }
        public ICollection<ProjectEmployee> ProjectEmployees { get; set; } = new List<ProjectEmployee>();
    }
}

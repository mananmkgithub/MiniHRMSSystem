using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MiniHRMSSystem.Models;
using MiniHRMSSystem.Models.Attendances;
using MiniHRMSSystem.Models.Departments;
using MiniHRMSSystem.Models.Employees;
using MiniHRMSSystem.Models.LeaveTypes;
using MiniHRMSSystem.Models.Notification;
using MiniHRMSSystem.Models.Projects;
using MiniHRMSSystem.Models.Salarys;

namespace MiniHRMSSystem.Data
{
    public class Hdbcontext:IdentityDbContext<ApplicationUser>
    {
        public Hdbcontext(DbContextOptions<Hdbcontext> options) : base(options) { }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<EmployeeDocument> EmployeeDocuments { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<LeaveType> LeaveTypes { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectEmployee> ProjectEmployees { get; set; }
        public DbSet<TaskItem> ProjectTasks { get; set; }
        public DbSet<Salary> Salaries { get; set; }
        public DbSet<SalarySlip> SalarySlips { get; set; }
    }
}

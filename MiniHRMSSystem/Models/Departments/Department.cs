using Microsoft.EntityFrameworkCore;
using MiniHRMSSystem.Models.Employees;
using System.ComponentModel.DataAnnotations;

namespace MiniHRMSSystem.Models.Departments
{
    [Index(nameof(Name), IsUnique = true)]
    public class Department:BaseEntity
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; }

        // Navigation Property
        public ICollection<Employee> Employees { get; set; }
    }
}

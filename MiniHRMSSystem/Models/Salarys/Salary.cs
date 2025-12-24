using MiniHRMSSystem.Models.Employees;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniHRMSSystem.Models.Salarys
{
    public class Salary : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        [Required]
        public decimal? BaseSalary { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        [Required]
        public decimal? Allowances { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        [Required]
        public decimal? Deductions { get; set; }
        // Navigation
        [ForeignKey(nameof(EmployeeId))]
        public Employee Employee { get; set; }
    }
}

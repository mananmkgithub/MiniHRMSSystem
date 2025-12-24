using Microsoft.EntityFrameworkCore;
using MiniHRMSSystem.Models.Employees;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniHRMSSystem.Models.Salarys
{
    [Index(nameof(EmployeeId), nameof(SalaryMonth), nameof(SalaryYear), IsUnique = true)]
    public class SalarySlip : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        [Required]
        public int SalaryMonth { get; set; }
        [Required]
        public int SalaryYear { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Required]
        public decimal BaseSalary { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        [Required]
        public decimal Allowances { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        [Required]
        public decimal Deductions { get; set; }
        [Required, MaxLength(200)]
        public string PdfFileName { get; set; }
        [Required, MaxLength(300)]
        public string PdfFilePath { get; set; }

        // Navigation
        [ForeignKey(nameof(EmployeeId))]
        public Employee Employee { get; set; }
    }
}

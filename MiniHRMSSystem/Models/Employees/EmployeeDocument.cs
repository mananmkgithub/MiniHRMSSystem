using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniHRMSSystem.Models.Employees
{
    public class EmployeeDocument:BaseEntity
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        [Required, MaxLength(100)]
        public string DocumentType { get; set; }
        [Required, MaxLength(200)]
        public string FileName { get; set; }
        [Required, MaxLength(300)]
        public string FilePath { get; set; }

        // Navigation
        [ForeignKey(nameof(EmployeeId))]
        public Employee Employee { get; set; }
    }
}

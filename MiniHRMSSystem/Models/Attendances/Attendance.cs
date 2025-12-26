using Microsoft.EntityFrameworkCore;
using MiniHRMSSystem.Models.Employees;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniHRMSSystem.Models.Attendances
{
    [Index(nameof(AttendanceDate), IsUnique = true)]
    public class Attendance:BaseEntity
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        [Required]
        public DateTime AttendanceDate { get; set; }

        [Required]
        public DateTime CheckIn { get; set; }
        public DateTime? CheckOut { get; set; } // Nullable 

        public double ? TotalHours { get; set; }
        [Required,MaxLength(100)]
        public string? WorkType { get; set; } // (Office / WFH / Field Work)
        [Required, MaxLength(20)]
        public string? Status { get; set; } = "Absent"; // Present / Absent / Leave
        [MaxLength(300)]
        public string? Remarks { get; set; }
        // Navigation
        [ForeignKey(nameof(EmployeeId))]
        public Employee Employee { get; set; }
    }
}

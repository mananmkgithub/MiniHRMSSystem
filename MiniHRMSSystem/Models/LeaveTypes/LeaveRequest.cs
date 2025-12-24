using MiniHRMSSystem.Models.Employees;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniHRMSSystem.Models.LeaveTypes
{
    public class LeaveRequest : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        [Required]
        [ForeignKey("LeaveType")]
        public int LeaveTypeId { get; set; }
        [Required]
        public DateTime StartDate { get; set; }
        [Required]
        public DateTime EndDate { get; set; }
        [Required, MaxLength(20)]
        public string Status { get; set; } = "Pending"; // Pending / Approved / Rejected

        // Navigation
        [ForeignKey(nameof(EmployeeId))]
        public Employee Employee { get; set; }
        [ForeignKey(nameof(LeaveTypeId))]
        public LeaveType LeaveType { get; set; }
    }
}

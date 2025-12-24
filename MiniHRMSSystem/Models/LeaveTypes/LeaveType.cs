using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace MiniHRMSSystem.Models.LeaveTypes
{
    [Index(nameof(Name), IsUnique = true)]
    public class LeaveType : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [Required]
        public int MaxDays { get; set; } = 0;
        // Navigation
        public ICollection<LeaveRequest> LeaveRequests { get; set; }
    }
}

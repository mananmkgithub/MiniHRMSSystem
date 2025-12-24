using MiniHRMSSystem.Models.Employees;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniHRMSSystem.Models.Projects
{
    public class TaskItem:BaseEntity
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string Title { get; set; }
        [Required]
        [StringLength(300)]
        public string? Description { get; set; }
        [Required]
        [ForeignKey("Employee")]
        public int AssignedToEmployeeId { get; set; }
        [ForeignKey(nameof(AssignedToEmployeeId))]
        public Employee AssignedTo { get; set; }
        [Required]
        public string Status { get; set; }  // e.g., "Pending", "In Progress", "Completed"
        public DateTime TaskCreatedAt { get; set; }=DateTime.UtcNow;
        public DateTime? DueDate { get; set; }
        // New FK for Project
        [Required]
        [ForeignKey("Project")]
        public int ProjectId { get; set; }
        [ForeignKey(nameof(ProjectId))]
        public Project Project { get; set; }
    }
}

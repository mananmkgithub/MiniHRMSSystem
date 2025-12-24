using MiniHRMSSystem.Models;
using MiniHRMSSystem.Models.Employees;
using MiniHRMSSystem.Models.Projects;
using System.ComponentModel.DataAnnotations;

public class Project:BaseEntity
{
    [Key]
    public int Id { get; set; }
    [Required(ErrorMessage = "Project Name is required")]
    [StringLength(150)]
    public string Name { get; set; }
    [StringLength(400)]
    [Required]
    public string? Description { get; set; }
    [Required]
    public DateTime StartDate { get; set; }
    [Required]
    public DateTime? EndDate { get; set; }
    [Required]
    public string Status { get; set; } // Planned / InProgress / Completed / OnHold
    // Relations - Many to Many
    public ICollection<ProjectEmployee> ProjectEmployees { get; set; }
    // One Project → Many Tasks
    public ICollection<TaskItem> Tasks { get; set; }
}


using MiniHRMSSystem.Models.Employees;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniHRMSSystem.Models.Projects
{
    public class ProjectEmployee:BaseEntity
    {
        [Key]
        int id { get; set; }
        [ForeignKey("Project")]
        public int ProjectId { get; set; }
        [ForeignKey(nameof(ProjectId))]
        public Project Project { get; set; }
        [ForeignKey(nameof(EmployeeId))]
        public int EmployeeId { get; set; }
        [ForeignKey("Employee")]
        public Employee Employee { get; set; }
    }
}

namespace MiniHRMSSystem.ViewModels.Employees
{
    public class EmployeeCreateVm
    {
        public string? UserId { get; set; }
        public int DepartmentId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public IFormFile? Photo { get; set; } // for upload
    }
}

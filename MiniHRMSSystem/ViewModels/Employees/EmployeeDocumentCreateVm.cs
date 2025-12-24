namespace MiniHRMSSystem.ViewModels.Employees
{
    public class EmployeeDocumentCreateVm
    {
        public int EmployeeId { get; set; }
        public string DocumentType { get; set; }
        public IFormFile File { get; set; } // uploaded file
    }
}

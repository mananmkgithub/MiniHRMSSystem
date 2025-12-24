namespace MiniHRMSSystem.ViewModels.Employees
{
    public class EmployeeDocumentVm
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string DocumentType { get; set; }
        public string FileName { get; set; }
        public string FileUrl { get; set; } // generated for download/view
    }
}

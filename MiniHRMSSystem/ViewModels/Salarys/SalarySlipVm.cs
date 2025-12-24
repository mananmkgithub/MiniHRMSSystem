namespace MiniHRMSSystem.ViewModels.Salarys
{
    public class SalarySlipVm
    {
        public int Id { get; set; }
        public string EmployeeName { get; set; }
        public int SalaryMonth { get; set; }
        public int SalaryYear { get; set; }
        public decimal NetSalary { get; set; }
        public string PdfUrl { get; set; }
    }
}

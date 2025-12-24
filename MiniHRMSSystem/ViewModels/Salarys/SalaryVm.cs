namespace MiniHRMSSystem.ViewModels.Salarys
{
    public class SalaryVm
    {
        public int Id { get; set; }
        public string EmployeeName { get; set; }
        public decimal BaseSalary { get; set; }
        public decimal Allowances { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetSalary { get; set; }
    }
}

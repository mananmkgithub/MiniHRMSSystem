namespace MiniHRMSSystem.ViewModels.Salarys
{
    public class SalaryCreateUpdateVm
    {
        public int EmployeeId { get; set; }
        public decimal BaseSalary { get; set; }
        public decimal Allowances { get; set; }
        public decimal Deductions { get; set; }
    }
}

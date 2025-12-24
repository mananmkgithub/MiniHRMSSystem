namespace MiniHRMSSystem.ViewModels.Attendances
{
    public class AttendanceVm
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } // from join
        public DateTime AttendanceDate { get; set; }
        public string Status { get; set; }
    }
}

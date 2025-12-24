namespace MiniHRMSSystem.ViewModels.Attendances
{
    public class AttendanceMarkVmCreate
    {
        public int EmployeeId { get; set; }
        public DateTime AttendanceDate { get; set; }
        public string Status { get; set; } // Present / Absent / Leave
    }
}

namespace Hospital_Management_System.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalPatients { get; set; }
        public int TotalDoctors { get; set; }
        public int TotalAppointments { get; set; }
        public int TotalDepartments { get; set; }
        public int TodayAppointments { get; set; }
        public int PendingAppointments { get; set; }
        public int CompletedAppointments { get; set; }
        public int CancelledAppointments { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal TodayRevenue { get; set; }
        public List<Appointment>? RecentAppointments { get; set; }
        public List<Patient>? RecentPatients { get; set; }
        public List<Doctor>? AvailableDoctors { get; set; }
        public Dictionary<string, int>? AppointmentsByMonth { get; set; }
        public Dictionary<string, int>? PatientsByMonth { get; set; }
    }
}

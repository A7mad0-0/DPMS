namespace DPMS.DTOs.AppointmentDto
{
    public class AppointmentDto
    {
        public long Id { get; set; }
        public long PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public long DentistId { get; set; }
        public string DentistName { get; set; } = string.Empty;
        public long AppointmentStatusId { get; set; }
        public string AppointmentStatusName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime CreationDate { get; set; }
        public string? Notes { get; set; }
    }
}

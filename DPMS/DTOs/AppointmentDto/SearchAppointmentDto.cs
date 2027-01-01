namespace DPMS.DTOs.AppointmentDto
{
    public class SearchAppointmentDto
    {
        public long? PatientId { get; set; }
        public long? DentistId { get; set; }
        public long? AppointmentStatusId { get; set; }
        public DateTimeOffset? StartDate { get; set; }
        public DateTimeOffset? EndDate { get; set; }
    }
}

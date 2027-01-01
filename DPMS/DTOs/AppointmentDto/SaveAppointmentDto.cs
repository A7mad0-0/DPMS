using System.ComponentModel.DataAnnotations;

namespace DPMS.DTOs.AppointmentDto
{
    public class SaveAppointmentDto
    {
        [Required]
        public long? PatientId { get; set; }

        [Required]
        public long? DentistId { get; set; }

        [Required]
        public long? AppointmentStatusId { get; set; }

        [Required]
        public DateTimeOffset? StartDate { get; set; }

        [Required]
        public DateTimeOffset? EndDate { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}

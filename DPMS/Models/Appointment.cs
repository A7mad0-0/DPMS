using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DPMS.Models
{
    [Index(nameof(DentistId), nameof(StartDate), nameof(EndDate))]
    [Index(nameof(PatientId), nameof(StartDate), nameof(EndDate))]
    public class Appointment
    {
        public long Id { get; set; }

        [ForeignKey("Patient")]
        public long PatientId { get; set; }

        [DeleteBehavior(DeleteBehavior.Restrict)]
        public Patient? Patient { get; set; }

        [ForeignKey("Dentist")]
        public long DentistId { get; set; }

        [DeleteBehavior(DeleteBehavior.Restrict)]
        public Dentist? Dentist { get; set; }

        [ForeignKey("AppointmentStatus")]
        public long AppointmentStatusId { get; set; }

        [DeleteBehavior(DeleteBehavior.Restrict)]
        public Lookup? AppointmentStatus { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime CreationDate { get; set; } = DateTime.UtcNow;

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}

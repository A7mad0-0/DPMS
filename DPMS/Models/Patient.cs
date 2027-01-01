using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DPMS.Models
{
    [Index(nameof(NationalId), IsUnique = true)]
    public class Patient
    {
        public long Id { get; set; }

        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? NationalId { get; set; } // Optional

        public DateOnly BirthDate { get; set; }

        [ForeignKey("Gender")]
        public long GenderId { get; set; }

        [DeleteBehavior(DeleteBehavior.Restrict)]
        public Lookup? Gender { get; set; } // Navigation Property

        [StringLength(25)]
        public string PhoneNumber { get; set; } = string.Empty;

        [StringLength(254)]
        public string? Email { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
    }
}

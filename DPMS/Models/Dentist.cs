using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DPMS.Models
{
    [Index(nameof(LicenseNumber), IsUnique = true)]
    public class Dentist
    {
        public long Id { get; set; }

        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        [StringLength(25)]
        public string PhoneNumber { get; set; } = string.Empty;

        [StringLength(254)]
        public string? Email { get; set; }

        [StringLength(50)]
        public string LicenseNumber { get; set; } = string.Empty;

        public DateOnly HireDate { get; set; }

        [ForeignKey("Specialty")]
        public long SpecialtyId { get; set; }

        [DeleteBehavior(DeleteBehavior.Restrict)]
        public Specialty? Specialty { get; set; } // Navigation Property

        [ForeignKey("User")]
        public long? UserId { get; set; }

        [DeleteBehavior(DeleteBehavior.Restrict)]
        public User? User { get; set; }

        public bool IsActive { get; set; } = true;
    }
}

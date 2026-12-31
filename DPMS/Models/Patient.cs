using System.ComponentModel.DataAnnotations;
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

        [StringLength(30)]
        public string Gender { get; set; } = string.Empty;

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

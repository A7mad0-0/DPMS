using System.ComponentModel.DataAnnotations;

namespace DPMS.DTOs.PatientDto
{
    public class SavePatientDto
    {
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? NationalId { get; set; }

        // DateOnly? allows [Required] to detect a missing birth date.
        [Required]
        public DateOnly? BirthDate { get; set; }

        [Required]
        [StringLength(30)]
        public string Gender { get; set; } = string.Empty;

        [Required]
        [Phone]
        [StringLength(25, MinimumLength = 7)]
        public string PhoneNumber { get; set; } = string.Empty;

        [EmailAddress]
        [StringLength(254)]
        public string? Email { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace DPMS.DTOs.DentistDto
{
    public class SaveDentistDto
    {
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [Phone]
        [StringLength(25, MinimumLength = 7)]
        public string PhoneNumber { get; set; } = string.Empty;

        [EmailAddress]
        [StringLength(254)]
        public string? Email { get; set; }

        [Required]
        [StringLength(50)]
        public string LicenseNumber { get; set; } = string.Empty;

        [Required]
        public DateOnly? HireDate { get; set; }

        [Required]
        public long? SpecialtyId { get; set; }
    }
}

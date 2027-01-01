using System.ComponentModel.DataAnnotations;

namespace DPMS.DTOs.DentistDto
{
    // Only creation requires account credentials.
    public class CreateDentistDto : SaveDentistDto
    {
        [Required]
        [StringLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}

using System.ComponentModel.DataAnnotations;

namespace DPMS.DTOs.SpecialtyDto
{
    public class SaveSpecialtyDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }
    }
}

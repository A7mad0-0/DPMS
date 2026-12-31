using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace DPMS.Models
{
    [Index(nameof(Name), IsUnique = true)]
    public class Specialty
    {
        public long Id { get; set; }

        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}

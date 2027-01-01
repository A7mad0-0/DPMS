using System.ComponentModel.DataAnnotations;

namespace DPMS.DTOs.Auth
{
    public class LoginDto
    {
        [Required]
        [StringLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}

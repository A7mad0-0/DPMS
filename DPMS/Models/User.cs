using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace DPMS.Models
{
    [Index(nameof(Username), IsUnique = true)]
    public class User
    {
        public long Id { get; set; }

        [MaxLength(100)]
        public string Username { get; set; } = string.Empty;

        public string HashedPassword { get; set; } = string.Empty;

        public bool IsAdmin { get; set; }

        public bool IsActive { get; set; } = true;
    }
}

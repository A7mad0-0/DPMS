using System.ComponentModel.DataAnnotations;

namespace DPMS.Models
{
    public class Lookup
    {
        public long Id { get; set; }

        public int MajorCode { get; set; } // Lookup Group

        public int MinorCode { get; set; } // 0 = Group Header

        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
    }
}

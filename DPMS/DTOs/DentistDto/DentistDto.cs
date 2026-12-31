namespace DPMS.DTOs.DentistDto
{
    public class DentistDto
    {
        public long Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string LicenseNumber { get; set; } = string.Empty;
        public DateOnly HireDate { get; set; }

        public long SpecialtyId { get; set; }
        public string? SpecialtyName { get; set; }
        public bool IsActive { get; set; }
    }
}

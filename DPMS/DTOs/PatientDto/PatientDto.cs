namespace DPMS.DTOs.PatientDto
{
    // NationalId is not included in patient responses.
    public class PatientDto
    {
        public long Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;

        public DateOnly BirthDate { get; set; }
        public long GenderId { get; set; }
        public string? GenderName { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Address { get; set; }

        public DateTime RegistrationDate { get; set; }
        public bool IsActive { get; set; }
    }
}

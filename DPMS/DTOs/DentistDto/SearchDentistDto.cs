namespace DPMS.DTOs.DentistDto
{
    public class SearchDentistDto
    {
        public string? Name { get; set; }
        public string? PhoneNumber { get; set; }
        public string? LicenseNumber { get; set; }
        public long? SpecialtyId { get; set; }
        public bool? IsActive { get; set; }
    }
}

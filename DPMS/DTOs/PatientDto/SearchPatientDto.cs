namespace DPMS.DTOs.PatientDto
{
    public class SearchPatientDto
    {
        public string? Name { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Gender { get; set; }
        public bool? IsActive { get; set; }
    }
}

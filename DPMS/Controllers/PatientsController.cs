using DPMS.DTOs.PatientDto;
using DPMS.Models;
using Microsoft.AspNetCore.Mvc;

namespace DPMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase
    {
        // All requests use the same lock when reading or changing the list.
        private static readonly Lock patientsLock = new Lock();

        // Mock Data -- Not in the Database
        private static readonly List<Patient> patients = new List<Patient>
        {
            new Patient
            {
                Id = 1,
                FirstName = "Mira",
                LastName = "Vale",
                NationalId = "MOCK-001",
                BirthDate = new DateOnly(1992, 4, 17),
                Gender = "Female",
                PhoneNumber = "202-555-0101",
                Email = "mira.vale@example.com",
                Address = "12 Mockingbird Lane, Sampletown",
                RegistrationDate = DateTime.UtcNow.AddDays(-90)
            },
            new Patient
            {
                Id = 2,
                FirstName = "Evan",
                LastName = "Brooks",
                NationalId = "MOCK-002",
                BirthDate = new DateOnly(1985, 9, 3),
                Gender = "Male",
                PhoneNumber = "202-555-0102",
                Email = "evan.brooks@example.com",
                RegistrationDate = DateTime.UtcNow.AddDays(-75)
            },
            new Patient
            {
                Id = 3,
                FirstName = "Nora",
                LastName = "Vale",
                BirthDate = new DateOnly(2001, 6, 22),
                Gender = "Female",
                PhoneNumber = "202-555-0103",
                RegistrationDate = DateTime.UtcNow.AddDays(-60)
            },
            new Patient
            {
                Id = 4,
                FirstName = "Leo",
                LastName = "Finch",
                NationalId = "MOCK-004",
                BirthDate = new DateOnly(1978, 11, 8),
                Gender = "Male",
                PhoneNumber = "202-555-0104",
                RegistrationDate = DateTime.UtcNow.AddDays(-45)
            },
            new Patient
            {
                Id = 5,
                FirstName = "Ivy",
                LastName = "Reed",
                NationalId = "MOCK-005",
                BirthDate = new DateOnly(1996, 2, 12),
                Gender = "Female",
                PhoneNumber = "202-555-0105",
                RegistrationDate = DateTime.UtcNow.AddDays(-30),
                IsActive = false
            }
        };

        [HttpGet]
        public IActionResult GetByCriteria([FromQuery] SearchPatientDto searchPatientDto)
        {
            lock (patientsLock)
            {
                // Return active patients by default.
                var isActive = searchPatientDto.IsActive ?? true;
                var name = searchPatientDto.Name?.Trim();
                var phoneNumber = searchPatientDto.PhoneNumber?.Trim();
                var gender = searchPatientDto.Gender?.Trim();

                var data = from patient in patients
                           where (string.IsNullOrEmpty(name) ||
                                  (patient.FirstName + " " + patient.LastName).Contains(name, StringComparison.OrdinalIgnoreCase)) &&
                                 (string.IsNullOrEmpty(phoneNumber) || patient.PhoneNumber.Contains(phoneNumber)) &&
                                 (string.IsNullOrEmpty(gender) || patient.Gender.Equals(gender, StringComparison.OrdinalIgnoreCase)) &&
                                 patient.IsActive == isActive
                           orderby patient.Id descending
                           select new PatientDto
                           {
                               Id = patient.Id,
                               FirstName = patient.FirstName,
                               LastName = patient.LastName,
                               FullName = patient.FirstName + " " + patient.LastName,
                               BirthDate = patient.BirthDate,
                               Gender = patient.Gender,
                               PhoneNumber = patient.PhoneNumber,
                               Email = patient.Email,
                               Address = patient.Address,
                               RegistrationDate = patient.RegistrationDate,
                               IsActive = patient.IsActive
                           };

                // ToList() runs the query before releasing the lock.
                return Ok(data.ToList());
            }
        }

        [HttpGet("{id:long}")] // Route Parameter
        public IActionResult GetById(long id)
        {
            lock (patientsLock)
            {
                var data = patients.Select(x => new PatientDto
                {
                    Id = x.Id,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    FullName = x.FirstName + " " + x.LastName,
                    BirthDate = x.BirthDate,
                    Gender = x.Gender,
                    PhoneNumber = x.PhoneNumber,
                    Email = x.Email,
                    Address = x.Address,
                    RegistrationDate = x.RegistrationDate,
                    IsActive = x.IsActive
                }).FirstOrDefault(x => x.Id == id);

                if (data == null)
                {
                    return NotFound();
                }

                return Ok(data);
            }
        }

        [HttpPost]
        public IActionResult Create([FromBody] SavePatientDto patientDto)
        {
            if (patientDto.BirthDate == null)
            {
                return BadRequest("Birth date is required.");
            }

            if (patientDto.BirthDate.Value > DateOnly.FromDateTime(DateTime.UtcNow))
            {
                ModelState.AddModelError("BirthDate", "Birth date cannot be in the future.");
                return ValidationProblem(ModelState);
            }

            var nationalId = patientDto.NationalId?.Trim();
            if (string.IsNullOrWhiteSpace(nationalId))
            {
                nationalId = null;
            }

            lock (patientsLock)
            {
                if (nationalId != null)
                {
                    var existingPatient = patients.FirstOrDefault(x =>
                        string.Equals(x.NationalId, nationalId, StringComparison.OrdinalIgnoreCase));

                    if (existingPatient != null)
                    {
                        return Conflict("A patient with this national ID already exists.");
                    }
                }

                var patient = new Patient
                {
                    Id = (patients.LastOrDefault()?.Id ?? 0) + 1,
                    FirstName = patientDto.FirstName.Trim(),
                    LastName = patientDto.LastName.Trim(),
                    NationalId = nationalId,
                    BirthDate = patientDto.BirthDate.Value,
                    Gender = patientDto.Gender.Trim(),
                    PhoneNumber = patientDto.PhoneNumber.Trim(),
                    Email = patientDto.Email?.Trim(),
                    Address = patientDto.Address?.Trim(),
                    RegistrationDate = DateTime.UtcNow,
                    IsActive = true
                };

                patients.Add(patient);

                var data = new PatientDto
                {
                    Id = patient.Id,
                    FirstName = patient.FirstName,
                    LastName = patient.LastName,
                    FullName = patient.FirstName + " " + patient.LastName,
                    BirthDate = patient.BirthDate,
                    Gender = patient.Gender,
                    PhoneNumber = patient.PhoneNumber,
                    Email = patient.Email,
                    Address = patient.Address,
                    RegistrationDate = patient.RegistrationDate,
                    IsActive = patient.IsActive
                };

                return CreatedAtAction(nameof(GetById), new { id = patient.Id }, data);
            }
        }

        [HttpPut("{id:long}")]
        public IActionResult Update(long id, [FromBody] SavePatientDto patientDto)
        {
            if (patientDto.BirthDate == null)
            {
                return BadRequest("Birth date is required.");
            }

            if (patientDto.BirthDate.Value > DateOnly.FromDateTime(DateTime.UtcNow))
            {
                ModelState.AddModelError("BirthDate", "Birth date cannot be in the future.");
                return ValidationProblem(ModelState);
            }

            var nationalId = patientDto.NationalId?.Trim();
            if (string.IsNullOrWhiteSpace(nationalId))
            {
                nationalId = null;
            }

            lock (patientsLock)
            {
                var patient = patients.FirstOrDefault(f => f.Id == id);
                if (patient == null)
                {
                    return NotFound();
                }

                if (nationalId != null)
                {
                    // The patient can keep their own national ID.
                    var existingPatient = patients.FirstOrDefault(x => x.Id != id &&
                        string.Equals(x.NationalId, nationalId, StringComparison.OrdinalIgnoreCase));

                    if (existingPatient != null)
                    {
                        return Conflict("A patient with this national ID already exists.");
                    }
                }

                patient.FirstName = patientDto.FirstName.Trim();
                patient.LastName = patientDto.LastName.Trim();
                patient.NationalId = nationalId;
                patient.BirthDate = patientDto.BirthDate.Value;
                patient.Gender = patientDto.Gender.Trim();
                patient.PhoneNumber = patientDto.PhoneNumber.Trim();
                patient.Email = patientDto.Email?.Trim();
                patient.Address = patientDto.Address?.Trim();

                var data = new PatientDto
                {
                    Id = patient.Id,
                    FirstName = patient.FirstName,
                    LastName = patient.LastName,
                    FullName = patient.FirstName + " " + patient.LastName,
                    BirthDate = patient.BirthDate,
                    Gender = patient.Gender,
                    PhoneNumber = patient.PhoneNumber,
                    Email = patient.Email,
                    Address = patient.Address,
                    RegistrationDate = patient.RegistrationDate,
                    IsActive = patient.IsActive
                };

                return Ok(data);
            }
        }

        [HttpDelete("{id:long}")]
        public IActionResult Delete(long id)
        {
            lock (patientsLock)
            {
                var patient = patients.FirstOrDefault(f => f.Id == id);
                if (patient == null)
                {
                    return NotFound();
                }

                // Soft delete keeps the patient in the list.
                patient.IsActive = false;
                return NoContent();
            }
        }
    }
}

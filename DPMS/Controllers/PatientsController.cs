using DPMS.DbContexts;
using DPMS.DTOs.PatientDto;
using DPMS.Models;
using Microsoft.AspNetCore.Mvc;

namespace DPMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase
    {
        private readonly DPMSContext _dbContext;

        public PatientsController(DPMSContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetByCriteria([FromQuery] SearchPatientDto searchPatientDto)
        {
            var isActive = searchPatientDto.IsActive ?? true;
            var name = searchPatientDto.Name?.Trim().ToUpper();
            var phoneNumber = searchPatientDto.PhoneNumber?.Trim();
            var gender = searchPatientDto.Gender?.Trim().ToUpper();

            var data = from patient in _dbContext.Patients
                       where (string.IsNullOrEmpty(name) ||
                              (patient.FirstName + " " + patient.LastName).ToUpper().Contains(name)) &&
                             (string.IsNullOrEmpty(phoneNumber) || patient.PhoneNumber.Contains(phoneNumber)) &&
                             (string.IsNullOrEmpty(gender) || patient.Gender.ToUpper() == gender) &&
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
                           RegistrationDate = DateTime.SpecifyKind(patient.RegistrationDate, DateTimeKind.Utc),
                           IsActive = patient.IsActive
                       };

            return Ok(data.ToList());
        }

        [HttpGet("{id:long}")]
        public IActionResult GetById(long id)
        {
            var data = _dbContext.Patients.Select(x => new PatientDto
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
                RegistrationDate = DateTime.SpecifyKind(x.RegistrationDate, DateTimeKind.Utc),
                IsActive = x.IsActive
            }).FirstOrDefault(x => x.Id == id);

            if (data == null)
            {
                return NotFound();
            }

            return Ok(data);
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

            // A database constraint will be needed to prevent concurrent duplicates.
            if (nationalId != null)
            {
                var existingPatient = _dbContext.Patients.FirstOrDefault(x =>
                    x.NationalId != null && x.NationalId.ToUpper() == nationalId.ToUpper());

                if (existingPatient != null)
                {
                    return Conflict("A patient with this national ID already exists.");
                }
            }

            var patient = new Patient
            {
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

            _dbContext.Patients.Add(patient);
            _dbContext.SaveChanges();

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

            var patient = _dbContext.Patients.FirstOrDefault(f => f.Id == id);
            if (patient == null)
            {
                return NotFound();
            }

            var nationalId = patientDto.NationalId?.Trim();
            if (string.IsNullOrWhiteSpace(nationalId))
            {
                nationalId = null;
            }

            if (nationalId != null)
            {
                // The patient can keep their own national ID.
                var existingPatient = _dbContext.Patients.FirstOrDefault(x => x.Id != id &&
                    x.NationalId != null && x.NationalId.ToUpper() == nationalId.ToUpper());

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

            _dbContext.SaveChanges();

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
                RegistrationDate = DateTime.SpecifyKind(patient.RegistrationDate, DateTimeKind.Utc),
                IsActive = patient.IsActive
            };

            return Ok(data);
        }

        [HttpDelete("{id:long}")]
        public IActionResult Delete(long id)
        {
            var patient = _dbContext.Patients.FirstOrDefault(f => f.Id == id);
            if (patient == null)
            {
                return NotFound();
            }

            // Soft Delete
            patient.IsActive = false;
            _dbContext.SaveChanges();

            return NoContent();
        }
    }
}

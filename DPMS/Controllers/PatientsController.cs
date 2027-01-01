using DPMS.DbContexts;
using DPMS.DTOs.PatientDto;
using DPMS.DTOs.Shared;
using DPMS.Enums;
using DPMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DPMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Dentist")]
    public class PatientsController : ControllerBase
    {
        private const string NationalIdIndex = "IX_Patients_NationalId";
        private readonly DPMSContext _dbContext;
        private readonly ILogger<PatientsController> _logger;

        public PatientsController(DPMSContext dbContext, ILogger<PatientsController> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        private IQueryable<Patient> AccessiblePatients()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (role == "Admin")
            {
                return _dbContext.Patients;
            }

            // A cancelled booking alone does not grant access to a patient.
            var userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            return _dbContext.Patients.Where(patient => _dbContext.Appointments.Any(x =>
                x.PatientId == patient.Id && x.Dentist!.UserId == userId && x.Dentist.IsActive &&
                x.AppointmentStatus!.MinorCode != (int)AppointmentStatusMinorCodes.Cancelled));
        }

        [HttpGet("list")]
        public IActionResult List()
        {
            try
            {
                var data = from patient in AccessiblePatients()
                           where patient.IsActive
                           orderby patient.FirstName, patient.LastName, patient.Id
                           select new ListDto
                           {
                               Id = patient.Id,
                               Name = patient.FirstName + " " + patient.LastName
                           };

                return Ok(data.ToList());
            }
            catch (Exception ex)
            {
                _logger.LogError("Error listing patients: {ErrorType}", ex.GetType().Name);
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpGet]
        public IActionResult GetByCriteria([FromQuery] SearchPatientDto searchPatientDto)
        {
            try
            {
                var isActive = searchPatientDto.IsActive ?? true;
                var name = searchPatientDto.Name?.Trim().ToUpper();
                var phoneNumber = searchPatientDto.PhoneNumber?.Trim();

                var data = from patient in AccessiblePatients()
                           from lookup in _dbContext.Lookups
                               .Where(x => x.Id == patient.GenderId)
                               .DefaultIfEmpty() // Left Join
                           where (string.IsNullOrEmpty(name) ||
                                  (patient.FirstName + " " + patient.LastName).ToUpper().Contains(name)) &&
                                 (string.IsNullOrEmpty(phoneNumber) || patient.PhoneNumber.Contains(phoneNumber)) &&
                                 (searchPatientDto.GenderId == null ||
                                  patient.GenderId == searchPatientDto.GenderId) &&
                                 patient.IsActive == isActive
                           orderby patient.Id descending
                           select new PatientDto
                           {
                               Id = patient.Id,
                               FirstName = patient.FirstName,
                               LastName = patient.LastName,
                               FullName = patient.FirstName + " " + patient.LastName,
                               BirthDate = patient.BirthDate,
                               GenderId = patient.GenderId,
                               GenderName = lookup == null ? null : lookup.Name,
                               PhoneNumber = patient.PhoneNumber,
                               Email = patient.Email,
                               Address = patient.Address,
                               RegistrationDate = DateTime.SpecifyKind(patient.RegistrationDate, DateTimeKind.Utc),
                               IsActive = patient.IsActive
                           };

                return Ok(data.ToList());
            }
            catch (Exception ex)
            {
                _logger.LogError("Error retrieving patients: {ErrorType}", ex.GetType().Name);
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpGet("{id:long}")]
        public IActionResult GetById(long id)
        {
            try
            {
                var data = AccessiblePatients().Select(x => new PatientDto
                {
                    Id = x.Id,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    FullName = x.FirstName + " " + x.LastName,
                    BirthDate = x.BirthDate,
                    GenderId = x.GenderId,
                    GenderName = x.Gender == null ? null : x.Gender.Name,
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
            catch (Exception ex)
            {
                _logger.LogError("Error retrieving a patient: {ErrorType}", ex.GetType().Name);
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create([FromBody] SavePatientDto patientDto)
        {
            try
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

                // The unique index also protects against simultaneous requests.
                if (nationalId != null)
                {
                    var existingPatient = _dbContext.Patients.FirstOrDefault(x =>
                        x.NationalId != null && x.NationalId.ToUpper() == nationalId.ToUpper());

                    if (existingPatient != null)
                    {
                        return Conflict("A patient with this national ID already exists.");
                    }
                }

                var gender = _dbContext.Lookups.FirstOrDefault(x =>
                    x.Id == patientDto.GenderId &&
                    x.MajorCode == (int)LookupMajorCodes.PatientGender &&
                    x.MinorCode > 0);

                if (gender == null)
                {
                    return BadRequest("Invalid gender.");
                }

                var patient = new Patient
                {
                    FirstName = patientDto.FirstName.Trim(),
                    LastName = patientDto.LastName.Trim(),
                    NationalId = nationalId,
                    BirthDate = patientDto.BirthDate.Value,
                    GenderId = gender.Id,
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
                    GenderId = patient.GenderId,
                    GenderName = gender.Name,
                    PhoneNumber = patient.PhoneNumber,
                    Email = patient.Email,
                    Address = patient.Address,
                    RegistrationDate = patient.RegistrationDate,
                    IsActive = patient.IsActive
                };

                return CreatedAtAction(nameof(GetById), new { id = patient.Id }, data);
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException is SqlException sqlException)
                {
                    // 2601 quotes the table then the index. 2627 quotes the constraint first.
                    var parts = sqlException.Message.Split('\'');
                    if ((sqlException.Number == 2601 && parts.Length >= 5 && parts[3] == NationalIdIndex) ||
                        (sqlException.Number == 2627 && parts.Length >= 3 && parts[1] == NationalIdIndex))
                    {
                        _logger.LogInformation("Database duplicate detected during patient creation. SQL error: {Number}", sqlException.Number);
                        return Conflict("A patient with this national ID already exists.");
                    }

                    _logger.LogError("Patient creation failed. SQL error: {Number}", sqlException.Number);
                }
                else
                {
                    _logger.LogError("Patient creation failed: {ErrorType}", ex.GetBaseException().GetType().Name);
                }

                return StatusCode(500, "An unexpected error occurred.");
            }
            catch (Exception ex)
            {
                _logger.LogError("Error creating a patient: {ErrorType}", ex.GetType().Name);
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpPut("{id:long}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Update(long id, [FromBody] SavePatientDto patientDto)
        {
            try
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

                var gender = _dbContext.Lookups.FirstOrDefault(x =>
                    x.Id == patientDto.GenderId &&
                    x.MajorCode == (int)LookupMajorCodes.PatientGender &&
                    x.MinorCode > 0);

                if (gender == null)
                {
                    return BadRequest("Invalid gender.");
                }

                patient.FirstName = patientDto.FirstName.Trim();
                patient.LastName = patientDto.LastName.Trim();
                patient.NationalId = nationalId;
                patient.BirthDate = patientDto.BirthDate.Value;
                patient.GenderId = gender.Id;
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
                    GenderId = patient.GenderId,
                    GenderName = gender.Name,
                    PhoneNumber = patient.PhoneNumber,
                    Email = patient.Email,
                    Address = patient.Address,
                    RegistrationDate = DateTime.SpecifyKind(patient.RegistrationDate, DateTimeKind.Utc),
                    IsActive = patient.IsActive
                };

                return Ok(data);
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException is SqlException sqlException)
                {
                    // 2601 quotes the table then the index. 2627 quotes the constraint first.
                    var parts = sqlException.Message.Split('\'');
                    if ((sqlException.Number == 2601 && parts.Length >= 5 && parts[3] == NationalIdIndex) ||
                        (sqlException.Number == 2627 && parts.Length >= 3 && parts[1] == NationalIdIndex))
                    {
                        _logger.LogInformation("Database duplicate detected during patient update. SQL error: {Number}", sqlException.Number);
                        return Conflict("A patient with this national ID already exists.");
                    }

                    _logger.LogError("Patient update failed. SQL error: {Number}", sqlException.Number);
                }
                else
                {
                    _logger.LogError("Patient update failed: {ErrorType}", ex.GetBaseException().GetType().Name);
                }

                return StatusCode(500, "An unexpected error occurred.");
            }
            catch (Exception ex)
            {
                _logger.LogError("Error updating a patient: {ErrorType}", ex.GetType().Name);
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpDelete("{id:long}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(long id)
        {
            try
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
            catch (Exception ex)
            {
                _logger.LogError("Error deactivating a patient: {ErrorType}", ex.GetType().Name);
                return StatusCode(500, "An unexpected error occurred.");
            }
        }
    }
}

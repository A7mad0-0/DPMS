using DPMS.DbContexts;
using DPMS.DTOs.DentistDto;
using DPMS.Models;
using Microsoft.AspNetCore.Mvc;

namespace DPMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DentistsController : ControllerBase
    {
        private readonly DPMSContext _dbContext;

        public DentistsController(DPMSContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetByCriteria([FromQuery] SearchDentistDto searchDentistDto)
        {
            var isActive = searchDentistDto.IsActive ?? true;
            var name = searchDentistDto.Name?.Trim().ToUpper();
            var phoneNumber = searchDentistDto.PhoneNumber?.Trim();
            var licenseNumber = searchDentistDto.LicenseNumber?.Trim().ToUpper();

            var data = from dentist in _dbContext.Dentists
                       // Left Join: keep the dentist even if the specialty is missing.
                       from specialty in _dbContext.Specialties
                           .Where(x => x.Id == dentist.SpecialtyId)
                           .DefaultIfEmpty()
                       where (string.IsNullOrEmpty(name) ||
                              (dentist.FirstName + " " + dentist.LastName).ToUpper().Contains(name)) &&
                             (string.IsNullOrEmpty(phoneNumber) || dentist.PhoneNumber.Contains(phoneNumber)) &&
                             (string.IsNullOrEmpty(licenseNumber) || dentist.LicenseNumber.ToUpper().Contains(licenseNumber)) &&
                             (searchDentistDto.SpecialtyId == null || dentist.SpecialtyId == searchDentistDto.SpecialtyId) &&
                             dentist.IsActive == isActive
                       orderby dentist.Id descending
                       select new DentistDto
                       {
                           Id = dentist.Id,
                           FirstName = dentist.FirstName,
                           LastName = dentist.LastName,
                           FullName = dentist.FirstName + " " + dentist.LastName,
                           PhoneNumber = dentist.PhoneNumber,
                           Email = dentist.Email,
                           LicenseNumber = dentist.LicenseNumber,
                           HireDate = dentist.HireDate,
                           SpecialtyId = dentist.SpecialtyId,
                           SpecialtyName = specialty == null ? null : specialty.Name,
                           IsActive = dentist.IsActive
                       };

            return Ok(data.ToList());
        }

        [HttpGet("{id:long}")]
        public IActionResult GetById(long id)
        {
            var data = from dentist in _dbContext.Dentists
                       from specialty in _dbContext.Specialties
                           .Where(x => x.Id == dentist.SpecialtyId)
                           .DefaultIfEmpty()
                       where dentist.Id == id
                       select new DentistDto
                       {
                           Id = dentist.Id,
                           FirstName = dentist.FirstName,
                           LastName = dentist.LastName,
                           FullName = dentist.FirstName + " " + dentist.LastName,
                           PhoneNumber = dentist.PhoneNumber,
                           Email = dentist.Email,
                           LicenseNumber = dentist.LicenseNumber,
                           HireDate = dentist.HireDate,
                           SpecialtyId = dentist.SpecialtyId,
                           SpecialtyName = specialty == null ? null : specialty.Name,
                           IsActive = dentist.IsActive
                       };

            var dentistDto = data.FirstOrDefault();
            if (dentistDto == null)
            {
                return NotFound();
            }

            return Ok(dentistDto);
        }

        [HttpPost]
        public IActionResult Create([FromBody] SaveDentistDto dentistDto)
        {
            if (dentistDto.HireDate == null || dentistDto.SpecialtyId == null)
            {
                return BadRequest("Hire date and specialty are required.");
            }

            var specialty = _dbContext.Specialties.FirstOrDefault(x =>
                x.Id == dentistDto.SpecialtyId && x.IsActive);

            if (specialty == null)
            {
                return BadRequest("The selected specialty does not exist or is inactive.");
            }

            // A database constraint will be needed to prevent concurrent duplicates.
            var licenseNumber = dentistDto.LicenseNumber.Trim();
            var existingDentist = _dbContext.Dentists.FirstOrDefault(x =>
                x.LicenseNumber.ToUpper() == licenseNumber.ToUpper());

            if (existingDentist != null)
            {
                return Conflict("A dentist with this license number already exists.");
            }

            var dentist = new Dentist
            {
                FirstName = dentistDto.FirstName.Trim(),
                LastName = dentistDto.LastName.Trim(),
                PhoneNumber = dentistDto.PhoneNumber.Trim(),
                Email = dentistDto.Email?.Trim(),
                LicenseNumber = licenseNumber,
                HireDate = dentistDto.HireDate.Value,
                SpecialtyId = specialty.Id,
                IsActive = true
            };

            _dbContext.Dentists.Add(dentist);
            _dbContext.SaveChanges();

            var data = new DentistDto
            {
                Id = dentist.Id,
                FirstName = dentist.FirstName,
                LastName = dentist.LastName,
                FullName = dentist.FirstName + " " + dentist.LastName,
                PhoneNumber = dentist.PhoneNumber,
                Email = dentist.Email,
                LicenseNumber = dentist.LicenseNumber,
                HireDate = dentist.HireDate,
                SpecialtyId = dentist.SpecialtyId,
                SpecialtyName = specialty.Name,
                IsActive = dentist.IsActive
            };

            return CreatedAtAction(nameof(GetById), new { id = dentist.Id }, data);
        }

        [HttpPut("{id:long}")]
        public IActionResult Update(long id, [FromBody] SaveDentistDto dentistDto)
        {
            if (dentistDto.HireDate == null || dentistDto.SpecialtyId == null)
            {
                return BadRequest("Hire date and specialty are required.");
            }

            var dentist = _dbContext.Dentists.FirstOrDefault(f => f.Id == id);
            if (dentist == null)
            {
                return NotFound();
            }

            var specialty = _dbContext.Specialties.FirstOrDefault(x =>
                x.Id == dentistDto.SpecialtyId && x.IsActive);

            if (specialty == null)
            {
                return BadRequest("The selected specialty does not exist or is inactive.");
            }

            var licenseNumber = dentistDto.LicenseNumber.Trim();
            var existingDentist = _dbContext.Dentists.FirstOrDefault(x =>
                x.Id != id && x.LicenseNumber.ToUpper() == licenseNumber.ToUpper());

            if (existingDentist != null)
            {
                return Conflict("A dentist with this license number already exists.");
            }

            dentist.FirstName = dentistDto.FirstName.Trim();
            dentist.LastName = dentistDto.LastName.Trim();
            dentist.PhoneNumber = dentistDto.PhoneNumber.Trim();
            dentist.Email = dentistDto.Email?.Trim();
            dentist.LicenseNumber = licenseNumber;
            dentist.HireDate = dentistDto.HireDate.Value;
            dentist.SpecialtyId = specialty.Id;

            _dbContext.SaveChanges();

            var data = new DentistDto
            {
                Id = dentist.Id,
                FirstName = dentist.FirstName,
                LastName = dentist.LastName,
                FullName = dentist.FirstName + " " + dentist.LastName,
                PhoneNumber = dentist.PhoneNumber,
                Email = dentist.Email,
                LicenseNumber = dentist.LicenseNumber,
                HireDate = dentist.HireDate,
                SpecialtyId = dentist.SpecialtyId,
                SpecialtyName = specialty.Name,
                IsActive = dentist.IsActive
            };

            return Ok(data);
        }

        [HttpDelete("{id:long}")]
        public IActionResult Delete(long id)
        {
            var dentist = _dbContext.Dentists.FirstOrDefault(f => f.Id == id);
            if (dentist == null)
            {
                return NotFound();
            }

            dentist.IsActive = false;
            _dbContext.SaveChanges();

            return NoContent();
        }
    }
}

using DPMS.DbContexts;
using DPMS.DTOs.SpecialtyDto;
using DPMS.Models;
using Microsoft.AspNetCore.Mvc;

namespace DPMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpecialtiesController : ControllerBase
    {
        private readonly DPMSContext _dbContext;

        public SpecialtiesController(DPMSContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetByCriteria([FromQuery] SearchSpecialtyDto searchSpecialtyDto)
        {
            var name = searchSpecialtyDto.Name?.Trim().ToUpper();
            var isActive = searchSpecialtyDto.IsActive ?? true;

            var data = from specialty in _dbContext.Specialties
                       where (string.IsNullOrEmpty(name) || specialty.Name.ToUpper().Contains(name)) &&
                             specialty.IsActive == isActive
                       orderby specialty.Id descending
                       select new SpecialtyDto
                       {
                           Id = specialty.Id,
                           Name = specialty.Name,
                           Description = specialty.Description,
                           IsActive = specialty.IsActive
                       };

            return Ok(data.ToList());
        }

        [HttpGet("{id:long}")]
        public IActionResult GetById(long id)
        {
            var data = _dbContext.Specialties.Select(x => new SpecialtyDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                IsActive = x.IsActive
            }).FirstOrDefault(x => x.Id == id);

            if (data == null)
            {
                return NotFound();
            }

            return Ok(data);
        }

        [HttpPost]
        public IActionResult Create([FromBody] SaveSpecialtyDto specialtyDto)
        {
            var name = specialtyDto.Name.Trim();

            // A database constraint will be needed to prevent concurrent duplicates.
            var existingSpecialty = _dbContext.Specialties.FirstOrDefault(x =>
                x.Name.ToUpper() == name.ToUpper());

            if (existingSpecialty != null)
            {
                return Conflict("A specialty with this name already exists.");
            }

            var specialty = new Specialty
            {
                Name = name,
                Description = specialtyDto.Description?.Trim(),
                IsActive = true
            };

            _dbContext.Specialties.Add(specialty);
            _dbContext.SaveChanges();

            var data = new SpecialtyDto
            {
                Id = specialty.Id,
                Name = specialty.Name,
                Description = specialty.Description,
                IsActive = specialty.IsActive
            };

            return CreatedAtAction(nameof(GetById), new { id = specialty.Id }, data);
        }

        [HttpPut("{id:long}")]
        public IActionResult Update(long id, [FromBody] SaveSpecialtyDto specialtyDto)
        {
            var specialty = _dbContext.Specialties.FirstOrDefault(f => f.Id == id);
            if (specialty == null)
            {
                return NotFound();
            }

            var name = specialtyDto.Name.Trim();
            var existingSpecialty = _dbContext.Specialties.FirstOrDefault(x =>
                x.Id != id && x.Name.ToUpper() == name.ToUpper());

            if (existingSpecialty != null)
            {
                return Conflict("A specialty with this name already exists.");
            }

            specialty.Name = name;
            specialty.Description = specialtyDto.Description?.Trim();

            _dbContext.SaveChanges();

            var data = new SpecialtyDto
            {
                Id = specialty.Id,
                Name = specialty.Name,
                Description = specialty.Description,
                IsActive = specialty.IsActive
            };

            return Ok(data);
        }

        [HttpDelete("{id:long}")]
        public IActionResult Delete(long id)
        {
            var specialty = _dbContext.Specialties.FirstOrDefault(f => f.Id == id);
            if (specialty == null)
            {
                return NotFound();
            }

            var dentist = _dbContext.Dentists.FirstOrDefault(x => x.SpecialtyId == id && x.IsActive);
            if (dentist != null)
            {
                return Conflict("Cannot deactivate a specialty assigned to active dentists.");
            }

            specialty.IsActive = false;
            _dbContext.SaveChanges();

            return NoContent();
        }
    }
}

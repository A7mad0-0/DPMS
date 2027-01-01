using DPMS.DbContexts;
using DPMS.DTOs.SpecialtyDto;
using DPMS.DTOs.Shared;
using DPMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DPMS.Controllers
{
        [Route("api/[controller]")]
        [ApiController]
        [Authorize(Roles = "Admin,Dentist")]
        public class SpecialtiesController : ControllerBase
        {
                private const string NameIndex = "IX_Specialties_Name";
                private readonly DPMSContext _dbContext;
                private readonly ILogger<SpecialtiesController> _logger;

                public SpecialtiesController(DPMSContext dbContext, ILogger<SpecialtiesController> logger)
                {
                        _dbContext = dbContext;
                        _logger = logger;
                }

                [HttpGet("list")]
                public IActionResult List()
                {
                        try
                        {
                                var data = from specialty in _dbContext.Specialties
                                           where specialty.IsActive
                                           orderby specialty.Name
                                           select new ListDto
                                           {
                                                   Id = specialty.Id,
                                                   Name = specialty.Name
                                           };

                                return Ok(data.ToList());
                        }
                        catch (Exception ex)
                        {
                                _logger.LogError("Error listing specialties: {ErrorType}", ex.GetType().Name);
                                return StatusCode(500, "An unexpected error occurred.");
                        }
                }

                [HttpGet]
                public IActionResult GetByCriteria([FromQuery] SearchSpecialtyDto searchSpecialtyDto)
                {
                        try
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
                        catch (Exception ex)
                        {
                                _logger.LogError("Error retrieving specialties: {ErrorType}", ex.GetType().Name);
                                return StatusCode(500, "An unexpected error occurred.");
                        }
                }

                [HttpGet("{id:long}")]
                public IActionResult GetById(long id)
                {
                        try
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
                        catch (Exception ex)
                        {
                                _logger.LogError("Error retrieving a specialty: {ErrorType}", ex.GetType().Name);
                                return StatusCode(500, "An unexpected error occurred.");
                        }
                }

                [HttpPost]
                [Authorize(Roles = "Admin")]
                public IActionResult Create([FromBody] SaveSpecialtyDto specialtyDto)
                {
                        try
                        {
                                var name = specialtyDto.Name.Trim();

                                // The unique index also protects against simultaneous requests.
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
                        catch (DbUpdateException ex)
                        {
                                if (ex.InnerException is SqlException sqlException)
                                {
                                        // 2601 quotes the table then the index. 2627 quotes the constraint first.
                                        var parts = sqlException.Message.Split('\'');
                                        if ((sqlException.Number == 2601 && parts.Length >= 5 && parts[3] == NameIndex) ||
                                            (sqlException.Number == 2627 && parts.Length >= 3 && parts[1] == NameIndex))
                                        {
                                                _logger.LogInformation("Database duplicate detected during specialty creation. SQL error: {Number}", sqlException.Number);
                                                return Conflict("A specialty with this name already exists.");
                                        }

                                        _logger.LogError("Specialty creation failed. SQL error: {Number}", sqlException.Number);
                                }
                                else
                                {
                                        _logger.LogError("Specialty creation failed: {ErrorType}", ex.GetBaseException().GetType().Name);
                                }

                                return StatusCode(500, "An unexpected error occurred.");
                        }
                        catch (Exception ex)
                        {
                                _logger.LogError("Error creating a specialty: {ErrorType}", ex.GetType().Name);
                                return StatusCode(500, "An unexpected error occurred.");
                        }
                }

                [HttpPut("{id:long}")]
                [Authorize(Roles = "Admin")]
                public IActionResult Update(long id, [FromBody] SaveSpecialtyDto specialtyDto)
                {
                        try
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
                        catch (DbUpdateException ex)
                        {
                                if (ex.InnerException is SqlException sqlException)
                                {
                                        // 2601 quotes the table then the index. 2627 quotes the constraint first.
                                        var parts = sqlException.Message.Split('\'');
                                        if ((sqlException.Number == 2601 && parts.Length >= 5 && parts[3] == NameIndex) ||
                                            (sqlException.Number == 2627 && parts.Length >= 3 && parts[1] == NameIndex))
                                        {
                                                _logger.LogInformation("Database duplicate detected during specialty update. SQL error: {Number}", sqlException.Number);
                                                return Conflict("A specialty with this name already exists.");
                                        }

                                        _logger.LogError("Specialty update failed. SQL error: {Number}", sqlException.Number);
                                }
                                else
                                {
                                        _logger.LogError("Specialty update failed: {ErrorType}", ex.GetBaseException().GetType().Name);
                                }

                                return StatusCode(500, "An unexpected error occurred.");
                        }
                        catch (Exception ex)
                        {
                                _logger.LogError("Error updating a specialty: {ErrorType}", ex.GetType().Name);
                                return StatusCode(500, "An unexpected error occurred.");
                        }
                }

                [HttpDelete("{id:long}")]
                [Authorize(Roles = "Admin")]
                public IActionResult Delete(long id)
                {
                        try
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
                        catch (Exception ex)
                        {
                                _logger.LogError("Error deactivating a specialty: {ErrorType}", ex.GetType().Name);
                                return StatusCode(500, "An unexpected error occurred.");
                        }
                }
        }
}

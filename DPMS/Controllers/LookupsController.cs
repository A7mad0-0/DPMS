using DPMS.DbContexts;
using DPMS.DTOs.Shared;
using DPMS.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DPMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Dentist")]
    public class LookupsController : ControllerBase
    {
        private readonly DPMSContext _dbContext;
        private readonly ILogger<LookupsController> _logger;

        public LookupsController(DPMSContext dbContext, ILogger<LookupsController> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        [HttpGet("by-major-code/{majorCode:int}")]
        public IActionResult ByMajorCode(int majorCode)
        {
            try
            {
                if (!Enum.IsDefined(typeof(LookupMajorCodes), majorCode))
                {
                    return BadRequest("Invalid lookup group.");
                }

                var role = User.FindFirst(ClaimTypes.Role)?.Value;
                if (role != "Admin" && majorCode != (int)LookupMajorCodes.PatientGender &&
                    majorCode != (int)LookupMajorCodes.AppointmentStatus)
                {
                    return Forbid();
                }

                var data = from lookup in _dbContext.Lookups
                           where lookup.MajorCode == majorCode && lookup.MinorCode > 0
                           orderby lookup.MinorCode
                           select new ListDto
                           {
                               Id = lookup.Id,
                               Name = lookup.Name
                           };

                return Ok(data.ToList());
            }
            catch (Exception ex)
            {
                _logger.LogError("Error retrieving lookups: {ErrorType}", ex.GetType().Name);
                return StatusCode(500, "An unexpected error occurred.");
            }
        }
    }
}

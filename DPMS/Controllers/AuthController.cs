using DPMS.DbContexts;
using DPMS.DTOs.Auth;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace DPMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly DPMSContext _dbContext;
        private readonly ILogger<AuthController> _logger;

        // Reuse one in-memory hash so missing and inactive users also take time to verify.
        private static readonly string DummyPasswordHash =
            BCrypt.Net.BCrypt.HashPassword(
                RandomNumberGenerator.GetHexString(32),
                workFactor: 12);

        public AuthController(DPMSContext dbContext, ILogger<AuthController> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        [HttpPost("Login")]
        public IActionResult Login([FromBody] LoginDto loginDto)
        {
            try
            {
                // BCrypt limits passwords to 72 bytes. A UTF-8 character can use several bytes.
                if (Encoding.UTF8.GetByteCount(loginDto.Password) > 72)
                {
                    return BadRequest("Password cannot exceed 72 UTF-8 bytes.");
                }

                var username = loginDto.Username.Trim();

                var user = _dbContext.Users.FirstOrDefault(x =>
                    x.Username == username);

                var hashedPassword = DummyPasswordHash;

                if (user != null && user.IsActive)
                {
                    hashedPassword = user.HashedPassword;
                }

                var isValidPassword = BCrypt.Net.BCrypt.Verify(
                    loginDto.Password,
                    hashedPassword);

                if (user == null || !user.IsActive || !isValidPassword)
                {
                    return Unauthorized("Invalid username or password.");
                }

                // Generate JWT in Step 9
                return Ok("Login successful.");
            }
            catch (Exception ex)
            {
                _logger.LogError("Unexpected login error: {ErrorType}", ex.GetType().Name);
                return StatusCode(500, "An unexpected error occurred.");
            }
        }
    }
}

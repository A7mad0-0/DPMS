using DPMS.DbContexts;
using DPMS.DTOs.Auth;
using DPMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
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
        private readonly IConfiguration _configuration;

        // Reuse one in-memory hash so missing and inactive users also take time to verify.
        private static readonly string DummyPasswordHash =
            BCrypt.Net.BCrypt.HashPassword(
                RandomNumberGenerator.GetHexString(32),
                workFactor: 12);

        public AuthController(DPMSContext dbContext, ILogger<AuthController> logger, IConfiguration configuration)
        {
            _dbContext = dbContext;
            _logger = logger;
            _configuration = configuration;
        }

        [AllowAnonymous]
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

                if (!user.IsAdmin && !_dbContext.Dentists.Any(x => x.UserId == user.Id && x.IsActive))
                {
                    return Unauthorized("Invalid username or password.");
                }

                var token = GenerateJwtToken(user);
                return Ok(token);
            }
            catch (Exception ex)
            {
                _logger.LogError("Unexpected login error: {ErrorType}", ex.GetType().Name);
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        private TokenDto GenerateJwtToken(User user)
        {
            var role = user.IsAdmin ? "Admin" : "Dentist";
            var claims = new List<Claim>();
            claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));
            claims.Add(new Claim(ClaimTypes.Name, user.Username));
            claims.Add(new Claim(ClaimTypes.Role, role));

            var key = new SymmetricSecurityKey(Convert.FromBase64String(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var tokenSettings = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                signingCredentials: creds,
                expires: DateTime.UtcNow.AddMinutes(_configuration.GetValue<int>("Jwt:ExpirationMinutes"))
            );

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.WriteToken(tokenSettings);
            return new TokenDto { Token = token, Role = role };
        }
    }
}

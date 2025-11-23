using Microsoft.AspNetCore.Mvc;
using HomeDirectAPI.Data;
using HomeDirectAPI.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using BCrypt.Net;

namespace HomeDirectAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // POST: api/Auth/login
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto loginDto)
        {
            if (loginDto == null || string.IsNullOrWhiteSpace(loginDto.Email) || string.IsNullOrWhiteSpace(loginDto.Password))
                return BadRequest("Email and password are required.");

            var user = _context.Users.FirstOrDefault(u => u.Email == loginDto.Email);
            if (user == null)
                return Unauthorized("Invalid email or password.");

            // BCrypt password check
            if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, user.Password))
                return Unauthorized("Invalid email or password.");

            // Prevent NULL role
            if (string.IsNullOrEmpty(user.Role))
                user.Role = "tenant";

            var token = GenerateJwtToken(user);
            

            return Ok(new
            {
                token,
                user = new
                {
                    user.Id,
                    user.First_Name,
                    user.Last_Name,
                    user.Email,
                    user.Role,
                    user.Completed,
                    user.ProfileImageUrl
                }
            });
        }

        private string GenerateJwtToken(User user)
        {
            var jwtKey = _config["Jwt:Key"]!;
            var jwtIssuer = _config["Jwt:Issuer"]!;
            var jwtAudience = _config["Jwt:Audience"]!;

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // SAFE CLAIMS — no null values allowed
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),                         // required
                new Claim(ClaimTypes.Email, user.Email ?? ""),                                    // safe
                new Claim(ClaimTypes.Name, (user.First_Name ?? "") + " " + (user.Last_Name ?? "")), // safe
                new Claim(ClaimTypes.Role, user.Role ?? "tenant")                                  // safe
            };

            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(3),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

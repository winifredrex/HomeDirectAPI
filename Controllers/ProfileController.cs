using Microsoft.AspNetCore.Mvc;
using HomeDirectAPI.Data;
using HomeDirectAPI.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
namespace HomeDirectAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] 
    public class ProfileController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProfileController(AppDbContext context)
        {
            _context = context;
        }

        // Helper method to get current logged-in user ID from JWT
        private int GetCurrentUserId()
        {
            var userIdClaim =
                User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value ??
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userIdClaim == null)
                throw new Exception("User not authenticated");

            return int.Parse(userIdClaim);
        }



        // GET: api/profile/me
        [HttpGet("me")]
        public IActionResult GetCurrentProfile()
        {
            var userId = GetCurrentUserId();
            var user = _context.Users
                .Where(u => u.Id == userId)
                .Select(u => new
                {
                    u.Id,
                    firstName = u.First_Name,
                    lastName = u.Last_Name,
                    u.Email,
                    u.Role,
                    u.Phone,
                    u.Address,
                    u.City,
                    u.State,
                    u.Bio,
                    profileImage = u.ProfileImageUrl,
                    u.Completed
                })
                .FirstOrDefault();


            if (user == null) return NotFound("User not found.");

            return Ok(user);
        }

        // PUT: api/profile/me
        [HttpPut("me")]
        public IActionResult CompleteProfile([FromBody] CompleteProfileDto profileDto)
        {
            if (profileDto == null)
                return BadRequest("Profile data is required.");

            var userId = GetCurrentUserId();
            var user = _context.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null) return NotFound("User not found.");

            user.Role = profileDto.Role;
            user.Phone = profileDto.Phone;
            user.Address = profileDto.Address;
            user.City = profileDto.City;
            user.State = profileDto.State;
            user.Bio = profileDto.Bio;
            user.ProfileImageUrl = profileDto.ProfileImageUrl;
            user.Completed = profileDto.Completed;

            _context.SaveChanges();

            return Ok(new { Message = "Profile updated successfully." });
        }

        // POST: api/profile/me/upload-image
        [HttpPost("me/upload-image")]
        public IActionResult UploadProfileImage([FromForm] UploadFileDto uploadDto)
        {
            var userId = GetCurrentUserId();
            var user = _context.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null) return NotFound("User not found.");

            var file = uploadDto.File;
            if (file == null || file.Length == 0) return BadRequest("No file uploaded.");

            var uploadDir = Path.Combine("wwwroot", "images", "profiles");
            if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);

            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploadDir, fileName);

            using (var stream = System.IO.File.Create(filePath))
            {
                file.CopyTo(stream);
            }

            user.ProfileImageUrl = $"/images/profiles/{fileName}";
            _context.SaveChanges();

            return Ok(new { Message = "Profile image uploaded", ImageUrl = user.ProfileImageUrl });
        }
    }
}

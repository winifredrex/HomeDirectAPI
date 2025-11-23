using Microsoft.AspNetCore.Mvc;
using HomeDirectAPI.Data;
using HomeDirectAPI.Models;
using BCrypt.Net; // Add this at the top



namespace HomeDirectAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SignupController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SignupController(AppDbContext context)
        {
            _context = context;
        }

        // -----------------------
        // GET all users
        // -----------------------
        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = _context.Users
                .Select(u => new 
                { 
                    u.Id, 
                    u.First_Name, 
                    u.Last_Name, 
                    u.Email, 
                    u.Created_At 
                })
                .ToList();

            return Ok(users);
        }

        // -----------------------
        // GET single user by id
        // -----------------------
        [HttpGet("{id}")]
        public IActionResult GetUser(int id)
        {
            var user = _context.Users
                .Where(u => u.Id == id)
                .Select(u => new 
                { 
                    u.Id, 
                    u.First_Name, 
                    u.Last_Name, 
                    u.Email, 
                    u.Created_At 
                })
                .FirstOrDefault();

            if (user == null)
                return NotFound("User not found.");

            return Ok(user);
        }

        // -----------------------
        // POST - Register new user
        // -----------------------
// Inside SignupController.cs

// -----------------------
// POST - Register new user
// -----------------------
    [HttpPost]
    public IActionResult Register([FromBody] User newUser)
    {
        if (newUser == null ||
            string.IsNullOrEmpty(newUser.First_Name) ||
            string.IsNullOrEmpty(newUser.Last_Name) ||
            string.IsNullOrEmpty(newUser.Email) ||
            string.IsNullOrEmpty(newUser.Password))
        {
            return BadRequest("All fields are required.");
        }

        var existing = _context.Users.FirstOrDefault(u => u.Email == newUser.Email);
        if (existing != null)
            return Conflict("Email already exists.");

        newUser.Created_At = DateTime.UtcNow;

        // 🔥 HASH PASSWORD
        newUser.Password = BCrypt.Net.BCrypt.HashPassword(newUser.Password);

        _context.Users.Add(newUser);

        try
        {
            _context.SaveChanges();
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
        {
            Console.WriteLine($"Database Save Error: {ex.InnerException?.Message}");
            return StatusCode(500, "A database error occurred during save.");
        }

        return Ok(new { Message = "Signup successful!", UserId = newUser.Id });
    }

        // -----------------------
        // PUT - Update user
        // -----------------------
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] User updatedUser)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound("User not found.");

            user.First_Name = updatedUser.First_Name ?? user.First_Name;
            user.Last_Name = updatedUser.Last_Name ?? user.Last_Name;
            user.Email = updatedUser.Email ?? user.Email;
            user.Password = updatedUser.Password ?? user.Password;

            _context.SaveChanges();

            return Ok(new { Message = "User updated successfully" });
        }

        // -----------------------
        // DELETE - Remove user
        // -----------------------
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound("User not found.");

            _context.Users.Remove(user);
            _context.SaveChanges();

            return Ok(new { Message = "User deleted successfully" });
        }
    }
}

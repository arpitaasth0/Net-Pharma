using Net_Pharma_Backend.DTOs;
using Net_Pharma_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Net_Pharma_Backend.Data;

namespace Net_Pharma_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;

        public AuthController(AppDbContext db)
        {
            _db = db;
        }

        [HttpPost("signup")]
        public async Task<IActionResult> Signup(SignupDTO dto)
        {
            var existingUser = _db.Users.FirstOrDefault(u => u.Email == dto.Email);

            if (existingUser != null)
            {
                return BadRequest("User exists");
            }

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = passwordHash
            };

            _db.Users.Add(user);

            await _db.SaveChangesAsync();

            return Ok("User signed up successfully");
        }
    }
}

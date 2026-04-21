using System.Net;
using System.Text.RegularExpressions;
using Bai3.Data;
using Bai3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bai3.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        // POST /register
        [HttpPost("/register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Sanitize Username và Email để chống XSS
            string sanitizedUsername = SanitizeInput(dto.Username);
            string sanitizedEmail = SanitizeInput(dto.Email);

            // Kiểm tra Username đã tồn tại
            if (await _context.Users.AnyAsync(u => u.Username == sanitizedUsername))
                return Conflict(new { message = "Username đã tồn tại." });

            // Kiểm tra Email đã tồn tại
            if (await _context.Users.AnyAsync(u => u.Email == sanitizedEmail))
                return Conflict(new { message = "Email đã tồn tại." });

            // Hash password bằng BCrypt
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new User
            {
                Username = sanitizedUsername,
                Email = sanitizedEmail,
                Password = hashedPassword
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Created("", new
            {
                user.Id,
                user.Username,
                user.Email,
                user.CreatedAt
            });
        }

        // GET /users (Rate Limiting: 30 requests/phút)
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users
                .Select(u => new
                {
                    u.Id,
                    u.Username,
                    u.Email,
                    u.CreatedAt
                })
                .ToListAsync();

            return Ok(users);
        }

        private static string SanitizeInput(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;

            input = input.Trim();
            input = WebUtility.HtmlEncode(input);
            input = Regex.Replace(input, @"<[^>]*>", string.Empty);

            return input;
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using BCrypt.Net;
using SecureNoteApi.Data;
using SecureNoteApi.Models;
using SecureNoteApi.Services;

namespace SecureNoteApi.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;
        private readonly JwtService _jwtService;
        public AuthController(AppDbContext context,JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }
        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterDto dto)
        {
            if (_context.Users.Any(u => u.Username == dto.Username))
                return BadRequest(new { message = "Username already exists" });

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new User
            {
                Username = dto.Username,
                PasswordHash = hashedPassword
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok(new { message = "User registered successfully. Please log in." });
        }
        [HttpPost("login")]
        public IActionResult Login([FromBody]  LoginDto dto)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == dto.Username);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return Unauthorized(new { message = "Invalid username or password" });

            var token = _jwtService.GenerateToken(user);

            return Ok(new
            {
                token,
                expires_in = 3600,
                user = new { username = user.Username }
            });
        }
       // public IActionResult Index()
        //{
          //  return View();
     //   }
    }
}

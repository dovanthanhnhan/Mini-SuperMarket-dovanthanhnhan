using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public UsersController(SupermarketDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _context.Users
                .AsNoTracking()
                .Select(u => new
                {
                    Id = u.UserId,
                    u.Username,
                    u.FullName,
                    u.Role,
                    u.IsActive
                })
                .ToListAsync();

            return Ok(users);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { message = "Tên đăng nhập và mật khẩu không được để trống!" });
            }

            var exists = await _context.Users.AnyAsync(u => u.Username == request.Username.Trim());
            if (exists)
            {
                return Conflict(new { message = "Tên đăng nhập đã tồn tại!" });
            }

            var user = new User
            {
                Username = request.Username.Trim(),
                PasswordHash = request.Password.Trim(),
                FullName = request.FullName?.Trim() ?? string.Empty,
                Role = string.IsNullOrWhiteSpace(request.Role) ? "Cashier" : request.Role.Trim(),
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Id = user.UserId,
                user.Username,
                user.FullName,
                user.Role,
                user.IsActive
            });
        }

        [HttpPut("{id}/toggle-lock")]
        public async Task<IActionResult> ToggleLock(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound(new { message = "Không tìm thấy tài khoản!" });

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();

            return Ok(new { Id = user.UserId, user.IsActive });
        }

        [HttpPut("{id}/reset-password")]
        public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordDto request)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound(new { message = "Không tìm thấy tài khoản!" });

            user.PasswordHash = string.IsNullOrWhiteSpace(request?.NewPassword) ? "123456" : request.NewPassword.Trim();
            await _context.SaveChangesAsync();

            return Ok(new { message = "Đã đặt lại mật khẩu thành công!" });
        }
    }

    public class CreateUserRequestDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "Cashier";
    }

    public class ResetPasswordDto
    {
        public string NewPassword { get; set; } = "123456";
    }
}

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartOJT.API.Data;
using SmartOJT.API.DTOs;
using SmartOJT.API.Models;
using SmartOJT.API.Services;

namespace SmartOJT.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly JwtService _jwt;

    public AuthController(AppDbContext db, JwtService jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return Unauthorized(new { message = "Email hoặc mật khẩu không chính xác." });
        }

        if (!user.IsActive)
        {
            return Forbid();
        }

        var token = _jwt.GenerateToken(user);
        return Ok(new AuthResponse(token, ToDto(user)));
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
    {
        if (await _db.Users.AnyAsync(u => u.Email == request.Email))
        {
            return Conflict(new { message = "Email đã tồn tại trong hệ thống." });
        }

        // Chỉ cho phép tự đăng ký Student hoặc CompanyRep; các role nội bộ do Admin cấp
        if (request.Role is not (UserRole.Student or UserRole.CompanyRep))
        {
            return BadRequest(new { message = "Chỉ được phép đăng ký vai trò Student hoặc CompanyRep." });
        }

        var user = new User
        {
            FullName = request.FullName,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = request.Role,
            IsActive = true
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        var token = _jwt.GenerateToken(user);
        return Ok(new AuthResponse(token, ToDto(user)));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> GetCurrentUser()
    {
        var email = User.FindFirstValue(ClaimTypes.Email) ?? User.FindFirstValue("email");
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user is null) return NotFound();
        return Ok(ToDto(user));
    }

    [Authorize(Roles = "Administrator,OjtCoordinator")]
    [HttpGet("admin-check")]
    public IActionResult AdminCheck() => Ok(new { message = "Bạn có quyền truy cập khu vực quản trị SmartOJT." });

    private static UserDto ToDto(User u) => new(u.Id, u.FullName, u.Email, u.Role.ToString(), u.IsActive);
}

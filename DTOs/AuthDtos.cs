using System.ComponentModel.DataAnnotations;
using SmartOJT.API.Models;

namespace SmartOJT.API.DTOs;

public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password
);

public record RegisterRequest(
    [Required, MaxLength(150)] string FullName,
    [Required, EmailAddress, MaxLength(150)] string Email,
    [Required, MinLength(6)] string Password,
    UserRole Role = UserRole.Student
);

public record UserDto(
    int Id,
    string FullName,
    string Email,
    string Role,
    bool IsActive
);

public record AuthResponse(
    string Token,
    UserDto User
);

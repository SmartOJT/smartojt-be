using System.ComponentModel.DataAnnotations;
using SmartOJT.API.Models;

namespace SmartOJT.API.DTOs;

public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password
);

public record GoogleLoginRequest(
    [Required] string IdToken
);

public record RegisterRequest(
    [Required, MaxLength(150)] string FullName,
    [Required, EmailAddress, MaxLength(255)] string Email,
    [Required, MinLength(6)] string Password,
    [MaxLength(20)] string? Phone = null,
    UserRole Role = UserRole.STUDENT
);

public record UserDto(
    long Id,
    long? CompanyId,
    string FullName,
    string Email,
    string? Phone,
    string Role,
    bool IsActive
);

public record AuthResponse(
    string Token,
    UserDto User
);

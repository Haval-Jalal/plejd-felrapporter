using System.ComponentModel.DataAnnotations;

namespace Plejd.Api.Dtos;

public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password);

public record LoginResponse(string Token, DateTime ExpiresUtc, string Role, string Email, int? CompanyId);

public record MeResponse(string UserId, string Email, string Role, int? CompanyId);

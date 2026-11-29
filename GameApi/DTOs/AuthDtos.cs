using System.ComponentModel.DataAnnotations;

namespace GameApi.DTOs;

public record RegisterRequest(
    [Required, StringLength(50, MinimumLength = 3)] string Username,
    [Required, StringLength(100, MinimumLength = 6)] string Password);

public record LoginRequest(
    [Required] string Username,
    [Required] string Password);

public record AccountResponse(int Id, string Username);

public record LoginResponse(string Token, string Username);

using System.ComponentModel.DataAnnotations;

namespace GameApi.DTOs;

public record LoginRequest(
    [Required] string Username,
    [Required] string Password);

public record LoginResponse(string Token, string Username, string Role);

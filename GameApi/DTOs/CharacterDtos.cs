using System.ComponentModel.DataAnnotations;
using GameApi.Models;

namespace GameApi.DTOs;

public record CreateCharacterRequest(
    [Required, StringLength(50, MinimumLength = 2)] string Name,
    [Required, StringLength(30, MinimumLength = 1)] string Class);

public record UpdateCharacterRequest(
    [Required, StringLength(50, MinimumLength = 2)] string Name,
    [Required, StringLength(30, MinimumLength = 1)] string Class,
    [Required, Range(1, 100)] int? Level,
    [Required, Range(0, 100000)] int? Hp);

public record CharacterResponse(int Id, string Name, string Class, int Level, int Hp, int AccountId)
{
    public static CharacterResponse From(Character c) =>
        new(c.Id, c.Name, c.Class, c.Level, c.Hp, c.AccountId);
}

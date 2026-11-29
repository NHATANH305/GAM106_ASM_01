using System.Security.Claims;
using GameApi.DTOs;
using GameApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameApi.Controllers;

[ApiController]
[Authorize]
[Route("api/characters")]
public class CharactersController : ControllerBase
{
    private readonly CharacterService _characters;

    public CharactersController(CharacterService characters) => _characters = characters;

    [HttpGet]
    [ProducesResponseType(typeof(List<CharacterResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMine()
    {
        var accountId = CurrentAccountId();
        var result = await _characters.GetMineAsync(accountId);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CharacterResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create([FromBody] CreateCharacterRequest request)
    {
        var accountId = CurrentAccountId();
        var result = await _characters.CreateAsync(accountId, request);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(CharacterResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCharacterRequest request)
    {
        var accountId = CurrentAccountId();
        var result = await _characters.UpdateAsync(accountId, id, request);
        return result is null
            ? NotFound(new { message = "Không tìm thấy nhân vật của bạn" })
            : Ok(result);
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var accountId = CurrentAccountId();
        var deleted = await _characters.DeleteAsync(accountId, id);
        if (!deleted)
            return NotFound(new { message = "Không tìm thấy nhân vật của bạn" });
        return NoContent();
    }

    private int CurrentAccountId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(raw, out var id) ? id : 0;
    }
}

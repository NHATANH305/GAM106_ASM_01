using System.Security.Claims;
using GameApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameApi.Controllers;

[ApiController]
[Authorize]
[Route("api/system")]
public class SystemController : ControllerBase
{
    private readonly ManagementService _mgmt;

    public SystemController(ManagementService mgmt) => _mgmt = mgmt;

    [HttpGet("me")]
    public async Task<IActionResult> GetMe()
    {
        var role = User.FindFirstValue(ClaimTypes.Role) ?? "";
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0";
        int.TryParse(idStr, out var id);
        var result = await _mgmt.GetMeAsync(role, id);
        return Ok(result);
    }
}

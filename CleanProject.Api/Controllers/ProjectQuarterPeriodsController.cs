using System.Security.Claims;
using CleanProject.Application.DTOs;
using CleanProject.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanProject.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectQuarterPeriodsController : ControllerBase
{
    private readonly IProjectQuarterPeriodService _service;

    public ProjectQuarterPeriodsController(IProjectQuarterPeriodService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrUpdate(ProjectQuarterPeriodRequest request)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var result = await _service.CreateOrUpdateAsync(request, userId);
        return Ok(result);
    }

    [HttpGet("{projectId}")]
    public async Task<IActionResult> Get(int projectId)
    {
        var result = await _service.GetByProjectIdAsync(projectId);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpDelete("{projectId}")]
    public async Task<IActionResult> Delete(int projectId)
    {
        await _service.DeleteAsync(projectId);
        return NoContent();
    }
}

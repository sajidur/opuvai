using CleanProject.Application.DTOs;
using CleanProject.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CleanProject.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MappingsController : ControllerBase
{
    private readonly IMappingService _mappingService;

    public MappingsController(IMappingService mappingService)
    {
        _mappingService = mappingService;
    }

    [HttpGet("user-mappings")]
    public async Task<IActionResult> GetUserMappings([FromQuery] int? projectId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var result = await _mappingService.GetUserMappingsAsync(userId, projectId);
        return Ok(result);
    }

    [HttpPost("project-area")]
    public async Task<IActionResult> CreateProjectArea(ProjectWithAreaRequest request)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var result = await _mappingService.CreateProjectAreaAsync(request, userId);
        return Ok(result);
    }

    [HttpPost("user-mapping")]
    public async Task<IActionResult> CreateUserMapping(UserProjectMappingRequest request)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var result = await _mappingService.CreateUserMappingAsync(request, userId);
        return Ok(result);
    }
}
